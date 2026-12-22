namespace Kafproperties.Domain.Entities
{
    public class AnalyticsEvent
    {
        public string Id { get; set; } = string.Empty;
        public string SessionId { get; set; } = string.Empty;
        public string VisitorId { get; set; } = string.Empty;
        public DateTime At { get; set; }
        public string Type { get; set; } = string.Empty;
        public string Label { get; set; } = string.Empty;
        public string Page { get; set; } = "/";
    }
}
