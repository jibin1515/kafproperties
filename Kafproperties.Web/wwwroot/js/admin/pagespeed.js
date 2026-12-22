import { $, esc, icon, fmtNumber, banner } from "./analytics-common.js";
import { STATUS_LABEL, buildCsv, buildJson, fileName } from "./pagespeed-export.js";

document.querySelectorAll("[data-icon]").forEach(el => { el.innerHTML = icon(el.dataset.icon, +el.dataset.size || 18); });

const STRATEGIES = ["mobile", "desktop"];
const results = { mobile: null, desktop: null };
const meta = { mobile: null, desktop: null };
const errors = { mobile: "", desktop: "" };
const busy = { mobile: false, desktop: false };
const seq = { mobile: 0, desktop: 0 };
const picked = { mobile: "performance", desktop: "performance" };
let activeTab = "mobile";
let testedUrl = "";
const timers = {};

const md = s => esc(s)
    .replace(/\[([^\]]+)\]\((https?:\/\/[^)\s]+)\)/g, '<a href="$2" target="_blank" rel="noopener noreferrer">$1</a>')
    .replace(/`([^`]+)`/g, "<code>$1</code>");

const tone = s => (s == null ? "na" : s >= 90 ? "good" : s >= 50 ? "avg" : "bad");
const fmtKiB = b => (b / 1024).toLocaleString("en-US", { maximumFractionDigits: 1 }) + " KiB";
const fmtMs = ms => (ms >= 1000 ? (ms / 1000).toLocaleString("en-US", { maximumFractionDigits: 2 }) + " s" : Math.round(ms) + " ms");
const label = s => (s === "mobile" ? "Mobile" : "Desktop");
const when = iso => { const d = new Date(iso); return isNaN(d) ? "" : d.toLocaleString(undefined, { dateStyle: "medium", timeStyle: "short" }); };

async function getJson(url, signal) {
    const r = await fetch(url, { credentials: "same-origin", headers: { Accept: "application/json" }, signal });
    if (r.status === 401 || r.redirected) throw new Error("Your session has expired - please sign in again.");
    const body = await r.json().catch(() => ({}));
    if (!r.ok) throw new Error(body.error || "Request failed (" + r.status + ").");
    return body;
}

const pageSel = $("psPage"), custom = $("psCustom"), runBtn = $("psRun");
const siteUrl = ($("an").dataset.site || "").replace(/\/+$/, "");
const fullUrl = u => (u.startsWith("/") ? siteUrl + u : u);

function currentPage() { return pageSel.value === "__custom" ? custom.value.trim() : pageSel.value; }
function syncCustom() { custom.hidden = pageSel.value !== "__custom"; }
function syncTarget() { $("psTarget").textContent = currentPage() ? fullUrl(currentPage()) : "(type a page address or path)"; }

pageSel.addEventListener("change", () => { syncCustom(); syncTarget(); if (!custom.hidden) custom.focus(); });
custom.addEventListener("input", syncTarget);
custom.addEventListener("keydown", e => { if (e.key === "Enter") { e.preventDefault(); runAll(false); } });
runBtn.addEventListener("click", () => runAll(false));
$("psAgain").addEventListener("click", () => runAll(true, true));
syncCustom();
syncTarget();

function runAll(refresh, again = false) {
    if (STRATEGIES.some(s => busy[s])) return;
    if (!again) {
        if (pageSel.value === "__custom" && !custom.value.trim()) { custom.focus(); banner("Type the page address or path to test, for example /contact.", "warn"); return; }
        testedUrl = currentPage();
    }
    banner(null);
    $("psResults").hidden = false;
    STRATEGIES.forEach(s => runOne(s, refresh));
    $("psResults").scrollIntoView({ block: "start", behavior: "smooth" });
}

async function runOne(strategy, refresh) {
    const mine = ++seq[strategy];
    busy[strategy] = true;
    errors[strategy] = "";
    results[strategy] = null;
    meta[strategy] = null;
    const started = Date.now();
    clearInterval(timers[strategy]);
    timers[strategy] = setInterval(() => { const el = document.getElementById("psWait-" + strategy); if (el) el.textContent = Math.round((Date.now() - started) / 1000); }, 1000);
    refreshChrome();
    renderPanel(strategy);

    const ctl = new AbortController();
    const cut = setTimeout(() => ctl.abort(), 150000);
    try {
        const qs = new URLSearchParams({ url: testedUrl, strategy, refresh: String(!!refresh) });
        const res = await getJson("/admin/pagespeed/run?" + qs, ctl.signal);
        if (mine !== seq[strategy]) return;
        results[strategy] = res.report;
        meta[strategy] = { cached: res.cached, ranAt: res.ranAt };
        picked[strategy] = "performance";
    } catch (e) {
        if (mine !== seq[strategy]) return;
        errors[strategy] = e.name === "AbortError" ? "The test took too long and was stopped. Please try again." : e.message;
    } finally {
        clearTimeout(cut);
        if (mine === seq[strategy]) {
            clearInterval(timers[strategy]);
            busy[strategy] = false;
            renderPanel(strategy);
            refreshChrome();
        }
    }
}

function refreshChrome() {
    const anyBusy = STRATEGIES.some(s => busy[s]);
    const anyDone = STRATEGIES.some(s => results[s]);
    runBtn.disabled = anyBusy;
    $("psAgain").disabled = anyBusy;
    for (const id of ["psCsv", "psJson", "psPrint"]) $(id).disabled = !anyDone;

    const first = results.mobile || results.desktop;
    $("psUrl").textContent = first ? first.finalUrl || first.requestedUrl : fullUrl(testedUrl);
    const m = meta[results.mobile ? "mobile" : "desktop"];
    $("psMeta").textContent = first
        ? [first.fetchedAt ? "Tested " + when(first.fetchedAt) : "", first.lighthouseVersion ? "Lighthouse " + first.lighthouseVersion : "",
           m && m.cached ? "cached result (use Run again for a fresh test)" : ""].filter(Boolean).join(" · ")
        : anyBusy ? "Testing - this takes about 30 to 60 seconds." : "";

    for (const s of STRATEGIES) {
        const tab = $("tab-" + s);
        const score = results[s]?.categories.find(c => c.id === "performance")?.score;
        tab.querySelector(".ps-tab-score").innerHTML = busy[s] ? '<span class="ps-spin" aria-label="Testing"></span>'
            : errors[s] ? '<span class="ps-tab-err" title="This test failed">!</span>'
            : score != null ? `<span class="ps-pill ${tone(score)}">${score}</span>` : "";
    }
}

function selectTab(strategy) {
    activeTab = strategy;
    for (const s of STRATEGIES) {
        $("tab-" + s).setAttribute("aria-selected", String(s === strategy));
        $("panel-" + s).hidden = s !== strategy;
    }
}
STRATEGIES.forEach(s => $("tab-" + s).addEventListener("click", () => selectTab(s)));
$("tabs").addEventListener("keydown", e => {
    if (e.key !== "ArrowRight" && e.key !== "ArrowLeft") return;
    const next = activeTab === "mobile" ? "desktop" : "mobile";
    selectTab(next);
    $("tab-" + next).focus();
});

function download(text, name, type) {
    const blob = new Blob([text], { type });
    const a = document.createElement("a");
    a.href = URL.createObjectURL(blob);
    a.download = name;
    document.body.appendChild(a);
    a.click();
    a.remove();
    setTimeout(() => URL.revokeObjectURL(a.href), 2000);
}
const exportUrl = () => (results.mobile || results.desktop)?.requestedUrl || testedUrl;
$("psCsv").addEventListener("click", () => download("\uFEFF" + buildCsv(results), fileName(exportUrl(), "csv"), "text/csv;charset=utf-8"));
$("psJson").addEventListener("click", () => download(buildJson(results, location.origin), fileName(exportUrl(), "json"), "application/json"));
$("psPrint").addEventListener("click", () => window.print());

let reopened = [];
window.addEventListener("beforeprint", () => {
    reopened = [...document.querySelectorAll("#psResults details:not([open])")];
    reopened.forEach(d => { d.open = true; });
});
window.addEventListener("afterprint", () => { reopened.forEach(d => { d.open = false; }); reopened = []; });

function renderPanel(strategy) {
    const el = $("panel-" + strategy);
    const keepOpen = new Set([...el.querySelectorAll("details[open][data-k]")].map(d => d.dataset.k));

    if (busy[strategy]) {
        el.innerHTML = `<div class="an-card ps-wait"><span class="ps-spin big" aria-hidden="true"></span><div><b>Testing ${label(strategy).toLowerCase()} with Google PageSpeed Insights...</b>` +
            `<p class="an-sub"><span id="psWait-${strategy}">0</span> s - a full test usually takes 30 to 60 seconds. You can switch to the other tab meanwhile.</p></div></div>`;
        return;
    }
    if (errors[strategy]) {
        el.innerHTML = `<div class="an-card ps-fail"><b>The ${label(strategy).toLowerCase()} test could not be completed</b><p>${esc(errors[strategy])}</p>` +
            `<button type="button" class="an-pill ps-btn" data-retry="${strategy}">${icon("refresh", 16)} Try again</button></div>`;
        el.querySelector("[data-retry]").addEventListener("click", () => runOne(strategy, true));
        return;
    }
    const r = results[strategy];
    if (!r) { el.innerHTML = ""; return; }

    el.innerHTML = `<h3 class="ps-print-title">${label(strategy)}</h3>` + gaugesHtml(r) + `<div class="ps-cats">${r.categories.map(c => categoryHtml(r, c)).join("")}</div>` + aboutHtml(r);
    showCategory(strategy, picked[strategy]);
    el.querySelectorAll("details[data-k]").forEach(d => { if (keepOpen.has(d.dataset.k)) d.open = true; });
    el.querySelectorAll(".ps-gauge").forEach(b => b.addEventListener("click", () => showCategory(strategy, b.dataset.cat)));
}

function showCategory(strategy, id) {
    picked[strategy] = id;
    const el = $("panel-" + strategy);
    el.querySelectorAll(".ps-gauge").forEach(b => b.setAttribute("aria-pressed", String(b.dataset.cat === id)));
    el.querySelectorAll(".ps-cat").forEach(c => { c.hidden = c.dataset.cat !== id; });
}

function gaugesHtml(r) {
    const R = 38, C = 2 * Math.PI * R;
    return `<div class="ps-gauges" role="group" aria-label="Scores. Choose one to see its details.">` + r.categories.map(c => {
        const s = c.score;
        return `<button type="button" class="ps-gauge ${tone(s)}" data-cat="${esc(c.id)}" aria-pressed="false">` +
            `<span class="ps-g-svg"><svg viewBox="0 0 100 100" width="92" height="92" aria-hidden="true"><circle class="ps-g-track" cx="50" cy="50" r="${R}"/>` +
            `<circle class="ps-g-arc" cx="50" cy="50" r="${R}" stroke-dasharray="${((s ?? 0) / 100 * C).toFixed(1)} ${C.toFixed(1)}" transform="rotate(-90 50 50)"/></svg>` +
            `<span class="ps-g-n">${s ?? "–"}</span></span><span class="ps-g-l">${esc(c.title)}</span></button>`;
    }).join("") +
        `</div><p class="ps-legend" aria-hidden="true"><span><i class="ps-dot st-fail"></i> 0-49</span><span><i class="ps-dot st-average"></i> 50-89</span><span><i class="ps-dot st-pass"></i> 90-100</span></p>`;
}

const CATEGORY_TXT = { FAST: ["good", "Good"], AVERAGE: ["avg", "Needs improvement"], SLOW: ["bad", "Poor"] };

function fieldHtml(r) {
    const blocks = [["This page", r.pageField], ["Whole site", r.originField]].filter(([, f]) => f);
    if (!blocks.length) {
        return `<section class="an-card ps-sect"><h2>Real-user experience <small>Chrome UX Report, last 28 days</small></h2>` +
            `<p class="an-empty">Google has no real-user data for this address yet - too few Chrome visitors. The lab results below still apply.</p></section>`;
    }
    return `<section class="an-card ps-sect"><h2>Real-user experience <small>Chrome UX Report, last 28 days</small></h2><div class="ps-field-grid">` +
        blocks.map(([name, f]) => {
            const passed = f.overallCategory === "FAST";
            return `<div class="ps-field"><h3>${name}<span class="ps-verdict ${passed ? "good" : "bad"}">${passed ? "Core Web Vitals passed" : f.overallCategory ? "Core Web Vitals not passed" : "Not assessed"}</span></h3>` +
                (f.originFallback ? `<p class="an-sub">Not enough data for this exact page - Google used the whole site.</p>` : "") +
                f.metrics.map(m => {
                    const [t, txt] = CATEGORY_TXT[m.category] || ["na", m.category || "-"];
                    return `<div class="ps-fm"><div class="ps-fm-top"><span>${esc(m.name)}</span><b class="ps-ink ${t}">${esc(m.display)}</b></div>` +
                        `<div class="ps-dist" role="img" aria-label="${esc(m.name)}: ${m.good}% good, ${m.needsImprovement}% needs improvement, ${m.poor}% poor. 75th percentile ${esc(m.display)}, rated ${esc(txt)}.">` +
                        `<i class="good" style="width:${m.good}%"></i><i class="avg" style="width:${m.needsImprovement}%"></i><i class="bad" style="width:${m.poor}%"></i></div>` +
                        `<div class="ps-dist-n"><span>${Math.round(m.good)}% good</span><span>${Math.round(m.needsImprovement)}% needs improvement</span><span>${Math.round(m.poor)}% poor</span></div></div>`;
                }).join("") + `</div>`;
        }).join("") + `</div></section>`;
}

const ATTENTION = new Set(["fail", "average", "info", "error"]);

function categoryHtml(r, cat) {
    const audits = r.audits.filter(a => a.category === cat.id);
    const groupName = id => r.groups.find(g => g.id === id)?.title;
    const groupText = id => r.groups.find(g => g.id === id)?.description;
    const rank = a => (a.savingsMs || 0) * 1000 + (a.savingsBytes || 0) / 1024 + (1 - (a.score ?? 1)) * 10 + (a.weight || 0) * 0.01;

    let html = `<div class="ps-cat" data-cat="${esc(cat.id)}" hidden><h3 class="ps-print-title">${esc(cat.title)}${cat.score != null ? " - " + cat.score : ""}</h3>`;

    if (cat.id === "performance") html += fieldHtml(r);
    const metrics = cat.id === "performance" ? audits.filter(a => a.group === "metrics") : [];
    if (metrics.length) {
        html += `<section class="an-card ps-sect"><h2>Lab metrics <small>measured now by Lighthouse in a controlled test</small></h2><div class="ps-metrics">` +
            metrics.map(a => `<div class="ps-metric st-${a.status}"><div class="ps-metric-top"><i class="ps-dot st-${a.status}" role="img" aria-label="${STATUS_LABEL[a.status] || ""}"></i><span>${esc(a.title)}</span></div>` +
                `<b class="ps-metric-v ps-ink ${a.status === "pass" ? "good" : a.status === "average" ? "avg" : a.status === "fail" ? "bad" : "na"}">${esc(a.displayValue || "–")}</b>` +
                `<p>${md((a.description || "").split(/(?<=\.)\s/)[0])}</p></div>`).join("") + `</div></section>`;
    }

    const rest = audits.filter(a => a.group !== "metrics");
    const attention = rest.filter(a => ATTENTION.has(a.status));
    const order = [];
    attention.forEach(a => { const g = a.group || ""; if (!order.includes(g)) order.push(g); });
    for (const g of order) {
        const list = attention.filter(a => (a.group || "") === g).sort((a, b) => rank(b) - rank(a));
        html += `<section class="an-card ps-sect"><h2>${esc(groupName(g) || (g ? "Details" : "Other checks"))} <small>${list.length} item${list.length === 1 ? "" : "s"}</small></h2>` +
            (groupText(g) ? `<p class="an-sub ps-gdesc">${md(groupText(g))}</p>` : "") +
            `<div class="ps-audits">${list.map(a => auditHtml(r.strategy, a)).join("")}</div></section>`;
    }
    if (!attention.length && !metrics.length) html += `<section class="an-card ps-sect"><p class="an-empty">Nothing to fix here.</p></section>`;

    const fold = (title, list) => list.length
        ? `<details class="ps-fold an-card" data-k="${r.strategy}-${cat.id}-${esc(title)}"><summary>${title} <span class="an-badge-n">${list.length}</span></summary><div class="ps-audits">${list.map(a => auditHtml(r.strategy, a)).join("")}</div></details>`
        : "";
    html += fold("Passed audits", rest.filter(a => a.status === "pass"));
    html += fold("Additional items to check manually", rest.filter(a => a.status === "manual"));
    html += fold("Not applicable", rest.filter(a => a.status === "na"));
    return html + `</div>`;
}

function auditHtml(strategy, a) {
    const value = a.displayValue || (a.savingsMs > 0 ? "Est. savings " + fmtMs(a.savingsMs) : a.savingsBytes > 0 ? "Est. savings " + fmtKiB(a.savingsBytes) : "");
    return `<details class="ps-audit" data-k="${strategy}-${esc(a.id)}"><summary><i class="ps-dot st-${a.status}" role="img" aria-label="${STATUS_LABEL[a.status] || ""}"></i>` +
        `<span class="ps-a-t">${md(a.title)}</span>${value ? `<span class="ps-a-v">${esc(value)}</span>` : ""}</summary>` +
        `<div class="ps-a-body">${a.description ? `<p class="ps-desc">${md(a.description)}</p>` : ""}` +
        (a.note ? `<p class="ps-note">${esc(a.note)}</p>` : "") +
        (a.warnings || []).map(w => `<p class="ps-note">${esc(w)}</p>`).join("") +
        a.tables.map(tableHtml).join("") +
        (!a.description && !a.note && !a.tables.length ? '<p class="an-empty">No further details.</p>' : "") + `</div></details>`;
}

function tableHtml(t) {
    return `<div class="ps-tbl"><table><thead><tr>${t.headings.map(h => `<th>${esc(h)}</th>`).join("")}</tr></thead><tbody>` +
        t.rows.map(row => `<tr>${row.map(c => `<td>${esc(c)}</td>`).join("")}</tr>`).join("") + `</tbody></table>` +
        (t.totalRows > t.rows.length ? `<p class="ps-more">Showing the first ${t.rows.length} of ${fmtNumber(t.totalRows)} rows.</p>` : "") + `</div>`;
}

function aboutHtml(r) {
    const e = r.environment || {};
    const rows = [
        ["Tested address", r.requestedUrl], ["Final address (after redirects)", r.finalUrl !== r.requestedUrl ? r.finalUrl : ""],
        ["Tested at", r.fetchedAt ? when(r.fetchedAt) : ""], ["Lighthouse version", r.lighthouseVersion],
        ["Device profile", e.formFactor], ["Throttling", e.throttlingMethod],
        ["Network", e.rttMs != null ? `${e.rttMs} ms round trip, ${fmtNumber(e.throughputKbps)} Kbps` : ""],
        ["CPU slowdown", e.cpuSlowdown != null ? e.cpuSlowdown + "x" : ""], ["Test duration", e.totalMs != null ? fmtMs(e.totalMs) : ""],
        ["Browser", e.userAgent]
    ].filter(([, v]) => v);
    return `<section class="an-card ps-sect ps-about"><h2>About this test</h2><div class="ps-about-grid">` +
        (r.screenshot ? `<img class="ps-shot" src="${esc(r.screenshot)}" alt="The page as Google saw it when the test finished">` : "") +
        `<dl>${rows.map(([k, v]) => `<dt>${esc(k)}</dt><dd>${esc(v)}</dd>`).join("")}</dl></div>` +
        (r.runWarnings?.length ? `<div class="an-banner warn" style="margin:1rem 0 0"><b>Google reported:</b> ${r.runWarnings.map(esc).join(" ")}</div>` : "") + `</section>`;
}

selectTab("mobile");
refreshChrome();
