import { $, esc, icon, fmtNumber, banner, skeleton } from "./analytics-common.js";

const EXTRA_ICONS = {
    search: '<circle cx="11" cy="11" r="8"/><path d="m21 21-4.3-4.3"/>',
    trendingUp: '<polyline points="22 7 13.5 15.5 8.5 10.5 2 17"/><polyline points="16 7 22 7 22 13"/>',
    percent: '<line x1="19" x2="5" y1="5" y2="19"/><circle cx="6.5" cy="6.5" r="2.5"/><circle cx="17.5" cy="17.5" r="2.5"/>',
    sparkles: '<path d="M9.937 15.5A2 2 0 0 0 8.5 14.063l-6.135-1.582a.5.5 0 0 1 0-.962L8.5 9.936A2 2 0 0 0 9.937 8.5l1.582-6.135a.5.5 0 0 1 .963 0L14.063 8.5A2 2 0 0 0 15.5 9.937l6.135 1.581a.5.5 0 0 1 0 .964L15.5 14.063a2 2 0 0 0-1.437 1.437l-1.582 6.135a.5.5 0 0 1-.963 0z"/><path d="M20 3v4"/><path d="M22 5h-4"/><path d="M4 17v2"/><path d="M5 18H3"/>',
    check: '<circle cx="12" cy="12" r="10"/><path d="m9 12 2 2 4-4"/>',
    alert: '<circle cx="12" cy="12" r="10"/><line x1="12" x2="12" y1="8" y2="12"/><line x1="12" x2="12.01" y1="16" y2="16"/>'
};
const ic = (name, size = 20) => EXTRA_ICONS[name]
    ? `<svg class="an-ic" width="${size}" height="${size}" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true">${EXTRA_ICONS[name]}</svg>`
    : icon(name, size);
document.querySelectorAll("[data-icon]").forEach(el => { el.innerHTML = ic(el.dataset.icon, +el.dataset.size || 20); });

const num = fmtNumber;
const trim = s => s.replace(/\.0$/, "");
const pct = (v, d = 1) => (v * 100).toFixed(d) + "%";
const compact = n => {
    const a = Math.abs(n);
    if (a >= 1e6) return trim((n / 1e6).toFixed(1)) + "M";
    if (a >= 1e4) return Math.round(n / 1e3) + "k";
    if (a >= 1e3) return trim((n / 1e3).toFixed(1)) + "k";
    return String(Math.round(n));
};
const utc = iso => new Date(iso + "T00:00:00Z");
const fmtDay = new Intl.DateTimeFormat("en-US", { weekday: "short", month: "short", day: "numeric", year: "numeric", timeZone: "UTC" });
const fmtShort = new Intl.DateTimeFormat("en-US", { month: "short", day: "numeric", timeZone: "UTC" });
const fmtMonth = new Intl.DateTimeFormat("en-US", { month: "short", timeZone: "UTC" });
const fmtMonthYear = new Intl.DateTimeFormat("en-US", { month: "short", year: "numeric", timeZone: "UTC" });
const fmtMedium = new Intl.DateTimeFormat("en-US", { dateStyle: "medium", timeZone: "UTC" });
const posClass = p => (p <= 3.5 ? "p1" : p <= 10.5 ? "p2" : p <= 20.5 ? "p3" : "p4");
const pctChange = (cur, prev) => (prev > 0 ? ((cur - prev) / prev) * 100 : null);
const fmtChange = v => { const a = Math.abs(v); return (a < 10 ? a.toFixed(1) : Math.round(a)) + "%"; };
const share = (part, whole) => (whole > 0 ? (part / whole) * 100 : 0);

const FILTER_KEY = "kaf_sc_filters";
const filters = { range: "28d", country: "ALL", device: "ALL" };
try {
    const saved = JSON.parse(localStorage.getItem(FILTER_KEY) || "{}");
    if ([...$("fRange").options].some(o => o.value === saved.range)) filters.range = saved.range;
    if ([...$("fDevice").options].some(o => o.value === saved.device)) filters.device = saved.device;
    if (typeof saved.country === "string" && /^[A-Z]{2,5}$/.test(saved.country)) filters.country = saved.country;
} catch { }

let data = null;
let loadSeq = 0;
let sliceMetric = "clicks";
let showAllPages = false;
const kw = { tab: "appear", q: "", lang: "all", type: "all", group: "all", size: 10, page: 1, sort: { key: "impressions", dir: -1 }, rows: [] };

const METRICS = {
    clicks: { label: "Clicks", color: "#8e1c67", get: d => d.clicks, tick: v => compact(v), value: v => num(Math.round(v)) },
    impressions: { label: "Impressions", color: "#7c3aed", get: d => d.impressions, tick: v => compact(v), value: v => num(Math.round(v)) },
    ctr: { label: "CTR", color: "#f59e0b", get: d => d.ctr, tick: v => trim((v * 100).toFixed(1)) + "%", value: v => pct(v, 2) },
    position: { label: "Position", color: "#6d28d9", get: d => d.position, tick: v => trim(v.toFixed(1)), value: v => v.toFixed(1), invert: true }
};
const ORDER = ["clicks", "impressions", "ctr", "position"];
const active = new Set(["clicks", "impressions"]);

async function load() {
    const mine = ++loadSeq;
    try {
        const q = new URLSearchParams({ range: filters.range, country: filters.country, device: filters.device });
        const r = await fetch("/admin/search-console/data?" + q, { credentials: "same-origin", headers: { Accept: "application/json" } });
        if (r.status === 401 || r.redirected) throw new Error("Your session has expired - please sign in again.");
        if (!r.ok) throw new Error("The Search Console data could not be loaded (" + r.status + ").");
        const body = await r.json();
        if (mine !== loadSeq) return;
        data = prepare(body);
        banner(null);
        render();
    } catch (e) {
        if (mine === loadSeq) banner(e.message || "The Search Console data could not be loaded.", "error");
    } finally {
        if (mine === loadSeq) $("an").classList.remove("is-loading");
    }
}

function prepare(report) {
    for (const r of report.keywords) {
        r.imprChange = pctChange(r.impressions, r.prevImpressions);
        r.clickChange = pctChange(r.clicks, r.prevClicks);
        r.imprDelta = r.impressions - r.prevImpressions;
    }
    return report;
}

function initFilters() {
    const country = $("fCountry");
    $("fRange").value = filters.range;
    $("fDevice").value = filters.device;
    const changed = () => {
        filters.range = $("fRange").value;
        filters.country = country.value;
        filters.device = $("fDevice").value;
        try { localStorage.setItem(FILTER_KEY, JSON.stringify(filters)); } catch { }
        kw.page = 1;
        load();
    };
    $("fRange").addEventListener("change", changed);
    country.addEventListener("change", changed);
    $("fDevice").addEventListener("change", changed);
}

function syncChoices() {
    const country = $("fCountry");
    if (country.options.length < 2) {
        for (const c of data.countries) if (c.key !== "OTHER") country.add(new Option(c.label, c.key));
    }
    country.value = [...country.options].some(o => o.value === data.country) ? data.country : "ALL";
    filters.country = country.value;

    const groups = [...new Set(data.keywords.map(k => k.group))].sort((a, b) => a.localeCompare(b));
    const sel = $("kwGroup");
    const keep = groups.includes(kw.group) ? kw.group : "all";
    sel.innerHTML = '<option value="all">All categories</option>' + groups.map(g => `<option value="${esc(g)}">${esc(g)}</option>`).join("");
    sel.value = keep;
    kw.group = keep;
}

function render() {
    syncChoices();
    $("scDemo").hidden = !data.isDemo;
    const label = $("fRange").selectedOptions[0].textContent.toLowerCase();
    const from = utc(data.from), to = utc(data.to);
    $("scPeriod").textContent = `${label} (${from.getUTCFullYear() === to.getUTCFullYear()
        ? `${fmtShort.format(from)} – ${fmtShort.format(to)}, ${to.getUTCFullYear()}`
        : `${fmtMedium.format(from)} – ${fmtMedium.format(to)}`})`;
    renderKpis();
    buildChartPoints();
    renderChart();
    renderKeywords();
    renderQuick();
    renderMovers();
    renderPositions();
    renderSplits();
    renderCategories();
    renderPages();
    renderSlices();
    renderIndexing();
}

function setDelta(id, change, goodWhenUp, text) {
    const el = $(id);
    if (change === null || !isFinite(change)) { el.textContent = ""; el.className = "sc-delta"; el.removeAttribute("title"); return; }
    const flat = Math.abs(change) < 0.05;
    el.className = "sc-delta " + (flat ? "flat" : (change > 0) === goodWhenUp ? "good" : "bad");
    el.textContent = flat ? "no change" : (change > 0 ? "↑ " : "↓ ") + text(Math.abs(change));
    el.title = `Compared with the previous ${data.days} days`;
}

function renderKpis() {
    const t = data.totals, p = data.previous;
    $("kClicks").textContent = num(t.clicks);
    $("kImpressions").textContent = num(t.impressions);
    $("kCtr").textContent = pct(t.ctr);
    $("kPosition").textContent = t.position.toFixed(1);
    setDelta("dClicks", pctChange(t.clicks, p.clicks), true, fmtChange);
    setDelta("dImpressions", pctChange(t.impressions, p.impressions), true, fmtChange);
    setDelta("dCtr", pctChange(t.ctr, p.ctr), true, fmtChange);
    setDelta("dPosition", p.position > 0 ? t.position - p.position : null, false, v => v.toFixed(1));
}

document.querySelectorAll(".sc-kpi").forEach(button => button.addEventListener("click", () => {
    const m = button.dataset.metric;
    if (active.has(m)) { if (active.size === 1) return; active.delete(m); } else active.add(m);
    button.setAttribute("aria-pressed", String(active.has(m)));
    renderChart();
}));

function scaleFor(values, fromZero) {
    const min = fromZero ? 0 : Math.min(...values);
    const max = Math.max(...values);
    const span = Math.max(max - min, Math.abs(max) * 1e-6, 1e-6);
    const p = Math.pow(10, Math.floor(Math.log10(span / 4)));
    for (const m of [1, 2, 2.5, 5, 10, 20, 50]) {
        const step = m * p;
        const lo = fromZero ? 0 : Math.floor(min / step) * step;
        if (lo + 4 * step >= max - step * 1e-9) return { lo, step, hi: lo + 4 * step };
    }
    return { lo: min, step: span / 4, hi: max };
}

function smoothPath(pts) {
    const n = pts.length;
    if (n === 0) return "";
    if (n === 1) return `M${pts[0][0]},${pts[0][1]}`;
    const dx = [], slope = [], tan = new Array(n);
    for (let i = 0; i < n - 1; i++) {
        dx[i] = pts[i + 1][0] - pts[i][0] || 1e-6;
        slope[i] = (pts[i + 1][1] - pts[i][1]) / dx[i];
    }
    tan[0] = slope[0];
    tan[n - 1] = slope[n - 2];
    for (let i = 1; i < n - 1; i++) tan[i] = slope[i - 1] * slope[i] <= 0 ? 0 : (slope[i - 1] + slope[i]) / 2;
    for (let i = 0; i < n - 1; i++) {
        if (slope[i] === 0) { tan[i] = tan[i + 1] = 0; continue; }
        const a = tan[i] / slope[i], b = tan[i + 1] / slope[i], s = a * a + b * b;
        if (s > 9) { const k = 3 / Math.sqrt(s); tan[i] = k * a * slope[i]; tan[i + 1] = k * b * slope[i]; }
    }
    const f = v => v.toFixed(1);
    let d = `M${f(pts[0][0])},${f(pts[0][1])}`;
    for (let i = 0; i < n - 1; i++) {
        const h = dx[i] / 3;
        d += `C${f(pts[i][0] + h)},${f(pts[i][1] + tan[i] * h)} ${f(pts[i + 1][0] - h)},${f(pts[i + 1][1] - tan[i + 1] * h)} ${f(pts[i + 1][0])},${f(pts[i + 1][1])}`;
    }
    return d;
}

let chartCursor = -1;
let chartGeometry = null;
let chartPoints = [];

function weekly(days) {
    const out = [];
    for (let end = days.length; end > 0; end -= 7) {
        const chunk = days.slice(Math.max(0, end - 7), end);
        const clicks = chunk.reduce((s, d) => s + d.clicks, 0), impressions = chunk.reduce((s, d) => s + d.impressions, 0);
        const weighted = chunk.reduce((s, d) => s + d.position * d.impressions, 0);
        out.unshift({
            date: chunk[0].date, clicks, impressions, ctr: impressions ? clicks / impressions : 0,
            position: impressions ? weighted / impressions : chunk[0].position,
            label: `Week of ${fmtShort.format(utc(chunk[0].date))} – ${fmtShort.format(utc(chunk[chunk.length - 1].date))}`
        });
    }
    return out;
}

function buildChartPoints() {
    const longRange = data.days > 120;
    chartPoints = longRange ? weekly(data.daily) : data.daily.map(d => ({ ...d, label: fmtDay.format(utc(d.date)) }));
    $("scChartHint").textContent = (longRange ? "Weekly totals · " : "") + "Click a card above to show or hide a metric";
}

function renderChart() {
    const host = $("scChart");
    if (!data || !host) return;
    const W = Math.floor(host.clientWidth);
    if (W < 80) return;

    const pts = chartPoints, n = pts.length;
    const act = ORDER.filter(m => active.has(m));
    const H = W < 560 ? 250 : 330;
    const padL = 50, padR = act.length > 1 ? 54 : 16, padT = 14, padB = 30;
    const iw = W - padL - padR, ih = H - padT - padB;
    const x = i => padL + (n < 2 ? iw / 2 : (i * iw) / (n - 1));

    const scale = {};
    for (const m of act) scale[m] = scaleFor(pts.map(METRICS[m].get), !METRICS[m].invert);
    const y = (m, v) => {
        const s = scale[m], t = (v - s.lo) / (s.hi - s.lo);
        return padT + (METRICS[m].invert ? t : 1 - t) * ih;
    };

    let svg = `<svg width="${W}" height="${H}" viewBox="0 0 ${W} ${H}" aria-hidden="true"><defs>` +
        act.map(m => `<linearGradient id="scg-${m}" x1="0" y1="0" x2="0" y2="1"><stop offset="0" stop-color="${METRICS[m].color}" stop-opacity=".2"/><stop offset="1" stop-color="${METRICS[m].color}" stop-opacity="0"/></linearGradient>`).join("") + "</defs>";

    for (let i = 0; i < 5; i++) {
        const gy = padT + (i * ih) / 4;
        svg += `<line class="sc-grid" x1="${padL}" x2="${W - padR}" y1="${gy}" y2="${gy}"/>`;
        act.slice(0, 2).forEach((m, side) => {
            const s = scale[m];
            const v = METRICS[m].invert ? s.lo + i * s.step : s.hi - i * s.step;
            svg += `<text class="sc-axis" x="${side === 0 ? padL - 8 : W - padR + 8}" y="${gy + 4}" text-anchor="${side === 0 ? "end" : "start"}" fill="${METRICS[m].color}">${esc(METRICS[m].tick(v))}</text>`;
        });
    }

    const fit = Math.max(2, Math.floor(iw / 90));
    let marks = [];
    if (data.days > 120) {
        const firsts = [];
        pts.forEach((d, i) => { if (i === 0 || d.date.slice(0, 7) !== pts[i - 1].date.slice(0, 7)) firsts.push(i); });
        const every = Math.max(1, Math.ceil(firsts.length / fit));
        marks = firsts.filter((_, k) => (firsts.length - 1 - k) % every === 0);
    } else {
        const step = Math.max(1, Math.ceil((n - 1) / (fit - 1)));
        for (let i = n - 1; i >= 0; i -= step) marks.push(i);
    }
    marks.forEach((i, k) => {
        const date = utc(pts[i].date);
        const text = data.days > 120 ? (date.getUTCMonth() === 0 || k === 0 ? fmtMonthYear : fmtMonth).format(date) : fmtShort.format(date);
        svg += `<text class="sc-axis" x="${x(i)}" y="${H - 8}" text-anchor="middle">${text}</text>`;
    });

    const line = m => smoothPath(pts.map((d, i) => [x(i), y(m, METRICS[m].get(d))]));
    const paths = {};
    for (const m of act) paths[m] = line(m);
    for (const m of act.filter(a => !METRICS[a].invert).slice(0, 2)) {
        svg += `<path d="${paths[m]} L${x(n - 1).toFixed(1)},${padT + ih} L${x(0).toFixed(1)},${padT + ih} Z" fill="url(#scg-${m})"/>`;
    }
    for (const m of act) svg += `<path d="${paths[m]}" fill="none" stroke="${METRICS[m].color}" stroke-width="2.2" stroke-linejoin="round" stroke-linecap="round"/>`;

    svg += `<line class="sc-cursor" id="scCursor" y1="${padT}" y2="${padT + ih}" hidden/>` +
        act.map(m => `<circle class="sc-dot" data-m="${m}" r="4.5" fill="${METRICS[m].color}" hidden/>`).join("") + "</svg>";

    host.innerHTML = svg + '<div class="sc-tip" id="scTip" hidden></div>';
    chartGeometry = { W, padL, padT, iw, ih, n, act, x, y };
    chartCursor = Math.min(chartCursor, n - 1);
    if (chartCursor >= 0) showTip(chartCursor);
}

function showTip(i) {
    const g = chartGeometry, host = $("scChart");
    if (!g || i < 0 || i >= g.n) return;
    chartCursor = i;
    const d = chartPoints[i], px = g.x(i);
    const cursor = $("scCursor");
    cursor.setAttribute("x1", px);
    cursor.setAttribute("x2", px);
    cursor.removeAttribute("hidden");
    host.querySelectorAll(".sc-dot").forEach(dot => {
        const m = dot.dataset.m;
        dot.setAttribute("cx", px);
        dot.setAttribute("cy", g.y(m, METRICS[m].get(d)));
        dot.removeAttribute("hidden");
    });
    const tip = $("scTip");
    tip.innerHTML = `<div class="sc-tip-d">${esc(d.label)}</div>` +
        g.act.map(m => `<div class="sc-tip-r" style="color:${METRICS[m].color}"><i style="background:${METRICS[m].color}"></i>${METRICS[m].label}: <b>${esc(METRICS[m].value(METRICS[m].get(d)))}</b></div>`).join("");
    tip.hidden = false;
    const w = tip.offsetWidth;
    tip.style.left = Math.max(0, Math.min(g.W - w, px + 14 + w > g.W ? px - 14 - w : px + 14)) + "px";
    tip.style.top = g.padT + 8 + "px";
}

function hideTip() {
    chartCursor = -1;
    const host = $("scChart");
    $("scCursor")?.setAttribute("hidden", "");
    host.querySelectorAll(".sc-dot").forEach(dot => dot.setAttribute("hidden", ""));
    const tip = $("scTip");
    if (tip) tip.hidden = true;
}

(() => {
    const host = $("scChart");
    const indexAt = clientX => {
        const g = chartGeometry;
        if (!g || g.n < 2) return 0;
        return Math.max(0, Math.min(g.n - 1, Math.round(((clientX - host.getBoundingClientRect().left - g.padL) / g.iw) * (g.n - 1))));
    };
    host.addEventListener("pointermove", e => showTip(indexAt(e.clientX)));
    host.addEventListener("pointerleave", hideTip);
    host.addEventListener("blur", hideTip);
    host.addEventListener("keydown", e => {
        if (!chartGeometry) return;
        const last = chartGeometry.n - 1;
        const next = e.key === "ArrowRight" ? (chartCursor < 0 ? 0 : chartCursor + 1) : e.key === "ArrowLeft" ? (chartCursor < 0 ? last : chartCursor - 1)
            : e.key === "Home" ? 0 : e.key === "End" ? last : null;
        if (next === null) return;
        e.preventDefault();
        showTip(Math.max(0, Math.min(last, next)));
    });
    let width = 0;
    new ResizeObserver(() => {
        const w = Math.floor(host.clientWidth);
        if (w !== width) { width = w; requestAnimationFrame(renderChart); }
    }).observe(host);
})();

const COLS = {
    keyword: { label: "Keyword", sort: r => r.query },
    impressions: { label: "Searches", tip: "How many times the website was shown in Google for this keyword (impressions)", sort: r => r.impressions, num: true },
    clicks: { label: "Clicks", sort: r => r.clicks, num: true },
    ctr: { label: "CTR", tip: "Clicks divided by searches", sort: r => r.ctr, num: true },
    position: { label: "Position", tip: "Average place in Google (1 = top result)", sort: r => r.position, num: true, ascending: true },
    page: { label: "Page", sort: r => r.page },
    change: { label: "Change", tip: "Searches compared with the previous period", sort: r => r.imprChange ?? -Infinity, num: true },
    trend: { label: "Trend", num: true }
};

const TABS = {
    appear: {
        cols: ["keyword", "impressions", "position", "page", "trend"], labels: { impressions: "Times shown" }, sort: { key: "impressions", dir: -1 },
        keep: r => r.impressions > 0, spark: r => r.trend, color: "#7c3aed",
        note: () => `<b>${num(data.keywords.length)} keywords</b> made ${esc(data.site || "kafproperties.com")} appear in Google.`
    },
    click: {
        cols: ["keyword", "clicks", "ctr", "page", "trend"], sort: { key: "clicks", dir: -1 },
        keep: r => r.clicks > 0, spark: r => r.clickTrend, color: "#8e1c67",
        note: () => `<b>${num(data.keywords.filter(r => r.clicks > 0).length)} keywords</b> brought visitors to the website (<b>${num(data.keywords.reduce((s, r) => s + r.clicks, 0))} clicks</b>).`
    },
    searches: {
        cols: ["keyword", "impressions", "clicks", "ctr", "position", "change", "trend"], sort: { key: "impressions", dir: -1 },
        keep: () => true, spark: r => r.trend, color: "#6d28d9",
        note: () => "Every keyword with searches, clicks, click rate, and average ranking position."
    }
};

function keywordRows() {
    const q = kw.q.trim().toLowerCase();
    const tab = TABS[kw.tab];
    const rows = data.keywords.filter(r =>
        tab.keep(r)
        && (kw.lang === "all" || r.language === kw.lang)
        && (kw.type === "all" || (kw.type === "brand") === r.brand)
        && (kw.group === "all" || r.group === kw.group)
        && (!q || r.query.toLowerCase().includes(q)));
    const col = COLS[kw.sort.key];
    rows.sort((a, b) => {
        const va = col.sort(a), vb = col.sort(b);
        const c = typeof va === "string" ? va.localeCompare(vb) : va - vb;
        return (c || b.impressions - a.impressions || a.query.localeCompare(b.query)) * (c ? kw.sort.dir : 1);
    });
    return rows;
}

function spark(values, color) {
    const w = 84, h = 26, max = Math.max(...values), min = Math.min(...values), span = max - min || 1;
    const pts = values.map((v, i) => `${((i * (w - 4)) / (values.length - 1) + 2).toFixed(1)},${(h - 3 - ((v - min) / span) * (h - 6)).toFixed(1)}`).join(" ");
    return `<svg class="sc-spark" width="${w}" height="${h}" viewBox="0 0 ${w} ${h}" aria-hidden="true"><polyline points="${pts}" fill="none" stroke="${color}" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"/></svg>`;
}

const chip = v => (v === null ? '<span class="sc-chg flat">–</span>' : `<span class="sc-chg ${v >= 0 ? "up" : "down"}">${v >= 0 ? "↑" : "↓"} ${fmtChange(v)}</span>`);

function barCell(value, max, color) {
    return `<div class="sc-bc"><b>${num(value)}</b><span class="sc-bt"><i style="width:${Math.max(2, share(value, max))}%;background:${color}"></i></span></div>`;
}

function renderKeywords() {
    const tab = TABS[kw.tab];
    kw.rows = keywordRows();
    const rows = kw.rows;

    $("cAppear").textContent = num(data.keywords.length);
    $("cClick").textContent = num(data.keywords.filter(r => r.clicks > 0).length);
    $("cSearches").textContent = compact(data.totals.impressions);
    $("kwNote").innerHTML = tab.note();

    const head = tab.cols.map(id => {
        const c = COLS[id], on = kw.sort.key === id;
        const label = esc((tab.labels && tab.labels[id]) || c.label);
        const inner = c.sort
            ? `<button type="button" class="sc-th" data-sort="${id}"${c.tip ? ` title="${esc(c.tip)}"` : ""}>${label}<span class="sc-arrow">${on ? (kw.sort.dir > 0 ? "↑" : "↓") : ""}</span></button>`
            : label;
        return `<th aria-sort="${on ? (kw.sort.dir > 0 ? "ascending" : "descending") : "none"}">${inner}</th>`;
    }).join("");
    $("kwTable").tHead.innerHTML = `<tr>${head}</tr>`;

    const pages = Math.max(1, Math.ceil(rows.length / kw.size));
    kw.page = Math.min(kw.page, pages);
    const start = (kw.page - 1) * kw.size;
    const slice = rows.slice(start, start + kw.size);
    const maxImpr = Math.max(1, ...rows.map(r => r.impressions)), maxClicks = Math.max(1, ...rows.map(r => r.clicks));

    const cell = (id, r) => {
        switch (id) {
            case "keyword": return `<td><span class="sc-kw" dir="auto">${esc(r.query)}</span>${r.brand ? ' <span class="an-tag ret">Brand</span>' : ""}</td>`;
            case "impressions": return `<td>${barCell(r.impressions, maxImpr, "#7c3aed")}</td>`;
            case "clicks": return `<td>${barCell(r.clicks, maxClicks, "#8e1c67")}</td>`;
            case "ctr": return `<td>${pct(r.ctr)}</td>`;
            case "position": return `<td><span class="sc-pos ${posClass(r.position)}">${r.position.toFixed(1)}</span></td>`;
            case "page": return `<td><span class="sc-page" title="${esc(r.page)}">${esc(r.page)}</span></td>`;
            case "change": return `<td>${chip(r.imprChange)}</td>`;
            default: return `<td>${spark(tab.spark(r), tab.color)}</td>`;
        }
    };
    $("kwBody").innerHTML = slice.length
        ? slice.map(r => `<tr>${tab.cols.map(id => cell(id, r)).join("")}</tr>`).join("")
        : `<tr><td colspan="${tab.cols.length}" class="an-empty">No keywords match these filters.</td></tr>`;

    $("kwInfo").textContent = rows.length ? `Showing ${num(start + 1)}–${num(start + slice.length)} of ${num(rows.length)} keywords` : "";
    $("kwPrev").disabled = kw.page <= 1;
    $("kwNext").disabled = kw.page >= pages;
    for (const t of document.querySelectorAll(".sc-tab")) {
        const on = t.dataset.tab === kw.tab;
        t.setAttribute("aria-selected", String(on));
        t.tabIndex = on ? 0 : -1;
    }

    const hiddenShare = share(data.hiddenImpressions, data.totals.impressions);
    $("kwHidden").textContent = data.hiddenImpressions > 0
        ? `Google hides rare searches for privacy: ${num(data.hiddenImpressions)} searches (${hiddenShare.toFixed(0)}%) and ${num(data.hiddenClicks)} clicks are omitted from keyword breakdown.`
        : "";
}

function pickTab(id, focus) {
    kw.tab = id;
    kw.sort = { ...TABS[id].sort };
    kw.page = 1;
    renderKeywords();
    if (focus) $("tab-" + id).focus();
}

$("kwTabs").addEventListener("click", e => { const t = e.target.closest(".sc-tab"); if (t && data) pickTab(t.dataset.tab); });
$("kwTabs").addEventListener("keydown", e => {
    const ids = Object.keys(TABS), i = ids.indexOf(kw.tab);
    const next = e.key === "ArrowRight" ? ids[(i + 1) % ids.length] : e.key === "ArrowLeft" ? ids[(i + ids.length - 1) % ids.length] : null;
    if (next && data) { e.preventDefault(); pickTab(next, true); }
});
$("kwTable").addEventListener("click", e => {
    const b = e.target.closest(".sc-th");
    if (!b || !data) return;
    const key = b.dataset.sort;
    kw.sort = kw.sort.key === key ? { key, dir: -kw.sort.dir } : { key, dir: COLS[key].num && !COLS[key].ascending ? -1 : 1 };
    kw.page = 1;
    renderKeywords();
});
const bindFilter = (id, field, event = "change") => $(id).addEventListener(event, e => { kw[field] = field === "size" ? +e.target.value : e.target.value; kw.page = 1; if (data) renderKeywords(); });
bindFilter("kwSearch", "q", "input");
bindFilter("kwLang", "lang");
bindFilter("kwType", "type");
bindFilter("kwGroup", "group");
bindFilter("kwSize", "size");
$("kwPrev").addEventListener("click", () => { kw.page--; renderKeywords(); });
$("kwNext").addEventListener("click", () => { kw.page++; renderKeywords(); });

function csvCell(v) {
    let s = String(v ?? "");
    if (typeof v === "string" && /^[=+\-@\t\r]/.test(s)) s = "'" + s;
    return '"' + s.replace(/"/g, '""') + '"';
}

$("kwCsv").addEventListener("click", () => {
    if (!data) return;
    const header = ["Keyword", "Searches (impressions)", "Clicks", "CTR %", "Average position", "Page", "Category", "Language", "Brand", "Searches change %", "Clicks change %"];
    const lines = [header, ...kw.rows.map(r => [r.query, r.impressions, r.clicks, +(r.ctr * 100).toFixed(2), r.position, r.page, r.group,
        r.language === "ar" ? "Arabic" : "English", r.brand ? "Yes" : "No",
        r.imprChange === null ? "" : +r.imprChange.toFixed(1), r.clickChange === null ? "" : +r.clickChange.toFixed(1)])];
    const blob = new Blob(["\uFEFF" + lines.map(l => l.map(csvCell).join(",")).join("\r\n")], { type: "text/csv;charset=utf-8" });
    const link = document.createElement("a");
    link.href = URL.createObjectURL(blob);
    link.download = `kafproperties-keywords-${data.from}-to-${data.to}.csv`;
    document.body.appendChild(link);
    link.click();
    link.remove();
    setTimeout(() => URL.revokeObjectURL(link.href), 1000);
});

const listItem = (main, sub, right) =>
    `<div class="sc-li"><div class="sc-li-m"><span class="sc-kw" dir="auto">${main}</span><small>${sub}</small></div><div class="sc-li-r">${right}</div></div>`;

function renderQuick() {
    const TOP3_CTR = 0.1;
    const list = data.keywords
        .filter(r => r.position > 3.5 && r.position <= 20.5 && r.impressions >= 40)
        .map(r => ({ r, extra: Math.round(r.impressions * TOP3_CTR - r.clicks) }))
        .filter(x => x.extra > 0)
        .sort((a, b) => b.extra - a.extra)
        .slice(0, 7);
    $("scQuick").innerHTML = list.length
        ? list.map(({ r, extra }) => listItem(esc(r.query), `Position ${r.position.toFixed(1)} · ${num(r.impressions)} searches · ${num(r.clicks)} clicks now`, `<span class="sc-chg up">+${num(extra)} clicks</span>`)).join("")
        : '<div class="an-empty">No keywords to show for these filters.</div>';
}

function renderMovers() {
    const risers = data.keywords.filter(r => r.imprDelta > 0).sort((a, b) => b.imprDelta - a.imprDelta).slice(0, 5);
    const fallers = data.keywords.filter(r => r.imprDelta < 0).sort((a, b) => a.imprDelta - b.imprDelta).slice(0, 3);
    const row = r => listItem(esc(r.query), `${num(r.prevImpressions)} → ${num(r.impressions)} searches`, chip(r.imprChange));
    $("scMovers").innerHTML = (risers.length ? `<h3 class="sc-h3">Rising</h3>${risers.map(row).join("")}` : "") +
        (fallers.length ? `<h3 class="sc-h3">Falling</h3>${fallers.map(row).join("")}` : "") ||
        '<div class="an-empty">No changes to show for these filters.</div>';
}

const BUCKETS = [
    ["Top 3", 1, 3, "var(--an-green)"], ["Positions 4–10 (page 1)", 4, 10, "var(--an-blue)"], ["Positions 11–20 (page 2)", 11, 20, "var(--an-orange)"],
    ["Positions 21–50", 21, 50, "#94a3b8"], ["Beyond position 50", 51, 1e9, "#cbd5e1"]
];

function renderPositions() {
    const totalClicks = data.keywords.reduce((s, r) => s + r.clicks, 0);
    $("scPos").innerHTML = BUCKETS.map(([label, lo, hi, color]) => {
        const rows = data.keywords.filter(r => { const p = Math.round(r.position); return p >= lo && p <= hi; });
        const clicks = rows.reduce((s, r) => s + r.clicks, 0);
        return `<div class="an-bar"><div class="an-bar-top"><span>${label}</span><span class="an-bar-n">${num(rows.length)} keywords · ${num(clicks)} clicks</span></div>` +
            `<div class="an-track"><div class="an-fill" style="width:${Math.max(2, share(clicks, totalClicks))}%;background:${color}"></div></div></div>`;
    }).join("");
}

function splitBlock(title, a, b) {
    const total = a.value + b.value, pa = share(a.value, total), pb = 100 - pa;
    const legend = x => `<span><i class="an-dot" style="background:${x.color}"></i><b>${num(x.value)}</b> ${x.label} <small>${(x === a ? pa : pb).toFixed(0)}%</small></span>`;
    return `<div class="sc-split"><div class="sc-split-t">${title}</div><div class="an-split" role="img" aria-label="${a.label} ${pa.toFixed(0)}%, ${b.label} ${pb.toFixed(0)}%">` +
        `<i class="seg" style="width:${pa}%;background:${a.color}"></i><i class="seg" style="width:${pb}%;background:${b.color}"></i></div><div class="sc-split-l">${legend(a)}${legend(b)}</div></div>`;
}

function renderSplits() {
    const sum = (rows, k) => rows.reduce((s, r) => s + r[k], 0);
    const brand = data.keywords.filter(r => r.brand), other = data.keywords.filter(r => !r.brand);
    $("scBrand").innerHTML =
        splitBlock("Searches", { label: "Brand", value: sum(brand, "impressions"), color: "var(--an-orange)" }, { label: "Other", value: sum(other, "impressions"), color: "var(--an-navy)" }) +
        splitBlock("Clicks", { label: "Brand", value: sum(brand, "clicks"), color: "var(--an-orange)" }, { label: "Other", value: sum(other, "clicks"), color: "var(--an-navy)" }) +
        '<p class="sc-fine">Brand searches show users looking specifically for &ldquo;KAF&rdquo;.</p>';
    const en = data.keywords.filter(r => r.language === "en"), ar = data.keywords.filter(r => r.language === "ar");
    $("scLang").innerHTML =
        splitBlock("Searches", { label: "English", value: sum(en, "impressions"), color: "var(--an-blue)" }, { label: "Arabic", value: sum(ar, "impressions"), color: "var(--an-pink)" }) +
        splitBlock("Clicks", { label: "English", value: sum(en, "clicks"), color: "var(--an-blue)" }, { label: "Arabic", value: sum(ar, "clicks"), color: "var(--an-pink)" });
}

function renderCategories() {
    const map = new Map();
    for (const r of data.keywords) {
        const g = map.get(r.group) || { group: r.group, keywords: 0, clicks: 0, impressions: 0, weighted: 0 };
        g.keywords++;
        g.clicks += r.clicks;
        g.impressions += r.impressions;
        g.weighted += r.position * r.impressions;
        map.set(r.group, g);
    }
    const rows = [...map.values()].sort((a, b) => b.impressions - a.impressions);
    const max = Math.max(1, ...rows.map(g => g.impressions));
    $("scTreat").innerHTML = rows.map(g =>
        `<div class="an-bar"><div class="an-bar-top"><span>${esc(g.group)}</span><span class="an-bar-n">${num(g.impressions)} searches · ${num(g.clicks)} clicks</span></div>` +
        `<div class="an-track"><div class="an-fill" style="width:${Math.max(2, share(g.impressions, max))}%;background:var(--an-navy)"></div></div>` +
        `<div class="sc-bar-sub">${num(g.keywords)} keywords · click rate ${pct(g.impressions ? g.clicks / g.impressions : 0)} · average position ${(g.impressions ? g.weighted / g.impressions : 0).toFixed(1)}</div></div>`).join("")
        || '<div class="an-empty">No data for these filters.</div>';
}

function renderPages() {
    const rows = showAllPages ? data.pages : data.pages.slice(0, 10);
    $("pgBody").innerHTML = rows.map(p =>
        `<tr><td><span class="sc-page sc-page-main" title="${esc(p.page)}">${esc(p.page)}</span></td><td><b>${num(p.clicks)}</b></td><td>${num(p.impressions)}</td>` +
        `<td>${pct(p.ctr)}</td><td><span class="sc-pos ${posClass(p.position)}">${p.position.toFixed(1)}</span></td>` +
        `<td>${p.topKeyword ? `<span class="sc-kw" dir="auto">${esc(p.topKeyword)}</span>` : "–"}</td></tr>`).join("");
    $("pgInfo").textContent = `Showing ${rows.length} of ${data.pages.length} pages`;
    $("pgMore").textContent = showAllPages ? "Show top 10" : "Show all pages";
    $("pgMore").hidden = data.pages.length <= 10;
}
$("pgMore").addEventListener("click", () => { showAllPages = !showAllPages; if (data) renderPages(); });

function slices(el, list, flag) {
    const rows = [...list].sort((a, b) => b[sliceMetric] - a[sliceMetric]);
    const total = rows.reduce((s, r) => s + r[sliceMetric], 0), max = Math.max(1, ...rows.map(r => r[sliceMetric]));
    const word = sliceMetric === "clicks" ? "clicks" : "searches";
    $(el).innerHTML = rows.map(r =>
        `<div class="an-bar"><div class="an-bar-top"><span>${flag && r.key !== "OTHER" ? `<span class="an-cc">${esc(r.key)}</span>` : ""}${esc(r.label)}</span>` +
        `<span class="an-bar-n">${num(r[sliceMetric])} ${word} · ${share(r[sliceMetric], total).toFixed(0)}%</span></div>` +
        `<div class="an-track"><div class="an-fill" style="width:${Math.max(2, share(r[sliceMetric], max))}%;background:${el === "scDevices" ? "var(--an-orange)" : el === "scAppear" ? "var(--an-pink)" : "var(--an-blue)"}"></div></div></div>`).join("");
}

function renderSlices() {
    slices("scCountries", data.countries, true);
    slices("scDevices", data.devices, false);
    slices("scAppear", data.appearance, false);
    document.querySelectorAll(".sc-seg").forEach(b => b.setAttribute("aria-pressed", String(b.dataset.slice === sliceMetric)));
}
document.querySelectorAll(".sc-seg").forEach(b => b.addEventListener("click", () => { sliceMetric = b.dataset.slice; if (data) renderSlices(); }));

function renderIndexing() {
    const x = data.indexing, total = x.indexed + x.notIndexed;
    $("scCrawled").textContent = `Last crawled ${fmtMedium.format(utc(x.lastCrawled))}`;
    const tile = (ok, big, small) =>
        `<div class="sc-tile ${ok ? "ok" : "warn"}"><span class="sc-tile-ic">${ic(ok ? "check" : "alert", 22)}</span><div><b>${esc(big)}</b><span>${esc(small)}</span></div></div>`;
    $("scTiles").innerHTML =
        tile(x.indexed >= total * 0.85, `${num(x.indexed)} of ${num(total)}`, "Pages indexed") +
        tile(x.sitemapStatus === "Success", x.sitemapStatus === "Success" ? "Submitted" : x.sitemapStatus, "Sitemap") +
        tile(x.mobileUsable, x.mobileUsable ? "Yes" : "No", "Mobile usable") +
        tile(x.coreWebVitals === "Good", x.coreWebVitals, "Core Web Vitals") +
        tile(!x.manualActions, x.manualActions ? "Found" : "None", "Manual actions") +
        tile(!x.securityIssues, x.securityIssues ? "Found" : "None", "Security issues");
    $("scReasons").innerHTML = x.reasons.length
        ? x.reasons.map(r => `<div class="an-bar"><div class="an-bar-top"><span>${esc(r.label)}</span><span class="an-bar-n">${num(r.count)} ${r.count === 1 ? "page" : "pages"}</span></div>` +
            `<div class="an-track"><div class="an-fill" style="width:${Math.max(2, share(r.count, x.notIndexed))}%;background:var(--an-orange)"></div></div></div>`).join("")
        : '<div class="an-empty">Every known page is indexed.</div>';
    $("scSitemap").innerHTML = `<dl class="sc-dl"><dt>File</dt><dd>${esc(x.sitemapPath)}</dd><dt>Status</dt><dd><span class="an-tag ${x.sitemapStatus === "Success" ? "ret" : "lead"}">${esc(x.sitemapStatus)}</span></dd>` +
        `<dt>Submitted</dt><dd>${fmtMedium.format(utc(x.sitemapSubmitted))}</dd><dt>Last read by Google</dt><dd>${fmtMedium.format(utc(x.sitemapLastRead))}</dd><dt>Pages found</dt><dd>${num(x.sitemapUrls)}</dd></dl>`;
}

skeleton(["scQuick", "scMovers", "scPos", "scBrand", "scLang", "scTreat", "scCountries", "scDevices", "scAppear", "scReasons", "scSitemap"], 4);
skeleton(["kwBody"], 6);
initFilters();
load();
