namespace Kafproperties.Domain.Entities
{
    public class AnalyticsPageview
    {
        public string Id { get; set; } = string.Empty;
        public string SessionId { get; set; } = string.Empty;
        public string VisitorId { get; set; } = string.Empty;
        public DateTime At { get; set; }
        public string Path { get; set; } = "/";
        public string Title { get; set; } = string.Empty;
        public int EngagedSec { get; set; }
        public int ScrollPct { get; set; }
    }
}
