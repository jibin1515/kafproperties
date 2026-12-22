(function () {
    "use strict";

    var ENDPOINT = "/t";
    var path = location.pathname.replace(/^\/(en|ar)(?=\/|$)/i, "") || "/";
    if (/^\/(admin|account)(\/|$)/i.test(path)) return;

    var pvId = uuid();
    var started = false;

    function uuid() {
        var id = window.crypto && crypto.randomUUID ? crypto.randomUUID() : String(Date.now()) + Math.random().toString(16).slice(2);
        return id.replace(/-/g, "");
    }

    function send(data) {
        var body = JSON.stringify(data);
        try {
            if (navigator.sendBeacon && navigator.sendBeacon(ENDPOINT, new Blob([body], { type: "text/plain" }))) return;
        } catch (e) { }
        try {
            fetch(ENDPOINT, { method: "POST", body: body, keepalive: true, credentials: "same-origin", headers: { "Content-Type": "text/plain" } })
                .catch(function () { });
        } catch (e) { }
    }

    function campaignQuery() {
        var keep = [];
        try {
            new URLSearchParams(location.search).forEach(function (v, k) {
                if (/^(utm_source|utm_medium|utm_campaign|gclid|fbclid)$/.test(k)) keep.push(encodeURIComponent(k) + "=" + encodeURIComponent(v.slice(0, 80)));
            });
        } catch (e) { }
        return keep.join("&");
    }

    function legacyVisitorId() {
        try { return localStorage.getItem("kaf_vid") || undefined; } catch (e) { return undefined; }
    }

    var IDLE_MS = 30000;
    var engagedMs = 0, sentSec = 0, maxScroll = 0, sentScroll = 0;
    var lastTick = document.visibilityState === "hidden" ? 0 : Date.now();
    var lastActive = Date.now();

    function markActive() { lastActive = Date.now(); }
    ["mousemove", "keydown", "scroll", "touchstart", "click"].forEach(function (n) {
        addEventListener(n, markActive, { passive: true, capture: true });
    });
    addEventListener("scroll", function () {
        var h = document.documentElement.scrollHeight || 1;
        var pct = Math.round(((window.scrollY || 0) + innerHeight) / h * 100);
        if (pct > maxScroll) maxScroll = Math.min(100, pct);
    }, { passive: true });

    function tick() {
        var now = Date.now();
        if (lastTick) {
            var end = Math.min(now, lastActive + IDLE_MS);
            if (end > lastTick) engagedMs += end - lastTick;
        }
        lastTick = document.visibilityState === "hidden" ? 0 : now;
    }

    function flush() {
        if (!started) return;
        tick();
        var sec = Math.floor(engagedMs / 1000) - sentSec;
        if (sec <= 0 && maxScroll === sentScroll) return;
        send({ t: "ping", pv: pvId, d: Math.max(0, sec), sc: maxScroll });
        sentSec += Math.max(0, sec);
        sentScroll = maxScroll;
    }

    document.addEventListener("visibilitychange", function () { if (document.visibilityState === "hidden") flush(); else lastTick = Date.now(); });
    addEventListener("pagehide", flush);
    setInterval(function () { if (document.visibilityState === "visible") flush(); }, 60000);

    function classify(a) {
        var tagged = a.getAttribute("data-track");
        if (tagged) return tagged;
        var href = a.getAttribute("href") || "";
        if (/^tel:/i.test(href)) return "phone_click";
        if (/^mailto:/i.test(href)) return "email_click";
        if (/(^|\/\/)(wa\.me|api\.whatsapp\.com|web\.whatsapp\.com|chat\.whatsapp\.com)|^whatsapp:/i.test(href)) return "whatsapp_click";
        if (/google\.[a-z.]+\/maps|goo\.gl\/maps|maps\.app\.goo\.gl|maps\.apple\.com|waze\.com/i.test(href)) return "map_click";
        if (/\.(pdf|docx?|xlsx?|zip)(\?|#|$)/i.test(href)) return "download_click";
        if (/^https?:/i.test(href) && /(facebook|instagram|twitter|x\.com|linkedin|tiktok|snapchat|youtube|pinterest)\./i.test(href)) return "social_click";
        return null;
    }

    document.addEventListener("click", function (e) {
        try {
            var a = e.target && e.target.closest ? e.target.closest("a[href]") : null;
            if (!a) return;
            var kind = classify(a);
            if (!kind) return;
            send({ t: "ev", k: kind, lb: (a.getAttribute("href") || "").slice(0, 120), p: path });
        } catch (err) { }
    }, true);

    function pageView() {
        started = true;
        send({
            t: "pv", pv: pvId, p: path, ti: (document.title || "").slice(0, 160),
            r: document.referrer || "", q: campaignQuery(),
            l: navigator.language || "", sl: document.documentElement.lang || "",
            sw: screen.width, sh: screen.height, tp: navigator.maxTouchPoints || 0,
            wd: navigator.webdriver === true,
            pl: navigator.plugins ? navigator.plugins.length : undefined,
            ln: navigator.languages ? navigator.languages.length : undefined,
            lv: legacyVisitorId()
        });
    }

    function whenIdle() {
        setTimeout(function () {
            if (window.requestIdleCallback) requestIdleCallback(pageView, { timeout: 3000 });
            else pageView();
        }, 1500);
    }
    if (document.readyState === "complete") whenIdle();
    else addEventListener("load", whenIdle);
})();
