namespace Kafproperties.Application.Analytics
{
    public interface IAnalyticsStore
    {
        bool IsConfigured { get; }

        Task WarmUpAsync(CancellationToken ct = default);

        Task CreateSessionAsync(SessionRecord session, PageViewRecord firstPage, CancellationToken ct = default);
        Task AppendPageViewAsync(string sessionId, PageViewRecord page, CancellationToken ct = default);
        Task AddEngagementAsync(string sessionId, string pageViewId, int deltaSec, int scrollPct, DateTime at, CancellationToken ct = default);
        Task AddEventAsync(EventRecord ev, CancellationToken ct = default);
        Task AddLeadAsync(LeadRecord lead, CancellationToken ct = default);
        Task AddBotHitsAsync(IReadOnlyCollection<BotHitRecord> hits, CancellationToken ct = default);

        Task<IReadOnlyList<SessionRecord>> GetSessionsAsync(DateTime fromUtc, DateTime toUtc, int limit, CancellationToken ct = default);
        Task<IReadOnlyList<PageViewRecord>> GetPageViewsAsync(DateTime fromUtc, DateTime toUtc, int limit, CancellationToken ct = default);
        Task<IReadOnlyList<EventRecord>> GetEventsAsync(DateTime fromUtc, DateTime toUtc, int limit, CancellationToken ct = default);
        Task<IReadOnlyList<LeadRecord>> GetLeadsAsync(DateTime fromUtc, DateTime toUtc, int limit, CancellationToken ct = default);
        Task<IReadOnlyList<BotHitRecord>> GetBotHitsAsync(DateTime fromUtc, DateTime toUtc, int limit, CancellationToken ct = default);

        Task<AnalyticsChanges> GetChangesSinceAsync(DateTime sinceUtc, int limit, CancellationToken ct = default);
    }

    public sealed record AnalyticsChanges(
        IReadOnlyList<SessionRecord> Sessions,
        IReadOnlyList<PageViewRecord> PageViews,
        IReadOnlyList<EventRecord> Events,
        IReadOnlyList<LeadRecord> Leads,
        IReadOnlyList<BotHitRecord> BotHits)
    {
        public static readonly AnalyticsChanges Empty = new(
            Array.Empty<SessionRecord>(),
            Array.Empty<PageViewRecord>(),
            Array.Empty<EventRecord>(),
            Array.Empty<LeadRecord>(),
            Array.Empty<BotHitRecord>());
    }

    public interface IGeoLocator
    {
        GeoInfo Lookup(string? ip);
    }
}
