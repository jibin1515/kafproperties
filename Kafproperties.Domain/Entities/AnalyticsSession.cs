namespace Kafproperties.Domain.Entities
{
    public class AnalyticsSession
    {
        public string Id { get; set; } = string.Empty;
        public string VisitorId { get; set; } = string.Empty;
        public bool IsNew { get; set; }
        public DateTime StartedAt { get; set; }
        public DateTime LastSeenAt { get; set; }
        public int PageCount { get; set; } = 1;
        public int EngagedSec { get; set; }
        public int EventCount { get; set; }
        public int LeadCount { get; set; }

        public string LandingPage { get; set; } = "/";
        public string ExitPage { get; set; } = "/";

        public string Source { get; set; } = "Direct";
        public string? Medium { get; set; }
        public string? Campaign { get; set; }
        public string ReferrerHost { get; set; } = string.Empty;
        public string Referrer { get; set; } = string.Empty;

        public string Device { get; set; } = "Other";
        public string DeviceType { get; set; } = "desktop";
        public string Os { get; set; } = "Other";
        public string Browser { get; set; } = "Other";
        public string Language { get; set; } = string.Empty;
        public string SiteLanguage { get; set; } = string.Empty;
        public int ScreenWidth { get; set; }

        public string Country { get; set; } = "Unknown";
        public string CountryCode { get; set; } = string.Empty;
        public string City { get; set; } = "Unknown";
        public string Region { get; set; } = string.Empty;
        public double? Lat { get; set; }
        public double? Lng { get; set; }
        public bool ExactLocation { get; set; }

        public string IpHash { get; set; } = string.Empty;

        public bool IsBot { get; set; }
        public string? BotType { get; set; }
        public string? BotName { get; set; }
        public int BotScore { get; set; }

        public bool Legacy { get; set; }
    }
}
