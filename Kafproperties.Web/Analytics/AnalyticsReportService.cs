using System.Collections.Concurrent;
using System.Globalization;
using Kafproperties.Application.Analytics;
using Microsoft.Extensions.Options;

namespace Kafproperties.Web.Analytics
{
    public sealed record LoadedReport(AnalyticsDataSet Data, ReportQuery Query, bool Stale, DateTime GeneratedAt);

    public sealed class AnalyticsReportService
    {
        private const int SessionLimit = 20000;
        private const int PageViewLimit = 20000;
        private const int EventLimit = 10000;
        private const int LeadLimit = 5000;
        private const int BotHitLimit = 3000;
        private const int ChangeLimit = 5000;

        private static readonly TimeSpan SyncDebounce = TimeSpan.FromSeconds(1.5);
        private static readonly TimeSpan SyncOverlap = TimeSpan.FromMinutes(3);
        private static readonly TimeSpan ActiveFullReload = TimeSpan.FromMinutes(30);
        private static readonly TimeSpan ClosedFullReload = TimeSpan.FromHours(12);

        private readonly IAnalyticsStore _store;
        private readonly AnalyticsOptions _options;
        private readonly ILogger<AnalyticsReportService> _log;
        private readonly ConcurrentDictionary<DateTime, Chunk> _chunks = new();
        private readonly SemaphoreSlim _gate = new(6);
        private readonly DateTime _historyStartUtc;

        public AnalyticsReportService(IAnalyticsStore store, IOptions<AnalyticsOptions> options, ILogger<AnalyticsReportService> log)
        {
            _store = store;
            _options = options.Value;
            _log = log;
            TimeZone = DateRanges.ResolveTimeZone(_options.TimeZone);

            var start = DateTime.TryParseExact(_options.HistoryStart, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var d)
                ? d : new DateTime(2026, 1, 1);
            _historyStartUtc = DateRanges.LocalToUtc(new DateTime(start.Year, start.Month, 1), TimeZone);
        }

        public bool IsConfigured => _store.IsConfigured;
        public string TimeZoneId => _options.TimeZone;
        public TimeZoneInfo TimeZone { get; }

        private sealed class Chunk
        {
            public DateTime From { get; }
            public DateTime To { get; }
            public object Gate { get; } = new();
            public Dictionary<string, SessionRecord> Sessions { get; } = new();
            public Dictionary<string, PageViewRecord> PageViews { get; } = new();
            public Dictionary<string, EventRecord> Events { get; } = new();
            public Dictionary<string, LeadRecord> Leads { get; } = new();
            public Dictionary<string, BotHitRecord> BotHits { get; } = new();
            public AnalyticsDataSet? Data { get; set; }
            public DateTime FullLoadedAt { get; set; }
            public DateTime SyncedAt { get; set; }
            public DateTime NextSince { get; set; }
            public Task? Loading { get; set; }
            public Chunk(DateTime from, DateTime to) { From = from; To = to; }
        }

        public async Task<LoadedReport> LoadAsync(string? range, int hourFrom, int hourTo, bool force, CancellationToken ct)
        {
            var now = DateTime.UtcNow;
            var (from, to) = DateRanges.Resolve(range, TimeZone, now);
            var query = new ReportQuery
            {
                FromUtc = from < _historyStartUtc ? _historyStartUtc : from,
                ToUtc = to,
                HourFrom = Math.Clamp(hourFrom, 0, 23),
                HourTo = Math.Clamp(hourTo, 1, 24),
                TimeZone = TimeZone,
                NowUtc = now
            };

            var chartStart = DateRanges.ChartStartUtc(TimeZone, now);
            var fetchFrom = query.FromUtc < chartStart ? query.FromUtc : chartStart;
            if (fetchFrom < _historyStartUtc) fetchFrom = _historyStartUtc;

            var endOfToday = DateRanges.Resolve("today", TimeZone, now).ToUtc;
            var months = MonthsBetween(fetchFrom, to > endOfToday ? to : endOfToday);
            var results = await Task.WhenAll(months.Select(m => GetChunkAsync(m, now, force, ct)));

            var data = new AnalyticsDataSet
            {
                Sessions = results.SelectMany(r => r.Data.Sessions).ToList(),
                PageViews = results.SelectMany(r => r.Data.PageViews).ToList(),
                Events = results.SelectMany(r => r.Data.Events).ToList(),
                Leads = results.SelectMany(r => r.Data.Leads).ToList(),
                BotHits = results.SelectMany(r => r.Data.BotHits).ToList(),
                Truncated = results.Any(r => r.Data.Truncated)
            };
            return new LoadedReport(data, query, results.Any(r => r.Stale), results.Min(r => r.SyncedAt));
        }

        public async Task WarmUpAsync(CancellationToken ct)
        {
            if (!_store.IsConfigured) return;
            try
            {
                await _store.WarmUpAsync(ct);
                var now = DateTime.UtcNow;
                var currentMonth = MonthsBetween(DateRanges.Resolve("month", TimeZone, now).FromUtc, now.AddDays(1))[0];
                await GetChunkAsync(currentMonth, now, force: false, ct);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                _log.LogInformation(ex, "Analytics warm-up failed; first admin visit will load data.");
            }
        }

        private readonly record struct ChunkResult(AnalyticsDataSet Data, bool Stale, DateTime SyncedAt);

        private async Task<ChunkResult> GetChunkAsync(DateTime monthStartUtc, DateTime now, bool force, CancellationToken ct)
        {
            var chunk = _chunks.GetOrAdd(monthStartUtc, key => new Chunk(key, NextMonthStart(key)));
            var active = chunk.To > now.AddDays(-2);

            AnalyticsDataSet? data;
            DateTime fullAt, syncedAt;
            lock (chunk.Gate) { data = chunk.Data; fullAt = chunk.FullLoadedAt; syncedAt = chunk.SyncedAt; }

            var fullDue = data == null || now - fullAt > (active ? ActiveFullReload : ClosedFullReload);
            var liveDue = active && (force || now - syncedAt > SyncDebounce);
            if (!fullDue && !liveDue) return new ChunkResult(data!, false, syncedAt);

            try
            {
                await Refresh(chunk, full: fullDue).WaitAsync(ct);
            }
            catch (Exception ex) when (ex is not OperationCanceledException && data != null)
            {
                _log.LogWarning(ex, "Live analytics update failed; showing cached data.");
                return new ChunkResult(data, true, syncedAt);
            }

            lock (chunk.Gate) return new ChunkResult(chunk.Data!, false, chunk.SyncedAt);
        }

        private Task Refresh(Chunk chunk, bool full)
        {
            TaskCompletionSource done;
            bool fullRead;
            lock (chunk.Gate)
            {
                if (chunk.Loading != null) return chunk.Loading;
                done = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
                chunk.Loading = done.Task;
                fullRead = full || chunk.Data == null;
            }
            _ = RunAsync(chunk, fullRead, done);
            return done.Task;
        }

        private async Task RunAsync(Chunk chunk, bool full, TaskCompletionSource done)
        {
            try
            {
                await _gate.WaitAsync();
                try
                {
                    var startedAt = DateTime.UtcNow;
                    if (full) await LoadFullAsync(chunk, startedAt);
                    else await LoadChangesAsync(chunk, startedAt);
                }
                finally { _gate.Release(); }
                lock (chunk.Gate) chunk.Loading = null;
                done.SetResult();
            }
            catch (Exception ex)
            {
                _log.LogWarning(ex, "Could not read analytics for {From:yyyy-MM}.", chunk.From);
                lock (chunk.Gate) chunk.Loading = null;
                done.SetException(ex);
            }
        }

        private async Task LoadFullAsync(Chunk chunk, DateTime startedAt)
        {
            var ct = CancellationToken.None;
            var sessions = _store.GetSessionsAsync(chunk.From, chunk.To, SessionLimit, ct);
            var pageViews = _store.GetPageViewsAsync(chunk.From, chunk.To, PageViewLimit, ct);
            var events = _store.GetEventsAsync(chunk.From, chunk.To, EventLimit, ct);
            var leads = _store.GetLeadsAsync(chunk.From, chunk.To, LeadLimit, ct);
            var botHits = _store.GetBotHitsAsync(chunk.From, chunk.To, BotHitLimit, ct);
            await Task.WhenAll(sessions, pageViews, events, leads, botHits);

            lock (chunk.Gate)
            {
                chunk.Sessions.Clear(); chunk.PageViews.Clear(); chunk.Events.Clear(); chunk.Leads.Clear(); chunk.BotHits.Clear();
                foreach (var s in sessions.Result) chunk.Sessions[s.Id] = s;
                foreach (var p in pageViews.Result) chunk.PageViews[p.Id] = p;
                foreach (var e in events.Result) chunk.Events[e.Id] = e;
                foreach (var l in leads.Result) chunk.Leads[l.Id] = l;
                foreach (var b in botHits.Result) chunk.BotHits[BotKey(b)] = b;

                chunk.FullLoadedAt = startedAt;
                Publish(chunk, startedAt,
                    truncated: sessions.Result.Count >= SessionLimit || pageViews.Result.Count >= PageViewLimit || leads.Result.Count >= LeadLimit);
            }
        }

        private async Task LoadChangesAsync(Chunk chunk, DateTime startedAt)
        {
            DateTime since;
            lock (chunk.Gate) since = chunk.NextSince;
            var changes = await _store.GetChangesSinceAsync(since, ChangeLimit, CancellationToken.None);

            lock (chunk.Gate)
            {
                foreach (var s in changes.Sessions) if (s.StartedAt >= chunk.From && s.StartedAt < chunk.To) chunk.Sessions[s.Id] = s;
                foreach (var p in changes.PageViews) if (p.At >= chunk.From && p.At < chunk.To) chunk.PageViews[p.Id] = p;
                foreach (var e in changes.Events) if (e.At >= chunk.From && e.At < chunk.To) chunk.Events[e.Id] = e;
                foreach (var l in changes.Leads) if (l.At >= chunk.From && l.At < chunk.To) chunk.Leads[l.Id] = l;
                foreach (var b in changes.BotHits) if (b.LastSeen >= chunk.From && b.LastSeen < chunk.To) chunk.BotHits[BotKey(b)] = b;
                Publish(chunk, startedAt, chunk.Data?.Truncated ?? false);
            }
        }

        private static void Publish(Chunk chunk, DateTime startedAt, bool truncated)
        {
            chunk.Data = new AnalyticsDataSet
            {
                Sessions = chunk.Sessions.Values.ToList(),
                PageViews = chunk.PageViews.Values.ToList(),
                Events = chunk.Events.Values.ToList(),
                Leads = chunk.Leads.Values.ToList(),
                BotHits = chunk.BotHits.Values.ToList(),
                Truncated = truncated
            };
            chunk.SyncedAt = DateTime.UtcNow;
            chunk.NextSince = startedAt - SyncOverlap;
        }

        private static string BotKey(BotHitRecord b) => b.Day.ToString("yyyyMMdd", CultureInfo.InvariantCulture) + "|" + b.Name;

        private List<DateTime> MonthsBetween(DateTime fromUtc, DateTime toUtc)
        {
            var local = TimeZoneInfo.ConvertTimeFromUtc(fromUtc, TimeZone);
            var cursor = new DateTime(local.Year, local.Month, 1);
            var months = new List<DateTime>();
            while (true)
            {
                var startUtc = DateRanges.LocalToUtc(cursor, TimeZone);
                if (startUtc >= toUtc && months.Count > 0) break;
                months.Add(startUtc < _historyStartUtc ? _historyStartUtc : startUtc);
                cursor = cursor.AddMonths(1);
                if (months.Count > 60) break;
            }
            return months.Distinct().ToList();
        }

        private DateTime NextMonthStart(DateTime monthStartUtc)
        {
            var local = TimeZoneInfo.ConvertTimeFromUtc(monthStartUtc, TimeZone);
            return DateRanges.LocalToUtc(new DateTime(local.Year, local.Month, 1).AddMonths(1), TimeZone);
        }
    }
}
