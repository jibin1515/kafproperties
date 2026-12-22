import {
    $, esc, icon, bars, drawChart, fmtNumber, fmtDuration, fmtDateTime, clock, eventLabel, leadLabel, botLabel,
    banner, initFilters, fetchReport, fetchVisits, setLive, startLive, spin, skeleton
} from "./analytics-common.js";

document.querySelectorAll("[data-icon]").forEach(el => {
    el.innerHTML = icon(el.dataset.icon, el.classList.contains("an-stat-ic") ? 24 : 20);
});

const ALL_ROWS = 5000;
const SIZES = ["10", "20", "50", "100", "all"];
const root = $("an");
let state, tz = "UTC", seq = 0, busy = false, mapSig = "";
let map, visitLayer, leadLayer;

const store = {
    get(k) { try { return localStorage.getItem(k); } catch { return null; } },
    set(k, v) { try { localStorage.setItem(k, v); } catch { } }
};
let size = SIZES.includes(store.get("kaf_an_pagesize")) ? store.get("kaf_an_pagesize") : "20";
let open = store.get("kaf_an_visits_open") !== "0";
let page = 0;
let total = 0;
let tableVisits = -1;
const expanded = new Set();
let rowsById = new Map();

const take = () => (size === "all" ? ALL_ROWS : +size);

async function load(s, { silent = false, fresh = false } = {}) {
    state = s;
    if (silent && busy) return;
    const mine = ++seq;
    busy = true;
    if (!silent) root.classList.add("is-loading");
    if (fresh) spin(true);
    try {
        const wantRows = open && !(silent && size === "all");
        const extra = {};
        if (wantRows) {
            extra.rows = take();
            extra.bots = $("showBots").checked;
            if (page > 0 && size !== "all") extra.skip = page * take();
        }
        if (fresh) extra.fresh = true;

        const res = await fetchReport(s, extra);
        if (mine !== seq) return;
        tz = res.timeZone || "UTC";
        banner(res.configured ? null : "Visitor storage is not configured yet.", "warn");
        renderReport(res.report, !silent);
        if (res.report.truncated) banner("This period has more visits than can be shown; choose a shorter range for exact totals.", "warn");

        const visits = res.report.summary.totalVisits;
        if (wantRows) { tableVisits = visits; showRows(res.visits); }
        else if (open && visits !== tableVisits) { tableVisits = visits; loadRows().catch(e => banner(e.message, "error")); }
        if (!open) $("tCount").textContent = `(${fmtNumber(visits)} visits)`;
        setLive(res.stale ? "stale" : "ok", res, tz);
    } catch (e) {
        if (mine !== seq) return;
        if (silent) setLive("error");
        else { banner(e.message, "error"); setLive("error"); }
    } finally {
        if (mine === seq) { busy = false; root.classList.remove("is-loading"); }
        if (fresh) spin(false);
    }
}

function renderReport(r, fit) {
    const s = r.summary;
    if ($("sUnique")) $("sUnique").textContent = fmtNumber(s.uniqueVisitors);
    if ($("sTotal")) $("sTotal").textContent = fmtNumber(s.totalVisits);
    if ($("sPageViews")) $("sPageViews").textContent = fmtNumber(s.pageViews);
    if ($("sAvgEngage")) $("sAvgEngage").textContent = fmtDuration(s.avgEngagedSec);

    const engageRate = Math.max(0, 100 - (s.bounceRate || 0));
    if ($("sEngageRate")) $("sEngageRate").textContent = engageRate + "%";
    const keyEventsCount = (s.conversions || 0) + (s.formSubmissions || 0);
    if ($("sKeyEvents")) $("sKeyEvents").textContent = fmtNumber(keyEventsCount);

    if ($("sNew")) $("sNew").textContent = fmtNumber(s.newVisitors);
    if ($("sRet")) $("sRet").textContent = fmtNumber(s.returningVisitors);
    const u = s.uniqueVisitors || 1;
    if ($("segNew")) $("segNew").style.width = (s.uniqueVisitors ? s.newVisitors / u * 100 : 0) + "%";
    if ($("segRet")) $("segRet").style.width = (s.uniqueVisitors ? s.returningVisitors / u * 100 : 0) + "%";
    if ($("split")) $("split").setAttribute("aria-label", `${s.newVisitors} new and ${s.returningVisitors} returning out of ${s.uniqueVisitors} unique visitors`);

    drawChart($("trendChart"), r.last14Days);
    bars($("bEvents"), r.events, "#8e1c67", { label: eventLabel });
    bars($("bSources"), r.sources, "#7c3aed");
    bars($("bBrowsers"), r.browsers, "#8e1c67");
    bars($("bDevices"), r.devices, "#f59e0b");
    bars($("bOs"), r.operatingSystems, "#10b981");
    bars($("bLang"), r.languages, "#6d28d9");
    bars($("bCountries"), r.countries, "#8e1c67", { code: true });

    const bots = $("bBots");
    if (bots) {
        bots.innerHTML = r.bots.total
            ? `<p class="an-sub" style="margin-bottom:.9rem">${fmtNumber(r.bots.total)} bot visit${r.bots.total === 1 ? "" : "s"} excluded from visitor numbers.</p>` +
              r.bots.names.slice(0, 6).map(n => `<div class="an-bar"><div class="an-bar-top"><span>${esc(n.name)} <small style="color:var(--an-faint)">${esc(botLabel(n.type))}</small></span><span class="an-bar-n">${fmtNumber(n.count)}</span></div></div>`).join("")
            : '<div class="an-empty">No bots seen in this period</div>';
    }

    renderMap(r.visitPoints, r.leadPoints, fit);
}

async function loadRows() {
    const mine = seq;
    const res = await fetchVisits(state, size === "all" ? 0 : page * take(), take(), $("showBots").checked);
    if (mine !== seq) return;
    showRows(res);
}

function showRows(res) {
    if (!res) return;
    total = res.total;
    $("tCount").textContent = `(${fmtNumber(res.total)} visit${res.total === 1 ? "" : "s"})`;
    const tbody = $("tbody");
    rowsById = new Map(res.rows.map(r => [r.id, r]));

    if (!res.rows.length) {
        tbody.innerHTML = '<tr><td colspan="8" class="an-empty">No visits recorded in this period.</td></tr>';
        $("pager").hidden = true;
        return;
    }

    tbody.innerHTML = res.rows.map(rowHtml).join("");
    expanded.forEach(id => {
        const tr = tbody.querySelector(`tr[data-id="${id}"]`);
        const v = rowsById.get(id);
        if (tr && v) {
            tr.classList.add("is-open");
            tr.querySelector(".an-exp").setAttribute("aria-expanded", "true");
            tr.insertAdjacentHTML("afterend", detailHtml(v));
        } else {
            expanded.delete(id);
        }
    });

    paintPager();
}

function paintPager() {
    const t = take();
    if (size === "all" || total <= t) { $("pager").hidden = true; return; }
    $("pager").hidden = false;
    const from = page * t + 1, to = Math.min(total, (page + 1) * t);
    $("pagerInfo").textContent = `${fmtNumber(from)}–${fmtNumber(to)} of ${fmtNumber(total)}`;
    $("prevPage").disabled = page === 0;
    $("nextPage").disabled = to >= total;
}

const typeTag = v =>
    v.isBot ? `<span class="an-tag bot">${esc(botLabel(v.botType))}</span>`
    : v.isNew ? '<span class="an-tag new">New</span>'
    : '<span class="an-tag ret">Returning</span>';

function rowHtml(v) {
    const loc = [v.city !== "Unknown" ? v.city : "", v.country !== "Unknown" ? v.country : ""].filter(Boolean).join(", ") || "Unknown";
    const leadBadge = v.leads > 0 ? `<span class="an-tag lead" title="${v.leads} form enquiry">${v.leads} lead${v.leads > 1 ? "s" : ""}</span>` : "";
    return `<tr class="an-row${v.isBot ? " is-bot" : ""}" data-id="${esc(v.id)}">
        <td class="an-td-x"><button type="button" class="an-exp" aria-label="Expand details" aria-expanded="false">${icon("chevron", 18)}</button></td>
        <td><b>${esc(loc)}</b>${v.countryCode ? ` <small class="an-cc">${esc(v.countryCode)}</small>` : ""}</td>
        <td>${esc(v.device)} <small>${esc(v.browser)}</small></td>
        <td>${esc(v.source)}</td>
        <td><span class="an-trunc" title="${esc(v.page)}">${esc(v.page)}</span></td>
        <td>${v.engagedSec ? esc(fmtDuration(v.engagedSec)) : "–"}</td>
        <td>${typeTag(v)} ${leadBadge}</td>
        <td><time datetime="${esc(v.at)}">${esc(fmtDateTime(v.at, tz))}</time></td>
    </tr>`;
}

const dl = pairs => "<dl>" + pairs.filter(p => p[1]).map(([k, v]) => `<dt>${esc(k)}</dt><dd>${v}</dd>`).join("") + "</dl>";

function detailHtml(v) {
    const place = [v.city !== "Unknown" ? v.city : "", v.region && v.region !== v.city ? v.region : "", v.country !== "Unknown" ? v.country : ""].filter(Boolean).join(", ");
    const pages = v.pageList.map(p => `<li>${esc(p.path)} <small>${esc(clock(p.at, tz))}${p.engagedSec ? " · " + fmtDuration(p.engagedSec) : ""}</small></li>`).join("");
    const visitor = v.isBot ? esc(botLabel(v.botType)) :
        `${esc(v.visitorCode)} · ${v.visitorVisits} visit${v.visitorVisits === 1 ? "" : "s"} so far`;
    return `<tr class="an-detail-row" data-for="${esc(v.id)}"><td class="an-detail-cell" colspan="8"><div class="an-detail">
        <div><h4>Visit</h4>${dl([
            ["Started", esc(fmtDateTime(v.at, tz))],
            ["Last seen", esc(clock(v.lastSeenAt, tz))],
            ["Time on site", v.engagedSec ? esc(fmtDuration(v.engagedSec)) : "–"],
            ["Pages", String(v.pages)],
            ["Type", typeTag(v)],
            ["Visitor", visitor]])}</div>
        <div><h4>Where</h4>${dl([["Place", esc(place || "Unknown")], ["Location", v.exact ? "exact GPS" : "from IP address"]])}</div>
        <div><h4>Device</h4>${dl([
            ["Device", esc(v.device) + (v.deviceType ? ` <small>(${esc(v.deviceType)})</small>` : "")],
            ["System", esc(v.os)],
            ["Browser", esc(v.browser)],
            ["Screen", v.screenWidth ? v.screenWidth + " px wide" : ""],
            ["Language", esc([v.language, v.siteLanguage && `site: ${v.siteLanguage}`].filter(Boolean).join(" · "))]])}</div>
        <div><h4>Came from</h4>${dl([
            ["Source", esc(v.source)],
            ["Medium", esc(v.medium || "")],
            ["Campaign", esc(v.campaign || "")],
            ["Website", esc(v.referrerHost || "")]])}</div>
        <div class="an-wide"><h4>Pages opened (${v.pages})</h4><ol>${pages}</ol></div>
    </div></td></tr>`;
}

$("tbody")?.addEventListener("click", e => {
    if (e.target.closest("a")) return;
    const tr = e.target.closest("tr.an-row");
    if (!tr) return;
    const id = tr.dataset.id, v = rowsById.get(id);
    if (!v) return;
    const nowOpen = !expanded.has(id);
    if (nowOpen) expanded.add(id); else expanded.delete(id);
    tr.classList.toggle("is-open", nowOpen);
    tr.querySelector(".an-exp")?.setAttribute("aria-expanded", String(nowOpen));
    if (nowOpen) tr.insertAdjacentHTML("afterend", detailHtml(v));
    else if (tr.nextElementSibling?.matches(".an-detail-row")) tr.nextElementSibling.remove();
});

function applyOpen() {
    const body = $("visitsBody");
    const tools = $("visitsTools");
    const toggle = $("visitsToggle");
    if (body) body.hidden = !open;
    if (tools) tools.hidden = !open;
    if (toggle) toggle.setAttribute("aria-expanded", String(open));
}

$("visitsToggle")?.addEventListener("click", () => {
    open = !open;
    store.set("kaf_an_visits_open", open ? "1" : "0");
    applyOpen();
    if (open) { tableVisits = -1; load(state, { silent: true }); }
});

if ($("pageSize")) {
    $("pageSize").value = size;
    $("pageSize").addEventListener("change", () => {
        size = $("pageSize").value;
        store.set("kaf_an_pagesize", size);
        page = 0;
        loadRows().catch(e => banner(e.message, "error"));
    });
}
$("showBots")?.addEventListener("change", () => { page = 0; loadRows().catch(e => banner(e.message, "error")); });
$("prevPage")?.addEventListener("click", () => { if (page > 0) { page--; loadRows().catch(e => banner(e.message, "error")); } });
$("nextPage")?.addEventListener("click", () => { page++; loadRows().catch(e => banner(e.message, "error")); });

function badgeIcon(kind, n, sizePx) {
    const shift = kind === "lead" ? 22 : 0;
    return L.divIcon({
        html: `<div class="an-cluster ${kind}" style="width:${sizePx}px;height:${sizePx}px">${n}</div>`,
        className: "", iconSize: [sizePx, sizePx], iconAnchor: [sizePx / 2 - shift, sizePx / 2 + shift]
    });
}

function clusterIcon(kind) {
    return cluster => {
        const n = cluster.getAllChildMarkers().reduce((a, m) => a + m.options.count, 0);
        return badgeIcon(kind, n, Math.min(70, 34 + String(n).length * 8 + Math.log2(Math.max(n, 1)) * 4));
    };
}

function makeCluster(kind) {
    const group = L.markerClusterGroup({ showCoverageOnHover: false, zoomToBoundsOnClick: false, iconCreateFunction: clusterIcon(kind) });
    group.on("clusterclick", e => {
        const places = {};
        e.layer.getAllChildMarkers().forEach(k => {
            const o = k.options, key = o.city + "|" + o.country;
            (places[key] ??= { city: o.city, country: o.country, count: 0 }).count += o.count;
        });
        const list = Object.values(places).sort((a, b) => b.count - a.count);
        const sum = list.reduce((a, p) => a + p.count, 0);
        L.popup({ maxWidth: 280 }).setLatLng(e.latlng).setContent(
            `<strong>${sum} ${kind === "lead" ? "form leads" : "visits"} · ${list.length} place${list.length > 1 ? "s" : ""}</strong><ul class="an-pop-list">` +
            list.map(p => `<li><span>${esc(p.city)}, ${esc(p.country)}</span><strong>${p.count}</strong></li>`).join("") + "</ul>").openOn(map);
        e.layer.zoomToBounds({ padding: [40, 40] });
    });
    return group;
}

function initMap() {
    if (map || typeof L === "undefined" || !$("map")) return;
    map = L.map("map", { worldCopyJump: true, minZoom: 2, scrollWheelZoom: false }).setView([25, 20], 2);
    L.tileLayer("https://{s}.tile.openstreetmap.org/{z}/{x}/{y}.png", { maxZoom: 18, attribution: "&copy; OpenStreetMap contributors" }).addTo(map);
    visitLayer = makeCluster("visit");
    leadLayer = makeCluster("lead");
    map.addLayer(visitLayer);
    map.addLayer(leadLayer);
    map.on("click", () => map.scrollWheelZoom.enable());
    map.on("mouseout", () => map.scrollWheelZoom.disable());
}

function marker(p, kind) {
    const mk = L.marker([p.lat, p.lng], {
        count: p.count, city: p.city, country: p.country,
        icon: badgeIcon(kind, p.count, 34)
    });
    const detail = kind === "lead"
        ? Object.entries(p.types).map(([k, n]) => `${n} × ${esc(leadLabel(k))}`).join("<br>")
        : `${p.count} visit${p.count > 1 ? "s" : ""}`;
    mk.bindPopup(`<strong>${esc(p.city)}</strong><br>${esc(p.country)}<br>${detail}`);
    return mk;
}

function renderMap(visits, leads, fit) {
    if (typeof L === "undefined" || !$("map")) return;
    initMap();
    const sig = JSON.stringify([visits, leads]);
    if (sig === mapSig) return;
    mapSig = sig;
    visitLayer.clearLayers();
    leadLayer.clearLayers();
    visitLayer.addLayers((visits || []).map(p => marker(p, "visit")));
    leadLayer.addLayers((leads || []).map(p => marker(p, "lead")));

    const all = [...(visits || []), ...(leads || [])];
    if (fit) {
        if (all.length) map.fitBounds(L.latLngBounds(all.map(p => [p.lat, p.lng])), { padding: [40, 40], maxZoom: 6 });
        else map.setView([25, 20], 2);
    }
    setTimeout(() => map?.invalidateSize(), 100);
}

skeleton(["bSources", "bBrowsers", "bDevices", "bOs", "bLang", "bBots", "bCountries", "bEvents", "trendChart"]);
skeleton(["tbody"], 5);
applyOpen();
initMap();

const initial = initFilters(s => { mapSig = ""; page = 0; tableVisits = -1; load(s); });
load(initial);
startLive(manual => load(state, { silent: !manual, fresh: manual }));
