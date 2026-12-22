export const STATUS_LABEL = {
    pass: "Passed", average: "Needs improvement", fail: "Failed", info: "Information", na: "Not applicable", manual: "Manual check", error: "Error"
};

export const mdToText = s => String(s ?? "").replace(/\[([^\]]+)\]\((https?:[^)\s]+)\)/g, "$1 ($2)").replace(/`([^`]+)`/g, "$1");

const safe = v => {
    if (typeof v === "number") return String(v);
    const s = String(v ?? "");
    return /^[=+\-@\t\r]/.test(s) ? "'" + s : s;
};
const cell = v => `"${safe(v).replace(/"/g, '""')}"`;
const MAX_CELL = 30000;

const detailsText = a => {
    const parts = [
        a.note,
        ...(a.warnings || []).map(w => "Warning: " + w),
        ...(a.tables || []).map(t => [
            t.headings.join(" | "),
            ...t.rows.map(r => r.join(" | ")),
            t.totalRows > t.rows.length ? `... ${t.totalRows - t.rows.length} more rows not included` : ""
        ].filter(Boolean).join("\n"))
    ].filter(Boolean).join("\n\n");
    return parts.length > MAX_CELL ? parts.slice(0, MAX_CELL) + "\n... (shortened)" : parts;
};

const HEADER = ["Device", "Section", "Category", "Group", "Audit ID", "Title", "Status", "Score (0-100)", "Value", "Savings (ms)", "Savings (KiB)", "Description", "Details"];
const scoreStatus = s => (s == null ? "" : s >= 90 ? "Good" : s >= 50 ? "Needs improvement" : "Poor");

export function buildCsv(results) {
    const rows = [HEADER];
    for (const [key, label] of [["mobile", "Mobile"], ["desktop", "Desktop"]]) {
        const r = results[key];
        if (!r) continue;
        const env = r.environment || {};

        const info = [
            ["Tested address", r.requestedUrl], ["Final address", r.finalUrl], ["Tested at (UTC)", r.fetchedAt], ["Lighthouse version", r.lighthouseVersion],
            ["Throttling", env.throttlingMethod], ["Network", env.rttMs != null ? `${env.rttMs} ms round trip, ${env.throughputKbps} Kbps` : ""],
            ["CPU slowdown", env.cpuSlowdown != null ? env.cpuSlowdown + "x" : ""], ["Browser", env.userAgent],
            ...(r.runWarnings || []).map(w => ["Run warning", w])
        ];
        for (const [name, value] of info) if (value) rows.push([label, "Test info", "", "", "", name, "", "", value, "", "", "", ""]);

        for (const c of r.categories) rows.push([label, "Category score", "", "", c.id, c.title, scoreStatus(c.score), c.score ?? "", "", "", "", "", ""]);

        for (const [scope, f] of [["This page", r.pageField], ["Whole site", r.originField]]) {
            if (!f) continue;
            for (const m of f.metrics) {
                rows.push([label, "Real-user data (Chrome UX Report)", scope, "", m.key, m.name, m.category || "", "", m.display, "", "", "",
                    `Good ${m.good}% | Needs improvement ${m.needsImprovement}% | Poor ${m.poor}%`]);
            }
        }

        const catTitle = id => r.categories.find(c => c.id === id)?.title ?? id;
        const groupTitle = id => (id ? r.groups.find(g => g.id === id)?.title ?? id : "");
        for (const a of r.audits) {
            rows.push([label, "Audit", catTitle(a.category), groupTitle(a.group), a.id, a.title, STATUS_LABEL[a.status] || a.status,
                a.score == null ? "" : Math.round(a.score * 100), a.displayValue ?? "",
                a.savingsMs ?? "", a.savingsBytes != null ? Math.round(a.savingsBytes / 102.4) / 10 : "",
                mdToText(a.description), detailsText(a)]);
        }
    }
    return rows.map(row => row.map(cell).join(",")).join("\r\n");
}

export function buildJson(results, site) {
    return JSON.stringify({
        exportedAt: new Date().toISOString(),
        site,
        source: "Google PageSpeed Insights API v5 (Lighthouse + Chrome UX Report)",
        results
    }, null, 2);
}

export function fileName(url, ext, now = new Date()) {
    let slug = "page";
    try {
        const u = new URL(url);
        slug = (u.hostname.replace(/^www\./, "") + u.pathname).replace(/[^a-z0-9]+/gi, "-").replace(/^-+|-+$/g, "").toLowerCase() || "page";
    } catch { }
    const p = n => String(n).padStart(2, "0");
    return `pagespeed-${slug}-${now.getFullYear()}${p(now.getMonth() + 1)}${p(now.getDate())}-${p(now.getHours())}${p(now.getMinutes())}.${ext}`;
}
