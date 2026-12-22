namespace Kafproperties.Web.SearchConsole
{
    public static class SearchConsoleDemo
    {
        public const string Site = "kafproperties.com";

        private static readonly Dictionary<string, int> RangeDays = new(StringComparer.OrdinalIgnoreCase)
        {
            ["7d"] = 7, ["28d"] = 28, ["3m"] = 90, ["6m"] = 180, ["12m"] = 365, ["16m"] = 480
        };

        private sealed record Share(string Key, string Label, double Impressions, double Clicks);

        private static readonly Share[] Countries =
        [
            new("KW", "Kuwait", .68, .74),
            new("AE", "United Arab Emirates", .12, .11),
            new("SA", "Saudi Arabia", .08, .07),
            new("QA", "Qatar", .03, .03),
            new("BH", "Bahrain", .02, .02),
            new("OM", "Oman", .02, .01),
            new("GB", "United Kingdom", .03, .015),
            new("OTHER", "Other countries", .02, .005)
        ];

        private static readonly Share[] Devices =
        [
            new("DESKTOP", "Desktop", .54, .58),
            new("MOBILE", "Mobile", .42, .39),
            new("TABLET", "Tablet", .04, .03)
        ];

        private static readonly Share[] Appearances =
        [
            new("NORMAL", "Normal results", .88, .90),
            new("IMAGE", "Image results", .07, .06),
            new("SNIPPET", "Rich snippets", .05, .04)
        ];

        private sealed record SeedKeyword(string Query, string Group, bool Brand, string Page, double Weight, double Ctr, double Position);

        private static readonly SeedKeyword[] Seeds =
        [
            new("kaf properties", "Corporate", true, "/", 1.0, 0.48, 1.1),
            new("kaf properties kuwait", "Corporate", true, "/", 0.82, 0.43, 1.2),
            new("kaf real estate investment", "Corporate", true, "/", 0.65, 0.41, 1.3),
            new("about kaf properties", "Corporate", true, "/about", 0.44, 0.36, 1.4),
            new("real estate development kuwait", "Services", false, "/services", 0.62, 0.09, 3.3),
            new("property management solutions mena", "Services", false, "/services", 0.54, 0.08, 3.8),
            new("luxury residential properties kuwait", "Properties", false, "/properties", 0.58, 0.09, 3.4),
            new("kaf properties portfolio", "Properties", true, "/properties", 0.48, 0.32, 1.5),
            new("kaf properties news updates", "Media", true, "/news", 0.34, 0.27, 1.6),
            new("real estate insights articles", "Media", false, "/insights-articles", 0.39, 0.07, 4.2),
            new("contact kaf properties", "Corporate", true, "/contact", 0.42, 0.31, 1.2)
        ];

        public static SearchConsoleReport Build(string? range, string? country, string? device, DateOnly today)
        {
            var rangeKey = range != null && RangeDays.ContainsKey(range) ? range.ToLowerInvariant() : "28d";
            var days = RangeDays[rangeKey];
            var countryShare = Countries.FirstOrDefault(c => string.Equals(c.Key, country, StringComparison.OrdinalIgnoreCase));
            var deviceShare = Devices.FirstOrDefault(d => string.Equals(d.Key, device, StringComparison.OrdinalIgnoreCase));

            var factorImpressions = (countryShare?.Impressions ?? 1) * (deviceShare?.Impressions ?? 1);
            var factorClicks = (countryShare?.Clicks ?? 1) * (deviceShare?.Clicks ?? 1);

            var to = today.AddDays(-2);
            var from = to.AddDays(1 - days);
            var prevTo = from.AddDays(-1);
            var prevFrom = prevTo.AddDays(1 - days);

            var daily = Series(from, days, factorImpressions, factorClicks);
            var totals = Total(daily);
            var prevDaily = Series(prevFrom, days, factorImpressions, factorClicks);
            var previous = Total(prevDaily);
            var unfiltered = Total(Series(from, days, 1, 1));

            var keywords = BuildKeywords(totals);
            var pages = BuildPages(keywords);

            var countrySlices = Slices(Countries, unfiltered, deviceShare?.Impressions ?? 1, deviceShare?.Clicks ?? 1);
            var deviceSlices = Slices(Devices, unfiltered, countryShare?.Impressions ?? 1, countryShare?.Clicks ?? 1);
            var appearSlices = Slices(Appearances, totals, 1, 1);

            return new SearchConsoleReport(
                IsDemo: true, Site, rangeKey, days, from.ToString("yyyy-MM-dd"), to.ToString("yyyy-MM-dd"),
                prevFrom.ToString("yyyy-MM-dd"), prevTo.ToString("yyyy-MM-dd"),
                countryShare?.Key ?? "ALL", deviceShare?.Key ?? "ALL",
                totals, previous, daily, keywords,
                HiddenClicks: Math.Max(0, totals.Clicks - keywords.Sum(k => k.Clicks)),
                HiddenImpressions: Math.Max(0, totals.Impressions - keywords.Sum(k => k.Impressions)),
                pages, countrySlices, deviceSlices, appearSlices, BuildIndexing(today));
        }

        private static List<DayPoint> Series(DateOnly from, int days, double factorImpressions, double factorClicks)
        {
            var list = new List<DayPoint>(days);
            for (var i = 0; i < days; i++)
            {
                var date = from.AddDays(i);
                var weekend = date.DayOfWeek == DayOfWeek.Friday || date.DayOfWeek == DayOfWeek.Saturday;
                var baseImpr = weekend ? 95 : 210;
                var baseClicks = weekend ? 9 : 24;
                var seasonal = Math.Sin((date.DayNumber % 40) / 40.0 * Math.PI * 2) * 20;
                var impr = (int)Math.Max(20, Math.Round((baseImpr + seasonal) * factorImpressions));
                var clicks = (int)Math.Max(2, Math.Round((baseClicks + seasonal * 0.12) * factorClicks));
                var ctr = impr > 0 ? (double)clicks / impr : 0.0;
                var pos = 3.4 - Math.Cos((date.DayNumber % 60) / 60.0 * Math.PI * 2) * 0.4;
                list.Add(new DayPoint(date.ToString("yyyy-MM-dd"), clicks, impr, ctr, Math.Round(pos, 1)));
            }
            return list;
        }

        private static Totals Total(List<DayPoint> series)
        {
            var clicks = series.Sum(d => d.Clicks);
            var impr = series.Sum(d => d.Impressions);
            var ctr = impr > 0 ? (double)clicks / impr : 0.0;
            var pos = series.Count > 0 ? series.Average(d => d.Position) : 1.0;
            return new Totals(clicks, impr, ctr, Math.Round(pos, 1));
        }

        private static List<KeywordRow> BuildKeywords(Totals totals)
        {
            var list = new List<KeywordRow>();
            var sumWeight = Seeds.Sum(s => s.Weight);
            foreach (var s in Seeds)
            {
                var impr = (int)Math.Max(15, Math.Round((totals.Impressions * 0.85) * (s.Weight / sumWeight)));
                var clicks = (int)Math.Max(1, Math.Round(impr * s.Ctr));
                var ctr = impr > 0 ? (double)clicks / impr : 0.0;
                var prevImpr = (int)Math.Round(impr * 0.92);
                var prevClicks = (int)Math.Round(clicks * 0.88);
                var prevPos = Math.Round(s.Position + 0.3, 1);
                var trend = Enumerable.Range(0, 12).Select(i => (int)Math.Round(impr / 12.0 * (0.8 + 0.4 * Math.Sin(i)))).ToArray();
                var clickTrend = Enumerable.Range(0, 12).Select(i => (int)Math.Round(clicks / 12.0 * (0.8 + 0.4 * Math.Sin(i)))).ToArray();
                list.Add(new KeywordRow(s.Query, s.Group, "en", s.Brand, s.Page, clicks, impr, ctr, s.Position, prevClicks, prevImpr, prevPos, trend, clickTrend));
            }
            return list.OrderByDescending(k => k.Impressions).ToList();
        }

        private static List<PageRow> BuildPages(List<KeywordRow> keywords) =>
            keywords.GroupBy(k => k.Page)
                .Select(g =>
                {
                    var clicks = g.Sum(k => k.Clicks);
                    var impr = g.Sum(k => k.Impressions);
                    var ctr = impr > 0 ? (double)clicks / impr : 0.0;
                    var pos = g.Average(k => k.Position);
                    var topKw = g.OrderByDescending(k => k.Clicks).FirstOrDefault()?.Query;
                    return new PageRow(g.Key, clicks, impr, ctr, Math.Round(pos, 1), topKw, g.Count());
                })
                .OrderByDescending(p => p.Clicks)
                .ToList();

        private static List<Slice> Slices(Share[] shares, Totals basis, double imprFactor, double clickFactor) =>
            shares.Select(s => new Slice(s.Key, s.Label, (int)Math.Round(basis.Clicks * s.Clicks * clickFactor), (int)Math.Round(basis.Impressions * s.Impressions * imprFactor))).ToList();

        private static IndexingSummary BuildIndexing(DateOnly today) => new(
            Indexed: 18, NotIndexed: 1,
            Reasons: [new("Crawled - currently not indexed", 1)],
            SitemapPath: "/sitemap.xml", SitemapStatus: "Success",
            SitemapSubmitted: today.AddDays(-60).ToString("yyyy-MM-dd"),
            SitemapLastRead: today.AddDays(-1).ToString("yyyy-MM-dd"),
            SitemapUrls: 19, MobileUsable: true, CoreWebVitals: "Good",
            ManualActions: false, SecurityIssues: false, LastCrawled: today.AddDays(-1).ToString("yyyy-MM-dd"));
    }
}
