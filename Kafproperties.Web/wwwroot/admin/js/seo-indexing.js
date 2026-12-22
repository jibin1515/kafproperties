(function () {
    "use strict";

    var root = document.getElementById("seoIndexing");
    if (!root) return;
    var token = (root.querySelector('input[name="__RequestVerificationToken"]') || {}).value || "";

    function Row(tr) {
        var self = this;
        this.tr = tr;
        this.sitemap = tr.querySelector('[data-f="sitemap"]');
        this.index = tr.querySelector('[data-f="index"]');
        this.canonical = tr.querySelector('[data-f="canonical"]');
        this.msg = tr.querySelector('[data-role="msg"]');
        this.timer = null;
        this.index.addEventListener("change", function () {
            if (!self.index.checked) { self.sitemap.checked = false; self.sitemap.disabled = true; }
            else { self.sitemap.disabled = false; }
            self.save();
        });
        this.sitemap.addEventListener("change", function () { self.save(); });
        this.canonical.addEventListener("input", function () { clearTimeout(self.timer); self.timer = setTimeout(function () { self.save(); }, 700); });
        this.canonical.addEventListener("change", function () { clearTimeout(self.timer); self.save(); });
    }

    Row.prototype.say = function (text, kind) {
        this.msg.textContent = text;
        this.msg.className = "seo-rowmsg" + (kind ? " " + kind : "");
    };

    Row.prototype.save = function () {
        var self = this;
        this.say("Saving...", "");
        fetch("/admin/seo/rule", {
            method: "POST",
            credentials: "same-origin",
            headers: { "Content-Type": "application/json", "RequestVerificationToken": token },
            body: JSON.stringify({
                path: this.tr.dataset.path,
                noIndex: !this.index.checked,
                excludeFromSitemap: !this.sitemap.checked,
                canonical: this.canonical.value
            })
        }).then(function (r) {
            return r.json().catch(function () { return {}; }).then(function (body) {
                if (!r.ok) throw new Error(body.error || "Could not save (" + r.status + ").");
            });
        }).then(function () {
            self.say("Saved", "ok");
        }).catch(function (e) {
            self.say(e.message, "err");
        });
    };

    var rows = Array.prototype.map.call(root.querySelectorAll("tbody tr"), function (tr) { return new Row(tr); });

    var search = document.getElementById("idxSearch");
    if (search) search.addEventListener("input", function () {
        var q = search.value.replace(/\s+/g, " ").trim().toLowerCase();
        rows.forEach(function (r) { r.tr.classList.toggle("is-hidden", !!q && r.tr.dataset.search.indexOf(q) === -1); });
    });
})();
