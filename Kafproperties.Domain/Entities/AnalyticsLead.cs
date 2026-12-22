namespace Kafproperties.Domain.Entities
{
    public class AnalyticsLead
    {
        public string Id { get; set; } = string.Empty;
        public string? SessionId { get; set; }
        public string VisitorId { get; set; } = string.Empty;
        public DateTime At { get; set; }
        public string Type { get; set; } = string.Empty;
        public long EnquiryId { get; set; }
        public string Page { get; set; } = "/";
        public string Country { get; set; } = "Unknown";
        public string CountryCode { get; set; } = string.Empty;
        public string City { get; set; } = "Unknown";
        public double? Lat { get; set; }
        public double? Lng { get; set; }
    }
}
