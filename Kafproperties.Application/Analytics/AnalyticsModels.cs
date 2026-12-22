namespace Kafproperties.Application.Analytics
{
    public sealed record GeoInfo(string Country, string CountryCode, string City, string Region, double? Lat, double? Lng)
    {
        public static readonly GeoInfo Unknown = new("Unknown", string.Empty, "Unknown", string.Empty, null, null);
    }

    public sealed class SessionRecord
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

    public sealed class PageViewRecord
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

    public sealed class EventRecord
    {
        public string Id { get; set; } = string.Empty;
        public string SessionId { get; set; } = string.Empty;
        public string VisitorId { get; set; } = string.Empty;
        public DateTime At { get; set; }
        public string Type { get; set; } = string.Empty;
        public string Label { get; set; } = string.Empty;
        public string Page { get; set; } = "/";
    }

    public sealed class LeadRecord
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

    public sealed class BotHitRecord
    {
        public DateTime Day { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty;
        public int Hits { get; set; }
        public string LastPath { get; set; } = "/";
        public DateTime LastSeen { get; set; }
    }

    public static class EventTypes
    {
        public const string Phone = "phone_click";
        public const string WhatsApp = "whatsapp_click";
        public const string Email = "email_click";
        public const string Map = "map_click";
        public const string Appointment = "appointment_click";
        public const string Social = "social_click";
        public const string Download = "download_click";

        public static readonly IReadOnlySet<string> All = new HashSet<string>
            { Phone, WhatsApp, Email, Map, Appointment, Social, Download };
    }

    public static class BotTypes
    {
        public const string SearchEngine = "search_engine";
        public const string SeoTool = "seo_tool";
        public const string SocialPreview = "social_preview";
        public const string AiCrawler = "ai_crawler";
        public const string Monitoring = "monitoring";
        public const string Scraper = "scraper";
        public const string Headless = "headless";
        public const string Suspected = "suspected_bot";
        public const string Unknown = "unknown_bot";
    }
}
