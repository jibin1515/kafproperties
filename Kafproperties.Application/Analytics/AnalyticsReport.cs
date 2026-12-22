using System.Globalization;

namespace Kafproperties.Application.Analytics
{
    public sealed class AnalyticsDataSet
    {
        public IReadOnlyList<SessionRecord> Sessions { get; init; } = Array.Empty<SessionRecord>();
        public IReadOnlyList<PageViewRecord> PageViews { get; init; } = Array.Empty<PageViewRecord>();
        public IReadOnlyList<EventRecord> Events { get; init; } = Array.Empty<EventRecord>();
        public IReadOnlyList<LeadRecord> Leads { get; init; } = Array.Empty<LeadRecord>();
        public IReadOnlyList<BotHitRecord> BotHits { get; init; } = Array.Empty<BotHitRecord>();
        public bool Truncated { get; init; }
    }

    public sealed class ReportQuery
    {
        public DateTime FromUtc { get; init; }
        public DateTime ToUtc { get; init; }
        public int HourFrom { get; init; }
        public int HourTo { get; init; } = 24;
        public TimeZoneInfo TimeZone { get; init; } = TimeZoneInfo.Utc;
        public DateTime NowUtc { get; init; } = DateTime.UtcNow;
    }

    public sealed record Stat(string Label, int Count, int Percent, string? Code = null);
    public sealed record PageStat(string Path, int Views, int AvgEngagedSec);
    public sealed record DayPoint(string Date, string Label, int Visits);
    public sealed record Summary(
        int TotalVisits, int UniqueVisitors, int NewVisitors, int ReturningVisitors, int ReturningRate,
        int PageViews, int FormSubmissions, int AvgEngagedSec, int BounceRate, int Conversions, int ActiveNow);

    public sealed record VisitPoint(string City, string Country, string CountryCode, double Lat, double Lng, int Count, bool Exact);
    public sealed record LeadPoint(string City, string Country, string CountryCode, double Lat, double Lng, int Count,
        IReadOnlyDictionary<string, int> Types, DateTime Last);

    public sealed record BotName(string Name, string Type, int Count, DateTime LastSeen);
    public sealed record BotSummary(int Total, IReadOnlyList<Stat> ByType, IReadOnlyList<BotName> Names);

    public sealed class AnalyticsReport
    {
        public required Summary Summary { get; init; }
        public required IReadOnlyList<DayPoint> Last14Days { get; init; }
        public required IReadOnlyList<Stat> Sources { get; init; }
        public required IReadOnlyList<Stat> Browsers { get; init; }
        public required IReadOnlyList<Stat> Devices { get; init; }
        public required IReadOnlyList<Stat> OperatingSystems { get; init; }
        public required IReadOnlyList<Stat> Countries { get; init; }
        public required IReadOnlyList<Stat> Languages { get; init; }
        public required IReadOnlyList<PageStat> TopPages { get; init; }
        public required IReadOnlyList<Stat> Events { get; init; }
        public required IReadOnlyList<Stat> LeadTypes { get; init; }
        public required BotSummary Bots { get; init; }
        public required IReadOnlyList<VisitPoint> VisitPoints { get; init; }
        public required IReadOnlyList<LeadPoint> LeadPoints { get; init; }
        public bool Truncated { get; init; }
    }

    public sealed record VisitPageRef(string Path, DateTime At, int EngagedSec);

    public sealed record VisitRow(
        string Id, DateTime At, string City, string Country, string CountryCode, bool Exact,
        string Device, string Browser, string Os, string Source, string Page, int Pages, int EngagedSec,
        bool IsNew, bool IsBot, string? BotName, string? BotType, int Leads,
        string Region, string DeviceType, int ScreenWidth, string Language, string SiteLanguage,
        string? Medium, string? Campaign, string ReferrerHost, string ExitPage, DateTime LastSeenAt,
        string VisitorCode, int VisitorVisits, IReadOnlyList<VisitPageRef> PageList);

    public sealed record VisitPage(int Total, int Located, IReadOnlyList<VisitRow> Rows);

    public static class AnalyticsReportBuilder
    {
        private const int TopN = 8;

        public static AnalyticsReport Build(AnalyticsDataSet data, ReportQuery q)
        {
            var inRange = data.Sessions.Where(s => InRange(s.StartedAt, q)).ToList();
            var humans = inRange.Where(s => !s.IsBot).ToList();
            var humanIds = humans.Select(s => s.Id).ToHashSet();

            var unique = humans.Select(s => s.VisitorId).Distinct().ToList();
            var returning = humans.GroupBy(s => s.VisitorId).Count(g => g.Count() > 1 || g.Any(s => !s.IsNew));
            var newVisitors = Math.Max(0, unique.Count - returning);

            var measured = humans.Where(s => !s.Legacy).ToList();
            var bounced = measured.Count(s => s.PageCount <= 1 && s.EngagedSec < 10 && s.EventCount == 0 && s.LeadCount == 0);

            var leads = data.Leads.Where(l => InRange(l.At, q)).ToList();
            var events = data.Events.Where(e => humanIds.Contains(e.SessionId)).ToList();
            var pageViews = data.PageViews.Where(p => humanIds.Contains(p.SessionId)).ToList();

            var activeNowCutoff = q.NowUtc.AddMinutes(-5);
            var activeNow = data.Sessions.Count(s => !s.IsBot && s.LastSeenAt >= activeNowCutoff);

            var summary = new Summary(
                TotalVisits: humans.Count,
                UniqueVisitors: unique.Count,
                NewVisitors: newVisitors,
                ReturningVisitors: returning,
                ReturningRate: Pct(returning, unique.Count),
                PageViews: humans.Sum(s => Math.Max(1, s.PageCount)),
                FormSubmissions: leads.Count,
                AvgEngagedSec: measured.Count == 0 ? 0 : (int)Math.Round(measured.Average(s => (double)s.EngagedSec)),
                BounceRate: Pct(bounced, measured.Count),
                Conversions: events.Count,
                ActiveNow: activeNow);

            return new AnalyticsReport
            {
                Summary = summary,
                Last14Days = DailySeries(data.Sessions, q),
                Sources = Tally(humans, s => s.Source),
                Browsers = Tally(humans, s => s.Browser),
                Devices = Tally(humans, s => s.Device),
                OperatingSystems = Tally(humans, s => s.Os),
                Countries = Tally(humans, s => s.Country, s => s.CountryCode),
                Languages = Tally(humans, s => LanguageLabel(s.SiteLanguage)),
                TopPages = TopPages(pageViews, humans),
                Events = TallyKeys(events.Select(e => e.Type)),
                LeadTypes = TallyKeys(leads.Select(l => l.Type)),
                Bots = BotSummaryOf(inRange, data.BotHits, q),
                VisitPoints = VisitPoints(humans),
                LeadPoints = LeadPoints(leads),
                Truncated = data.Truncated
            };
        }

        public static VisitPage Rows(AnalyticsDataSet data, ReportQuery q, bool includeBots, int skip, int take)
        {
            var list = data.Sessions
                .Where(s => InRange(s.StartedAt, q) && (includeBots || !s.IsBot))
                .OrderByDescending(s => s.StartedAt)
                .ToList();

            var pagesBySession = data.PageViews.ToLookup(p => p.SessionId);
            var visitsByVisitor = data.Sessions.Where(s => !s.IsBot).GroupBy(s => s.VisitorId).ToDictionary(g => g.Key, g => g.Count());

            var rows = list.Skip(skip).Take(take).Select(s =>
            {
                var pages = pagesBySession[s.Id].OrderBy(p => p.At).Take(30).Select(p => new VisitPageRef(p.Path, p.At, p.EngagedSec)).ToList();
                if (pages.Count == 0) pages.Add(new VisitPageRef(s.LandingPage, s.StartedAt, 0));
                return new VisitRow(
                    s.Id, s.StartedAt, s.City, s.Country, s.CountryCode, s.ExactLocation,
                    s.Device, s.Browser, s.Os, s.Source, s.LandingPage, Math.Max(1, s.PageCount), s.EngagedSec,
                    s.IsNew, s.IsBot, s.BotName, s.BotType, s.LeadCount,
                    s.Region, s.DeviceType, s.ScreenWidth, s.Language, s.SiteLanguage,
                    s.Medium, s.Campaign, s.ReferrerHost, s.ExitPage, s.LastSeenAt,
                    s.VisitorId.Length >= 8 ? s.VisitorId[..8] : s.VisitorId,
                    visitsByVisitor.GetValueOrDefault(s.VisitorId, 1), pages);
            }).ToList();

            return new VisitPage(list.Count, list.Count(s => s.Lat != null && s.Lng != null), rows);
        }

        private static bool InRange(DateTime utc, ReportQuery q) => utc >= q.FromUtc && utc < q.ToUtc && InHours(utc, q);

        private static bool InHours(DateTime utc, ReportQuery q)
        {
            var from = q.HourFrom;
            var to = q.HourTo;
            if (from == to || (from <= 0 && to >= 24)) return true;
            var h = TimeZoneInfo.ConvertTimeFromUtc(DateTime.SpecifyKind(utc, DateTimeKind.Utc), q.TimeZone).Hour;
            return from < to ? h >= from && h < to : h >= from || h < to;
        }

        private static int Pct(int part, int whole) => whole == 0 ? 0 : (int)Math.Round(part * 100.0 / whole);

        private static IReadOnlyList<Stat> Tally(IReadOnlyCollection<SessionRecord> list, Func<SessionRecord, string?> key, Func<SessionRecord, string?>? code = null)
        {
            var total = list.Count;
            return list
                .GroupBy(s => string.IsNullOrWhiteSpace(key(s)) ? "Unknown" : key(s)!)
                .Select(g => new Stat(g.Key, g.Count(), Pct(g.Count(), total), code == null ? null : g.Select(code).FirstOrDefault(c => !string.IsNullOrEmpty(c))))
                .OrderByDescending(s => s.Count).ThenBy(s => s.Label, StringComparer.Ordinal)
                .Take(TopN)
                .ToList();
        }

        private static IReadOnlyList<Stat> TallyKeys(IEnumerable<string> keys)
        {
            var list = keys.ToList();
            return list.GroupBy(k => k)
                .Select(g => new Stat(g.Key, g.Count(), Pct(g.Count(), list.Count)))
                .OrderByDescending(s => s.Count).ThenBy(s => s.Label, StringComparer.Ordinal)
                .ToList();
        }

        private static string LanguageLabel(string code) => code switch
        {
            "ar" => "Arabic",
            "en" => "English",
            "" => "Unknown",
            _ => code
        };

        private static IReadOnlyList<PageStat> TopPages(IReadOnlyList<PageViewRecord> views, IReadOnlyList<SessionRecord> humans)
        {
            var pages = views.Count > 0
                ? views.GroupBy(v => v.Path).Select(g => new PageStat(g.Key, g.Count(), (int)Math.Round(g.Average(v => (double)v.EngagedSec))))
                : humans.GroupBy(s => s.LandingPage).Select(g => new PageStat(g.Key, g.Count(), 0));

            return pages.OrderByDescending(p => p.Views).ThenBy(p => p.Path, StringComparer.Ordinal).Take(10).ToList();
        }

        private static IReadOnlyList<DayPoint> DailySeries(IReadOnlyList<SessionRecord> sessions, ReportQuery q)
        {
            var today = TimeZoneInfo.ConvertTimeFromUtc(q.NowUtc, q.TimeZone).Date;
            var counts = sessions
                .Where(s => !s.IsBot)
                .GroupBy(s => TimeZoneInfo.ConvertTimeFromUtc(DateTime.SpecifyKind(s.StartedAt, DateTimeKind.Utc), q.TimeZone).Date)
                .ToDictionary(g => g.Key, g => g.Count());

            return Enumerable.Range(0, 14).Select(i =>
            {
                var d = today.AddDays(i - 13);
                return new DayPoint(d.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture), d.ToString("MMM d", CultureInfo.InvariantCulture),
                    counts.GetValueOrDefault(d));
            }).ToList();
        }

        private static BotSummary BotSummaryOf(IReadOnlyList<SessionRecord> inRange, IReadOnlyList<BotHitRecord> hits, ReportQuery q)
        {
            var rows = new List<(string Name, string Type, int Count, DateTime Last)>();
            rows.AddRange(inRange.Where(s => s.IsBot)
                .Select(s => (s.BotName ?? "Unidentified bot", s.BotType ?? BotTypes.Unknown, 1, s.StartedAt)));
            rows.AddRange(hits.Where(h => h.LastSeen >= q.FromUtc && h.LastSeen < q.ToUtc)
                .Select(h => (h.Name, h.Type, h.Hits, h.LastSeen)));

            var total = rows.Sum(r => r.Count);
            var byType = rows.GroupBy(r => r.Type)
                .Select(g => new Stat(g.Key, g.Sum(r => r.Count), Pct(g.Sum(r => r.Count), total)))
                .OrderByDescending(s => s.Count).ToList();
            var names = rows.GroupBy(r => (r.Name, r.Type))
                .Select(g => new BotName(g.Key.Name, g.Key.Type, g.Sum(r => r.Count), g.Max(r => r.Last)))
                .OrderByDescending(n => n.Count).Take(10).ToList();

            return new BotSummary(total, byType, names);
        }

        private static IReadOnlyList<VisitPoint> VisitPoints(IReadOnlyList<SessionRecord> humans) =>
            humans.Where(s => s.Lat != null && s.Lng != null)
                .GroupBy(s => (s.City, s.Country, Lat: Math.Round(s.Lat!.Value, 2), Lng: Math.Round(s.Lng!.Value, 2)))
                .Select(g => new VisitPoint(g.Key.City, g.Key.Country, g.First().CountryCode, g.Key.Lat, g.Key.Lng,
                    g.Count(), g.All(s => s.ExactLocation)))
                .ToList();

        private static IReadOnlyList<LeadPoint> LeadPoints(IReadOnlyList<LeadRecord> leads) =>
            leads.Where(l => l.Lat != null && l.Lng != null)
                .GroupBy(l => (l.City, l.Country, Lat: Math.Round(l.Lat!.Value, 2), Lng: Math.Round(l.Lng!.Value, 2)))
                .Select(g => new LeadPoint(g.Key.City, g.Key.Country, g.First().CountryCode, g.Key.Lat, g.Key.Lng, g.Count(),
                    g.GroupBy(l => l.Type).ToDictionary(t => t.Key, t => t.Count()), g.Max(l => l.At)))
                .ToList();
    }

    public static class DateRanges
    {
        public static readonly IReadOnlyList<string> Keys =
            new[] { "today", "yesterday", "week", "last7", "last30", "month", "lastmonth", "3months", "year", "all" };

        public static (DateTime FromUtc, DateTime ToUtc) Resolve(string? key, TimeZoneInfo tz, DateTime nowUtc)
        {
            var today = TimeZoneInfo.ConvertTimeFromUtc(nowUtc, tz).Date;
            var tomorrow = today.AddDays(1);
            var (from, to) = key switch
            {
                "today" => (today, tomorrow),
                "yesterday" => (today.AddDays(-1), today),
                "week" => (today.AddDays(-(((int)today.DayOfWeek + 6) % 7)), tomorrow),
                "last7" => (today.AddDays(-6), tomorrow),
                "last30" => (today.AddDays(-29), tomorrow),
                "lastmonth" => (new DateTime(today.Year, today.Month, 1).AddMonths(-1), new DateTime(today.Year, today.Month, 1)),
                "3months" => (today.AddMonths(-3), tomorrow),
                "year" => (new DateTime(today.Year, 1, 1), tomorrow),
                "all" => (new DateTime(2000, 1, 1), tomorrow),
                _ => (new DateTime(today.Year, today.Month, 1), tomorrow)
            };
            return (LocalToUtc(from, tz), LocalToUtc(to, tz));
        }

        public static DateTime ChartStartUtc(TimeZoneInfo tz, DateTime nowUtc) =>
            LocalToUtc(TimeZoneInfo.ConvertTimeFromUtc(nowUtc, tz).Date.AddDays(-13), tz);

        public static DateTime LocalToUtc(DateTime local, TimeZoneInfo tz)
        {
            var unspecified = DateTime.SpecifyKind(local, DateTimeKind.Unspecified);
            try { return TimeZoneInfo.ConvertTimeToUtc(unspecified, tz); }
            catch (ArgumentException) { return TimeZoneInfo.ConvertTimeToUtc(unspecified.AddHours(1), tz); }
        }

        public static TimeZoneInfo ResolveTimeZone(string? id)
        {
            foreach (var candidate in new[] { id, "Asia/Kuwait", "Arab Standard Time" })
            {
                if (string.IsNullOrWhiteSpace(candidate)) continue;
                try { return TimeZoneInfo.FindSystemTimeZoneById(candidate); }
                catch (TimeZoneNotFoundException) { }
                catch (InvalidTimeZoneException) { }
            }
            return TimeZoneInfo.Utc;
        }
    }
}
