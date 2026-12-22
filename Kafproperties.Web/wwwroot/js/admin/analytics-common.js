export const $ = id => document.getElementById(id);

export const esc = s => String(s ?? "").replace(/[&<>"']/g, c => ({ "&": "&amp;", "<": "&lt;", ">": "&gt;", '"': "&quot;", "'": "&#39;" }[c]));

const PATHS = {
    globe: '<circle cx="12" cy="12" r="10"/><path d="M2 12h20"/><path d="M12 2a15.3 15.3 0 0 1 4 10 15.3 15.3 0 0 1-4 10 15.3 15.3 0 0 1-4-10 15.3 15.3 0 0 1 4-10z"/>',
    users: '<path d="M16 21v-2a4 4 0 0 0-4-4H6a4 4 0 0 0-4 4v2"/><circle cx="9" cy="7" r="4"/><path d="M22 21v-2a4 4 0 0 0-3-3.87"/><path d="M16 3.13a4 4 0 0 1 0 7.75"/>',
    userPlus: '<path d="M16 21v-2a4 4 0 0 0-4-4H6a4 4 0 0 0-4 4v2"/><circle cx="9" cy="7" r="4"/><line x1="19" x2="19" y1="8" y2="14"/><line x1="22" x2="16" y1="11" y2="11"/>',
    repeat: '<path d="m17 2 4 4-4 4"/><path d="M3 11v-1a4 4 0 0 1 4-4h14"/><path d="m7 22-4-4 4-4"/><path d="M21 13v1a4 4 0 0 1-4 4H3"/>',
    file: '<path d="M14.5 2H6a2 2 0 0 0-2 2v16a2 2 0 0 0 2 2h12a2 2 0 0 0 2-2V7.5L14.5 2z"/><polyline points="14 2 14 8 20 8"/><line x1="16" x2="8" y1="13" y2="13"/><line x1="16" x2="8" y1="17" y2="17"/><line x1="10" x2="8" y1="9" y2="9"/>',
    eye: '<path d="M2 12s3-7 10-7 10 7 10 7-3 7-10 7-10-7-10-7Z"/><circle cx="12" cy="12" r="3"/>',
    clock: '<circle cx="12" cy="12" r="10"/><polyline points="12 6 12 12 16 14"/>',
    calendar: '<rect width="18" height="18" x="3" y="4" rx="2"/><line x1="16" x2="16" y1="2" y2="6"/><line x1="8" x2="8" y1="2" y2="6"/><line x1="3" x2="21" y1="10" y2="10"/>',
    chevron: '<path d="m6 9 6 6 6-6"/>',
    compass: '<circle cx="12" cy="12" r="10"/><polygon points="16.24 7.76 14.12 14.12 7.76 16.24 9.88 9.88 16.24 7.76"/>',
    monitor: '<rect width="20" height="14" x="2" y="3" rx="2"/><line x1="8" x2="16" y1="21" y2="21"/><line x1="12" x2="12" y1="17" y2="21"/>',
    pin: '<path d="M20 10c0 6-8 12-8 12s-8-6-8-12a8 8 0 0 1 16 0Z"/><circle cx="12" cy="10" r="3"/>',
    click: '<path d="m9 9 5 12 1.774-5.226L21 14 9 9z"/><path d="m16.071 16.071 4.243 4.243"/><path d="m7.188 2.239.777 2.897M5.136 7.965l-2.898-.777M13.95 4.05l-2.122 2.122m-5.657 5.656-2.12 2.122"/>',
    bot: '<path d="M12 8V4H8"/><rect width="16" height="12" x="4" y="8" rx="2"/><path d="M2 14h2"/><path d="M20 14h2"/><path d="M15 13v2"/><path d="M9 13v2"/>',
    layers: '<path d="m12.83 2.18a2 2 0 0 0-1.66 0L2.6 6.08a1 1 0 0 0 0 1.83l8.58 3.91a2 2 0 0 0 1.66 0l8.58-3.9a1 1 0 0 0 0-1.83Z"/><path d="m22 17.65-9.17 4.16a2 2 0 0 1-1.66 0L2 17.65"/><path d="m22 12.65-9.17 4.16a2 2 0 0 1-1.66 0L2 12.65"/>',
    languages: '<path d="m5 8 6 6"/><path d="m4 14 6-6 2-3"/><path d="M2 5h12"/><path d="M7 2h1"/><path d="m22 22-5-10-5 10"/><path d="M14 18h6"/>',
    gauge: '<path d="m12 14 4-4"/><path d="M3.34 19a10 10 0 1 1 17.32 0"/>',
    smartphone: '<rect width="14" height="20" x="5" y="2" rx="2" ry="2"/><path d="M12 18h.01"/>',
    download: '<path d="M21 15v4a2 2 0 0 1-2 2H5a2 2 0 0 1-2-2v-4"/><polyline points="7 10 12 15 17 10"/><line x1="12" x2="12" y1="15" y2="3"/>',
    printer: '<polyline points="6 9 6 2 18 2 18 9"/><path d="M6 18H4a2 2 0 0 1-2-2v-5a2 2 0 0 1 2-2h16a2 2 0 0 1 2 2v5a2 2 0 0 1-2 2h-2"/><rect width="12" height="8" x="6" y="14"/>',
    refresh: '<path d="M21 12a9 9 0 1 1-9-9c2.52 0 4.93 1 6.74 2.74L21 8"/><path d="M21 3v5h-5"/>',
    play: '<polygon points="6 3 20 12 6 21 6 3"/>',
    external: '<path d="M15 3h6v6"/><path d="M10 14 21 3"/><path d="M18 13v6a2 2 0 0 1-2 2H5a2 2 0 0 1-2-2V8a2 2 0 0 1 2-2h6"/>'
};

export const icon = (name, size = 22) =>
    `<svg class="an-ic" width="${size}" height="${size}" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true">${PATHS[name] || ""}</svg>`;

export const fmtNumber = n => new Intl.NumberFormat("en-US").format(n ?? 0);

export function fmtDuration(sec) {
    sec = Math.round(sec || 0);
    if (sec < 60) return sec + "s";
    const m = Math.floor(sec / 60), s = sec % 60;
    return m < 60 ? `${m}m ${String(s).padStart(2, "0")}s` : `${Math.floor(m / 60)}h ${String(m % 60).padStart(2, "0")}m`;
}

export function fmtDateTime(iso, timeZone) {
    try {
        return new Intl.DateTimeFormat("en-US", { timeZone, month: "short", day: "numeric", hour: "2-digit", minute: "2-digit", hour12: false }).format(new Date(iso));
    } catch { return new Date(iso).toLocaleString(); }
}

const EVENT_LABELS = {
    phone_click: "Phone calls", whatsapp_click: "WhatsApp chats", email_click: "E-mail clicks", map_click: "Directions / map",
    appointment_click: "Appointment calls", social_click: "Social media", download_click: "Downloads"
};
export const eventLabel = k => EVENT_LABELS[k] || k;

const LEAD_LABELS = { contact: "Contact enquiry", general: "Contact enquiry", career: "Career application", newsletter: "Newsletter" };
export const leadLabel = k => LEAD_LABELS[k] || k;

const BOT_LABELS = {
    search_engine: "Search engines", seo_tool: "SEO tools", social_preview: "Link previews", ai_crawler: "AI crawlers",
    monitoring: "Monitoring", scraper: "Scripts & scanners", headless: "Automated browsers", suspected_bot: "Suspected bots", unknown_bot: "Unidentified bots"
};
export const botLabel = k => BOT_LABELS[k] || k;

const KEY = "kaf_an_filters";
const RANGES = [["today", "Today"], ["yesterday", "Yesterday"], ["week", "This Week"], ["last7", "Last 7 Days"], ["last30", "Last 30 Days"],
    ["month", "This Month"], ["lastmonth", "Last Month"], ["3months", "Last 3 Months"], ["year", "This Year"], ["all", "All Time"]];

const hourLabel = h => { h = h % 24; return h === 0 ? "12 AM" : h < 12 ? h + " AM" : h === 12 ? "12 PM" : (h - 12) + " PM"; };

export function initFilters(onChange) {
    let saved = {};
    try { saved = JSON.parse(localStorage.getItem(KEY) || "{}"); } catch { }
    const state = {
        range: RANGES.some(r => r[0] === saved.range) ? saved.range : "month",
        hf: Number.isInteger(saved.hf) && saved.hf >= 0 && saved.hf < 24 ? saved.hf : 0,
        ht: Number.isInteger(saved.ht) && saved.ht >= 1 && saved.ht <= 24 ? saved.ht : 24
    };

    const range = $("fRange"), from = $("fFrom"), to = $("fTo"), btn = $("fHoursBtn"), panel = $("fHoursPanel");
    range.innerHTML = RANGES.map(([v, l]) => `<option value="${v}">${l}</option>`).join("");
    from.innerHTML = Array.from({ length: 24 }, (_, h) => `<option value="${h}">${hourLabel(h)}</option>`).join("");
    to.innerHTML = Array.from({ length: 24 }, (_, h) => `<option value="${h + 1}">${hourLabel(h + 1)}</option>`).join("");

    const paint = () => {
        range.value = state.range; from.value = state.hf; to.value = state.ht;
        const all = state.hf === 0 && state.ht === 24;
        $("fHoursText").textContent = all ? "All hours" : `${hourLabel(state.hf)} – ${hourLabel(state.ht)}`;
    };
    const commit = () => {
        try { localStorage.setItem(KEY, JSON.stringify(state)); } catch { }
        paint();
        onChange(state);
    };

    range.addEventListener("change", () => { state.range = range.value; commit(); });
    from.addEventListener("change", () => { state.hf = +from.value; commit(); });
    to.addEventListener("change", () => { state.ht = +to.value; commit(); });
    $("fHoursReset").addEventListener("click", () => { state.hf = 0; state.ht = 24; commit(); });

    const setOpen = open => { panel.hidden = !open; btn.setAttribute("aria-expanded", String(open)); };
    btn.addEventListener("click", e => { e.stopPropagation(); setOpen(panel.hidden); });
    panel.addEventListener("click", e => e.stopPropagation());
    document.addEventListener("click", () => setOpen(false));
    document.addEventListener("keydown", e => { if (e.key === "Escape") setOpen(false); });

    paint();
    return state;
}

const qs = (s, extra = {}) => new URLSearchParams({ range: s.range, hf: s.hf, ht: s.ht, ...extra }).toString();

async function readJson(response) {
    const r = await response;
    if (!r.ok) {
        let msg = "Could not read the analytics data.";
        try { const err = await r.json(); if (err?.error) msg = err.error; } catch { }
        throw new Error(msg);
    }
    return r.json();
}

function getJson(url) {
    return readJson(fetch(url, { credentials: "same-origin", headers: { Accept: "application/json" } }));
}

export function fetchReport(s, extra = {}) {
    const q = qs(s, extra);
    if (window.__anEarly && window.__anEarly.q === q) {
        const p = window.__anEarly.p;
        window.__anEarly = null;
        return readJson(p);
    }
    return getJson("/admin/analytics/data?" + q);
}

export const fetchVisits = (s, skip, take, bots) => getJson("/admin/analytics/visits?" + qs(s, { skip, take, bots }));

export const clock = (iso, timeZone) => {
    try { return new Intl.DateTimeFormat("en-GB", { timeZone, hour: "2-digit", minute: "2-digit", second: "2-digit", hour12: false }).format(new Date(iso)); }
    catch { return new Date(iso).toLocaleTimeString(); }
};

export function setLive(state, res, tz) {
    const el = $("anLive");
    if (!el) return;
    el.dataset.state = state;
    $("anLiveText").textContent =
        state === "ok" ? `Up to date · ${clock(res.generatedAt, tz)}`
        : state === "stale" ? "Showing saved data · retrying"
        : "Connection lost · retrying";

    if ($("anActiveNowText")) {
        const active = res?.report?.summary?.activeNow || 0;
        $("anActiveNowText").textContent = `${active} active now`;
    }
}

export function startLive(refresh, interval = 15000) {
    setInterval(() => { if (document.visibilityState === "visible") refresh(false); }, interval);
    document.addEventListener("visibilitychange", () => { if (document.visibilityState === "visible") refresh(false); });
    window.addEventListener("pageshow", e => { if (e.persisted) refresh(false); });
    $("anRefresh")?.addEventListener("click", () => refresh(true));
}

export const spin = on => $("anRefresh")?.classList.toggle("is-spinning", on);

export function skeleton(ids, lines = 3) {
    ids.forEach(id => {
        const el = $(id);
        if (!el) return;
        el.innerHTML = Array.from({ length: lines }, () =>
            '<div class="an-skel-row"><span class="an-skel"></span></div>').join("");
    });
}

export function banner(text, kind = "warn") {
    const el = $("anBanner");
    if (!el) return;
    el.hidden = !text;
    el.className = "an-banner " + kind;
    el.textContent = text || "";
}

export function bars(el, list, color, { code = false, label = x => x } = {}) {
    if (!el) return;
    el.innerHTML = list && list.length
        ? list.map(s => `<div class="an-bar"><div class="an-bar-top"><span>${code && s.code ? `<span class="an-cc">${esc(s.code)}</span>` : ""}${esc(label(s.label))}</span>` +
            `<span class="an-bar-n">${fmtNumber(s.count)} · ${s.percent}%</span></div>` +
            `<div class="an-track"><div class="an-fill" style="width:${Math.max(2, s.percent)}%;background:${color}"></div></div></div>`).join("")
        : '<div class="an-empty">No data for this period</div>';
}

export function drawChart(el, days) {
    if (!el) return;
    if (!days || !days.length) {
        el.innerHTML = '<div class="an-empty" style="padding: 2.5rem 0;">No trend data available</div>';
        return;
    }

    const maxVal = Math.max(10, ...days.map(d => d.visits || 0));
    const step = Math.ceil(maxVal / 4);
    const chartMax = step * 4;

    const width = 680;
    const height = 240;
    const padding = { top: 20, right: 20, bottom: 35, left: 40 };
    const chartWidth = width - padding.left - padding.right;
    const chartHeight = height - padding.top - padding.bottom;
    const barWidth = Math.floor(chartWidth / days.length) - 6;

    let gridLines = "";
    for (let i = 0; i <= 4; i++) {
        const val = i * step;
        const y = padding.top + chartHeight - (val / chartMax) * chartHeight;
        gridLines += `<line class="an-grid-line" x1="${padding.left}" y1="${y}" x2="${width - padding.right}" y2="${y}" />`;
        gridLines += `<text class="an-axis-t" x="${padding.left - 8}" y="${y + 4}" text-anchor="end">${val}</text>`;
    }

    let barsSvg = "";
    days.forEach((d, idx) => {
        const x = padding.left + idx * (chartWidth / days.length) + 3;
        const barH = Math.max(3, (d.visits / chartMax) * chartHeight);
        const y = padding.top + chartHeight - barH;
        const parts = d.label.split(" ");
        barsSvg += `
        <g class="an-col" tabindex="0" data-date="${esc(d.date)}" data-label="${esc(d.label)}" data-visits="${d.visits}">
            <rect class="an-bar-fill" x="${x}" y="${y}" width="${barWidth}" height="${barH}" rx="3" />
            <rect class="an-hit" x="${x - 2}" y="${padding.top}" width="${barWidth + 4}" height="${chartHeight}" />
            <text class="an-axis-t" x="${x + barWidth / 2}" y="${height - 12}" text-anchor="middle">${esc((parts[0] || "") + " " + (parts[1] || ""))}</text>
        </g>`;
    });

    el.innerHTML = `
    <div class="an-chart">
        <svg viewBox="0 0 ${width} ${height}" preserveAspectRatio="xMidYMid meet" role="img" aria-label="Sessions trend over the last 14 days">
            ${gridLines}
            ${barsSvg}
        </svg>
        <div id="chartTip" class="an-tip" hidden></div>
    </div>`;

    const tip = el.querySelector("#chartTip");
    el.querySelectorAll(".an-col").forEach(col => {
        const show = () => {
            const label = col.dataset.label;
            const visits = col.dataset.visits;
            tip.innerHTML = `<b>${fmtNumber(visits)} visits</b><span>${esc(label)}</span>`;
            const rect = col.querySelector(".an-bar-fill").getBoundingClientRect();
            const parentRect = el.getBoundingClientRect();
            tip.style.left = (rect.left - parentRect.left + rect.width / 2) + "px";
            tip.style.top = (rect.top - parentRect.top - 8) + "px";
            tip.hidden = false;
        };
        const hide = () => { tip.hidden = true; };
        col.addEventListener("mouseenter", show);
        col.addEventListener("focus", show);
        col.addEventListener("mouseleave", hide);
        col.addEventListener("blur", hide);
    });
}
