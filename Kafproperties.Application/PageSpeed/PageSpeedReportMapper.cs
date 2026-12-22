using System.Globalization;
using System.Text.Json;

namespace Kafproperties.Application.PageSpeed
{
    public static class PageSpeedReportMapper
    {
        private const int MaxRows = 100;
        private const int MaxCell = 400;
        private const int MaxTables = 8;

        private static readonly CultureInfo Inv = CultureInfo.InvariantCulture;
        private static readonly string[] CategoryOrder = ["performance", "accessibility", "best-practices", "seo"];
        private static readonly string[] FieldOrder =
        [
            "LARGEST_CONTENTFUL_PAINT_MS", "INTERACTION_TO_NEXT_PAINT", "CUMULATIVE_LAYOUT_SHIFT_SCORE",
            "FIRST_CONTENTFUL_PAINT_MS", "EXPERIMENTAL_TIME_TO_FIRST_BYTE", "FIRST_INPUT_DELAY_MS"
        ];

        public static PageSpeedReport Map(JsonElement root, string strategy)
        {
            if (!TryObj(root, "lighthouseResult", out var lh))
                throw new PageSpeedException("Google did not return a Lighthouse result for this page.");

            TryObj(lh, "audits", out var auditsJson);
            TryObj(lh, "environment", out var env);
            TryObj(lh, "configSettings", out var cfg);
            TryObj(cfg, "throttling", out var throttling);
            TryObj(lh, "timing", out var timing);

            var categories = new List<PageSpeedCategory>();
            var audits = new List<PageSpeedAudit>();
            if (TryObj(lh, "categories", out var cats))
            {
                foreach (var cat in cats.EnumerateObject().OrderBy(p => OrderIndex(CategoryOrder, p.Name)))
                {
                    categories.Add(new PageSpeedCategory
                    {
                        Id = cat.Name,
                        Title = Str(cat.Value, "title") ?? cat.Name,
                        Score = Score100(Num(cat.Value, "score"))
                    });

                    if (cat.Value.ValueKind != JsonValueKind.Object || !cat.Value.TryGetProperty("auditRefs", out var refs) || refs.ValueKind != JsonValueKind.Array)
                        continue;

                    foreach (var r in refs.EnumerateArray())
                    {
                        var id = Str(r, "id");
                        if (id is null || Str(r, "group") == "hidden") continue;
                        if (auditsJson.ValueKind != JsonValueKind.Object || !auditsJson.TryGetProperty(id, out var a)) continue;
                        audits.Add(MapAudit(cat.Name, id, r, a));
                    }
                }
            }

            if (categories.All(c => c.Score is null) && TryObj(lh, "runtimeError", out var err))
            {
                var msg = Str(err, "message") ?? Str(err, "code") ?? "unknown error";
                throw new PageSpeedException($"Google could not test this page: {msg}");
            }

            var groups = new List<PageSpeedGroup>();
            if (TryObj(lh, "categoryGroups", out var groupsJson))
            {
                foreach (var g in groupsJson.EnumerateObject())
                    groups.Add(new PageSpeedGroup { Id = g.Name, Title = Str(g.Value, "title") ?? g.Name, Description = Str(g.Value, "description") });
            }

            return new PageSpeedReport
            {
                Strategy = strategy,
                RequestedUrl = Str(lh, "requestedUrl") ?? string.Empty,
                FinalUrl = Str(lh, "finalDisplayedUrl") ?? Str(lh, "finalUrl") ?? Str(root, "id") ?? string.Empty,
                FetchedAt = Str(lh, "fetchTime") ?? Str(root, "analysisUTCTimestamp"),
                LighthouseVersion = Str(lh, "lighthouseVersion"),
                Environment = new PageSpeedEnvironment
                {
                    UserAgent = Str(env, "networkUserAgent") ?? Str(lh, "userAgent"),
                    FormFactor = Str(cfg, "formFactor"),
                    ThrottlingMethod = Str(cfg, "throttlingMethod"),
                    RttMs = Num(throttling, "rttMs"),
                    ThroughputKbps = Num(throttling, "throughputKbps"),
                    CpuSlowdown = Num(throttling, "cpuSlowdownMultiplier"),
                    BenchmarkIndex = Num(env, "benchmarkIndex"),
                    TotalMs = Num(timing, "total")
                },
                RunWarnings = Strings(lh, "runWarnings"),
                Categories = categories,
                Groups = groups,
                Audits = audits,
                PageField = MapField(root, "loadingExperience"),
                OriginField = MapField(root, "originLoadingExperience"),
                Screenshot = Screenshot(auditsJson)
            };
        }

        private static PageSpeedAudit MapAudit(string categoryId, string id, JsonElement auditRef, JsonElement a)
        {
            var score = Num(a, "score");
            TryObj(a, "details", out var details);

            return new PageSpeedAudit
            {
                Id = id,
                Title = Str(a, "title") ?? id,
                Description = Str(a, "description"),
                Category = categoryId,
                Group = Str(auditRef, "group"),
                Weight = Num(auditRef, "weight") ?? 0,
                Acronym = Str(auditRef, "acronym"),
                Score = score,
                Status = StatusOf(Str(a, "scoreDisplayMode"), score),
                DisplayValue = Str(a, "displayValue"),
                NumericValue = Num(a, "numericValue"),
                NumericUnit = Str(a, "numericUnit"),
                SavingsMs = Num(details, "overallSavingsMs"),
                SavingsBytes = Num(details, "overallSavingsBytes"),
                Note = Str(a, "errorMessage") ?? Str(a, "explanation"),
                Warnings = Strings(a, "warnings"),
                Tables = MapTables(details)
            };
        }

        private static string StatusOf(string? mode, double? score) => mode switch
        {
            "notApplicable" => "na",
            "manual" => "manual",
            "error" => "error",
            "informative" => "info",
            _ => score is null ? "info" : score >= 0.9 ? "pass" : score >= 0.5 ? "average" : "fail"
        };

        private static List<PageSpeedTable> MapTables(JsonElement details)
        {
            var tables = new List<PageSpeedTable>();
            CollectTables(details, tables, 0);
            return tables;
        }

        private static void CollectTables(JsonElement d, List<PageSpeedTable> tables, int depth)
        {
            if (d.ValueKind != JsonValueKind.Object || depth > 4 || tables.Count >= MaxTables) return;

            switch (Str(d, "type"))
            {
                case "table":
                case "opportunity":
                    AddTable(d, tables);
                    break;

                case "list":
                    if (!d.TryGetProperty("items", out var items) || items.ValueKind != JsonValueKind.Array) break;
                    var loose = new List<List<string>>();
                    foreach (var item in items.EnumerateArray())
                    {
                        if (Str(item, "type") is "node" or "text" or "code" or "url" or "link" or "source-location")
                            loose.Add([Cell(item, null)]);
                        else
                            CollectTables(item, tables, depth + 1);
                    }
                    if (loose.Count > 0)
                        tables.Add(new PageSpeedTable { Headings = ["Item"], Rows = loose.Take(MaxRows).ToList(), TotalRows = loose.Count });
                    break;

                case "checklist":
                    if (!d.TryGetProperty("items", out var checks) || checks.ValueKind != JsonValueKind.Object) break;
                    var checkRows = checks.EnumerateObject()
                        .Select(c => new List<string> { Str(c.Value, "label") ?? c.Name, c.Value.TryGetProperty("value", out var v) && v.ValueKind == JsonValueKind.True ? "Yes" : "No" })
                        .ToList();
                    if (checkRows.Count > 0) tables.Add(new PageSpeedTable { Headings = ["Check", "Result"], Rows = checkRows, TotalRows = checkRows.Count });
                    break;

                case "criticalrequestchain":
                case "network-tree":
                    if (!d.TryGetProperty("chains", out var chains) || chains.ValueKind != JsonValueKind.Object) break;
                    var chainRows = new List<List<string>>();
                    FlattenChain(chains, 0, chainRows);
                    if (chainRows.Count > 0)
                        tables.Add(new PageSpeedTable { Headings = ["URL", "Duration", "Transfer size"], Rows = chainRows.Take(MaxRows).ToList(), TotalRows = chainRows.Count });
                    break;
            }
        }

        private static void AddTable(JsonElement d, List<PageSpeedTable> tables)
        {
            if (!d.TryGetProperty("headings", out var hs) || hs.ValueKind != JsonValueKind.Array) return;
            if (!d.TryGetProperty("items", out var items) || items.ValueKind != JsonValueKind.Array) return;

            var cols = new List<(string Key, string Label, string? Type)>();
            foreach (var h in hs.EnumerateArray())
            {
                var key = Str(h, "key");
                if (string.IsNullOrEmpty(key)) continue;
                var label = Str(h, "label") ?? Str(h, "text");
                cols.Add((key, string.IsNullOrWhiteSpace(label) ? key : label, Str(h, "valueType") ?? Str(h, "itemType")));
            }
            if (cols.Count == 0) return;

            var rows = new List<List<string>>();
            var total = 0;
            foreach (var item in items.EnumerateArray())
            {
                total++;
                if (rows.Count >= MaxRows || item.ValueKind != JsonValueKind.Object) continue;
                rows.Add(cols.Select(c => item.TryGetProperty(c.Key, out var v) ? Cell(v, c.Type) : string.Empty).ToList());
            }
            if (total == 0) return;

            tables.Add(new PageSpeedTable { Headings = cols.Select(c => c.Label).ToList(), Rows = rows, TotalRows = total });
        }

        private static void FlattenChain(JsonElement chains, int depth, List<List<string>> rows)
        {
            foreach (var chain in chains.EnumerateObject())
            {
                if (rows.Count >= 500) return;
                var node = chain.Value;
                string url;
                double? ms, size;
                if (TryObj(node, "request", out var req))
                {
                    url = Str(req, "url") ?? string.Empty;
                    var start = Num(req, "startTime");
                    var end = Num(req, "endTime");
                    ms = start is not null && end is not null ? (end - start) * 1000 : null;
                    size = Num(req, "transferSize");
                }
                else
                {
                    url = Str(node, "url") ?? string.Empty;
                    ms = Num(node, "navStartToEndTime");
                    size = Num(node, "transferSize");
                }

                var indent = depth == 0 ? string.Empty : new string(' ', depth * 2) + "↳ ";
                rows.Add([Truncate(indent + url), ms is null ? string.Empty : FormatNumber(ms.Value, "ms"), size is null ? string.Empty : FormatNumber(size.Value, "bytes")]);
                if (TryObj(node, "children", out var children)) FlattenChain(children, depth + 1, rows);
            }
        }

        private static string Cell(JsonElement v, string? valueType) => Truncate(v.ValueKind switch
        {
            JsonValueKind.String => v.GetString() ?? string.Empty,
            JsonValueKind.Number => FormatNumber(v.GetDouble(), valueType),
            JsonValueKind.True => "Yes",
            JsonValueKind.False => "No",
            JsonValueKind.Object => ObjectCell(v),
            JsonValueKind.Array => string.Join(", ", v.EnumerateArray().Select(x => Cell(x, valueType))),
            _ => string.Empty
        });

        private static string ObjectCell(JsonElement v)
        {
            switch (Str(v, "type"))
            {
                case "node":
                    return string.Join(" — ", new[] { Str(v, "selector") ?? Str(v, "nodeLabel"), Str(v, "snippet") }.Where(s => !string.IsNullOrWhiteSpace(s)));
                case "link":
                    var text = Str(v, "text");
                    var url = Str(v, "url");
                    return text is null ? url ?? string.Empty : url is null ? text : $"{text} ({url})";
                case "url":
                case "code":
                case "text":
                    return Str(v, "value") ?? string.Empty;
                case "numeric":
                    return v.TryGetProperty("value", out var n) && n.ValueKind == JsonValueKind.Number ? FormatNumber(n.GetDouble(), null) : string.Empty;
                case "source-location":
                    var line = Num(v, "line");
                    var col = Num(v, "column");
                    return (Str(v, "url") ?? string.Empty) + (line is null ? string.Empty : ":" + (line.Value + 1).ToString("0", Inv) + (col is null ? string.Empty : ":" + (col.Value + 1).ToString("0", Inv)));
                default:
                    return string.Empty;
            }
        }

        private static string FormatNumber(double n, string? valueType) => valueType switch
        {
            "bytes" => (n / 1024).ToString("0.#", Inv) + " KiB",
            "ms" or "timespanMs" or "duration" => (n >= 100 ? n.ToString("0", Inv) : n.ToString("0.#", Inv)) + " ms",
            _ => n == Math.Floor(n) ? n.ToString("0", Inv) : n.ToString("0.###", Inv)
        };

        private static string Truncate(string s) => s.Length > MaxCell ? s[..MaxCell] + "…" : s;

        private static PageSpeedField? MapField(JsonElement root, string property)
        {
            if (!TryObj(root, property, out var e) || !TryObj(e, "metrics", out var metrics)) return null;

            var list = new List<PageSpeedFieldMetric>();
            foreach (var m in metrics.EnumerateObject().OrderBy(p => OrderIndex(FieldOrder, p.Name)))
            {
                var percentile = Num(m.Value, "percentile");
                if (percentile is null) continue;

                var isCls = m.Name.Contains("LAYOUT_SHIFT", StringComparison.Ordinal);
                var value = isCls ? percentile.Value / 100 : percentile.Value;
                var share = new double[3];
                if (m.Value.TryGetProperty("distributions", out var dist) && dist.ValueKind == JsonValueKind.Array)
                {
                    var i = 0;
                    foreach (var d in dist.EnumerateArray())
                    {
                        if (i == 3) break;
                        share[i++] = Math.Round((Num(d, "proportion") ?? 0) * 100, 1);
                    }
                }

                list.Add(new PageSpeedFieldMetric
                {
                    Key = m.Name,
                    Name = FieldName(m.Name),
                    Value = value,
                    Display = isCls ? value.ToString("0.##", Inv) : value >= 1000 ? (value / 1000).ToString("0.#", Inv) + " s" : value.ToString("0", Inv) + " ms",
                    Category = Str(m.Value, "category"),
                    Good = share[0],
                    NeedsImprovement = share[1],
                    Poor = share[2]
                });
            }
            if (list.Count == 0) return null;

            return new PageSpeedField
            {
                Id = Str(e, "id"),
                OverallCategory = Str(e, "overall_category"),
                OriginFallback = e.TryGetProperty("origin_fallback", out var f) && f.ValueKind == JsonValueKind.True,
                Metrics = list
            };
        }

        private static string FieldName(string key) => key switch
        {
            "LARGEST_CONTENTFUL_PAINT_MS" => "Largest Contentful Paint (LCP)",
            "INTERACTION_TO_NEXT_PAINT" => "Interaction to Next Paint (INP)",
            "CUMULATIVE_LAYOUT_SHIFT_SCORE" => "Cumulative Layout Shift (CLS)",
            "FIRST_CONTENTFUL_PAINT_MS" => "First Contentful Paint (FCP)",
            "EXPERIMENTAL_TIME_TO_FIRST_BYTE" => "Time to First Byte (TTFB)",
            "FIRST_INPUT_DELAY_MS" => "First Input Delay (FID)",
            _ => Inv.TextInfo.ToTitleCase(key.ToLowerInvariant().Replace('_', ' '))
        };

        private static string? Screenshot(JsonElement auditsJson)
        {
            if (auditsJson.ValueKind != JsonValueKind.Object || !auditsJson.TryGetProperty("final-screenshot", out var shot)) return null;
            if (!TryObj(shot, "details", out var details)) return null;
            var data = Str(details, "data");
            return data is not null && (data.StartsWith("data:image/jpeg;base64,", StringComparison.Ordinal)
                                        || data.StartsWith("data:image/png;base64,", StringComparison.Ordinal)
                                        || data.StartsWith("data:image/webp;base64,", StringComparison.Ordinal))
                ? data
                : null;
        }

        private static int OrderIndex(string[] order, string name)
        {
            var i = Array.IndexOf(order, name);
            return i < 0 ? int.MaxValue : i;
        }

        private static int? Score100(double? score) => score is null ? null : (int)Math.Round(score.Value * 100, MidpointRounding.AwayFromZero);

        private static bool TryObj(JsonElement e, string name, out JsonElement value)
        {
            if (e.ValueKind == JsonValueKind.Object && e.TryGetProperty(name, out value) && value.ValueKind == JsonValueKind.Object) return true;
            value = default;
            return false;
        }

        private static string? Str(JsonElement e, string name) =>
            e.ValueKind == JsonValueKind.Object && e.TryGetProperty(name, out var v) && v.ValueKind == JsonValueKind.String ? v.GetString() : null;

        private static double? Num(JsonElement e, string name) =>
            e.ValueKind == JsonValueKind.Object && e.TryGetProperty(name, out var v) && v.ValueKind == JsonValueKind.Number && v.TryGetDouble(out var d) ? d : null;

        private static List<string> Strings(JsonElement e, string name)
        {
            var list = new List<string>();
            if (e.ValueKind == JsonValueKind.Object && e.TryGetProperty(name, out var arr) && arr.ValueKind == JsonValueKind.Array)
                list.AddRange(arr.EnumerateArray().Where(x => x.ValueKind == JsonValueKind.String).Select(x => x.GetString()!));
            return list;
        }
    }
}
