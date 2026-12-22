namespace Kafproperties.Application.Analytics
{
    public sealed class AnalyticsOptions
    {
        public const string Section = "Analytics";

        public bool Enabled { get; set; } = true;
        public string TimeZone { get; set; } = "Asia/Kuwait";
        public bool TrustProxyHeaders { get; set; }
        public string IpHashSalt { get; set; } = string.Empty;
        public string HistoryStart { get; set; } = "2026-01-01";
        public string GeoDatabasePath { get; set; } = "App_Data/GeoLite2-City.mmdb";
    }
}
