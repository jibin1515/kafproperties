namespace Kafproperties.Web.SearchConsole
{
    public sealed record DayPoint(string Date, int Clicks, int Impressions, double Ctr, double Position);
    public sealed record Totals(int Clicks, int Impressions, double Ctr, double Position);

    public sealed record KeywordRow(
        string Query, string Group, string Language, bool Brand, string Page,
        int Clicks, int Impressions, double Ctr, double Position,
        int PrevClicks, int PrevImpressions, double PrevPosition,
        int[] Trend, int[] ClickTrend);

    public sealed record PageRow(string Page, int Clicks, int Impressions, double Ctr, double Position, string? TopKeyword, int Keywords);
    public sealed record Slice(string Key, string Label, int Clicks, int Impressions);
    public sealed record IndexingReason(string Label, int Count);

    public sealed record IndexingSummary(
        int Indexed, int NotIndexed, IReadOnlyList<IndexingReason> Reasons,
        string SitemapPath, string SitemapStatus, string SitemapSubmitted, string SitemapLastRead, int SitemapUrls,
        bool MobileUsable, string CoreWebVitals, bool ManualActions, bool SecurityIssues, string LastCrawled);

    public sealed record SearchConsoleReport(
        bool IsDemo, string Site, string Range, int Days, string From, string To, string PrevFrom, string PrevTo,
        string Country, string Device,
        Totals Totals, Totals Previous, IReadOnlyList<DayPoint> Daily,
        IReadOnlyList<KeywordRow> Keywords, int HiddenClicks, int HiddenImpressions,
        IReadOnlyList<PageRow> Pages,
        IReadOnlyList<Slice> Countries, IReadOnlyList<Slice> Devices, IReadOnlyList<Slice> Appearance,
        IndexingSummary Indexing);
}
