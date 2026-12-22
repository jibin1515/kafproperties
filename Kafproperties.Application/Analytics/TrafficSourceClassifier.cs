using System.Text.RegularExpressions;

namespace Kafproperties.Application.Analytics
{
    public sealed record UtmInfo(string? Source, string? Medium, string? Campaign, bool HasGclid, bool HasFbclid)
    {
        public bool Any => !string.IsNullOrEmpty(Source) || !string.IsNullOrEmpty(Medium) || !string.IsNullOrEmpty(Campaign) || HasGclid || HasFbclid;
    }

    public sealed record TrafficSource(string Source, string? Medium, string? Campaign, string ReferrerHost);

    public static class TrafficSourceClassifier
    {
        private const RegexOptions Opts = RegexOptions.IgnoreCase | RegexOptions.Compiled | RegexOptions.CultureInvariant;
        private static readonly TimeSpan Timeout = TimeSpan.FromMilliseconds(50);

        private static readonly Regex Search = new(@"(^|\.)(google|bing|yahoo|duckduckgo|yandex|baidu|ecosia|brave|startpage|qwant|naver|seznam)\.", Opts, Timeout);
        private static readonly Regex Social = new(@"(facebook|instagram|twitter|(^|\.)x\.com|(^|\.)t\.co|linkedin|tiktok|snapchat|youtube|youtu\.be|pinterest|whatsapp|wa\.me|threads\.net|reddit|telegram|t\.me)", Opts, Timeout);
        private static readonly Regex Ai = new(@"(chatgpt\.com|chat\.openai\.com|perplexity\.ai|gemini\.google\.com|copilot\.microsoft\.com|claude\.ai|you\.com|phind\.com)", Opts, Timeout);
        private static readonly Regex PaidMedium = new("^(cpc|ppc|paid|paidsearch|paid_social|paidsocial|display|retargeting)$", Opts, Timeout);

        public static TrafficSource Classify(string? referrer, string siteHost, UtmInfo utm)
        {
            var host = HostOf(referrer);
            var site = Strip(siteHost);

            try
            {
                if (utm.Any)
                {
                    var paid = utm.HasGclid || (utm.Medium != null && PaidMedium.IsMatch(utm.Medium));
                    var medium = utm.Medium ?? (paid ? "paid" : utm.HasFbclid ? "social" : null);
                    return new TrafficSource("Campaign", medium, utm.Campaign ?? utm.Source, host);
                }

                if (host.Length == 0 || host == site) return new TrafficSource("Direct", null, null, host);

                if (Ai.IsMatch(host)) return new TrafficSource("AI Assistant", "ai", null, host);
                if (Search.IsMatch(host)) return new TrafficSource("Organic Search", "organic", null, host);
                if (Social.IsMatch(host)) return new TrafficSource("Social", "social", null, host);
            }
            catch (RegexMatchTimeoutException) { }

            return new TrafficSource("Referral", "referral", null, host);
        }

        private static string HostOf(string? url)
        {
            if (string.IsNullOrWhiteSpace(url)) return string.Empty;
            return Uri.TryCreate(url, UriKind.Absolute, out var u) ? Strip(u.Host) : string.Empty;
        }

        private static string Strip(string host) =>
            host.StartsWith("www.", StringComparison.OrdinalIgnoreCase) ? host[4..].ToLowerInvariant() : host.ToLowerInvariant();
    }
}
