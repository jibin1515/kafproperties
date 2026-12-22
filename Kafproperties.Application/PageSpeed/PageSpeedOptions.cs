namespace Kafproperties.Application.PageSpeed
{
    public sealed class PageSpeedOptions
    {
        public const string Section = "PageSpeed";

        public string ApiKey { get; set; } = string.Empty;
        public string SiteUrl { get; set; } = "https://kafproperties.com";
        public int CacheMinutes { get; set; } = 30;
        public int TimeoutSeconds { get; set; } = 100;
    }
}
