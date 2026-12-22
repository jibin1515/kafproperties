using System.Text.RegularExpressions;

namespace Kafproperties.Application.Analytics
{
    public sealed record BotVerdict(bool IsBot, string? Type, string? Name, int Score);
    public sealed record ClientSignals(bool? Webdriver, int? Plugins, int? Languages, int? ScreenWidth, int? ScreenHeight);

    public static class BotDetector
    {
        private const int SuspectedThreshold = 40;

        private sealed record Rule(Regex Pattern, string Name, string Type);

        private static Rule R(string pattern, string name, string type) =>
            new(new Regex(pattern, RegexOptions.IgnoreCase | RegexOptions.Compiled | RegexOptions.CultureInvariant,
                TimeSpan.FromMilliseconds(50)), name, type);

        private static readonly Rule[] KnownBots =
        [
            R("HeadlessChrome|PhantomJS|Puppeteer|Playwright|Selenium|Cypress|WebDriver", "Headless browser", BotTypes.Headless),
            R("Googlebot|Google-InspectionTool|GoogleOther|AdsBot-Google|Mediapartners-Google|APIs-Google|Storebot-Google|Google-Read-Aloud|FeedFetcher-Google", "Googlebot", BotTypes.SearchEngine),
            R("bingbot|BingPreview|msnbot|adidxbot", "Bingbot", BotTypes.SearchEngine),
            R("DuckDuckBot|DuckDuckGo-Favicons-Bot", "DuckDuckBot", BotTypes.SearchEngine),
            R("YandexBot|YandexImages|YandexMobileBot|YandexAccessibilityBot", "YandexBot", BotTypes.SearchEngine),
            R("Baiduspider", "Baiduspider", BotTypes.SearchEngine),
            R("Applebot", "Applebot", BotTypes.SearchEngine),
            R("Slurp", "Yahoo Slurp", BotTypes.SearchEngine),
            R("SeznamBot", "SeznamBot", BotTypes.SearchEngine),
            R("PetalBot", "PetalBot", BotTypes.SearchEngine),
            R("Sogou", "Sogou", BotTypes.SearchEngine),
            R("Qwantify|Qwant", "Qwant", BotTypes.SearchEngine),
            R("Exabot", "Exabot", BotTypes.SearchEngine),
            R("GPTBot|ChatGPT-User|OAI-SearchBot", "OpenAI", BotTypes.AiCrawler),
            R("ClaudeBot|Claude-Web|anthropic-ai|Claude-User|Claude-SearchBot", "Anthropic", BotTypes.AiCrawler),
            R("PerplexityBot|Perplexity-User", "Perplexity", BotTypes.AiCrawler),
            R("Google-Extended", "Google-Extended", BotTypes.AiCrawler),
            R("CCBot", "Common Crawl", BotTypes.AiCrawler),
            R("Bytespider", "Bytespider", BotTypes.AiCrawler),
            R("Amazonbot", "Amazonbot", BotTypes.AiCrawler),
            R("Meta-ExternalAgent|meta-externalfetcher", "Meta AI", BotTypes.AiCrawler),
            R("cohere-ai|Diffbot|ImagesiftBot|YouBot|MistralAI", "AI crawler", BotTypes.AiCrawler),
            R("AhrefsBot|AhrefsSiteAudit", "AhrefsBot", BotTypes.SeoTool),
            R("SemrushBot|SiteAuditBot", "SemrushBot", BotTypes.SeoTool),
            R("MJ12bot", "MJ12bot (Majestic)", BotTypes.SeoTool),
            R("DotBot", "DotBot (Moz)", BotTypes.SeoTool),
            R("rogerbot", "Rogerbot (Moz)", BotTypes.SeoTool),
            R("BLEXBot", "BLEXBot", BotTypes.SeoTool),
            R("Screaming Frog", "Screaming Frog", BotTypes.SeoTool),
            R("DataForSeoBot|serpstatbot|MegaIndex|SEOkicks|Barkrowler|SISTRIX|Sitebulb|ContentKing", "SEO crawler", BotTypes.SeoTool),
            R("facebookexternalhit|facebookcatalog|Facebot", "Facebook preview", BotTypes.SocialPreview),
            R("Twitterbot", "Twitter/X preview", BotTypes.SocialPreview),
            R("LinkedInBot", "LinkedIn preview", BotTypes.SocialPreview),
            R("WhatsApp", "WhatsApp preview", BotTypes.SocialPreview),
            R("Slackbot|Slack-ImgProxy", "Slack preview", BotTypes.SocialPreview),
            R("TelegramBot", "Telegram preview", BotTypes.SocialPreview),
            R("Discordbot", "Discord preview", BotTypes.SocialPreview),
            R("Pinterestbot", "Pinterest preview", BotTypes.SocialPreview),
            R("SkypeUriPreview|Embedly|redditbot|vkShare|Mastodon", "Link preview", BotTypes.SocialPreview),
            R("Chrome-Lighthouse|Lighthouse|PageSpeed|Google Page Speed", "Lighthouse / PageSpeed", BotTypes.Monitoring),
            R("GTmetrix", "GTmetrix", BotTypes.Monitoring),
            R("Pingdom", "Pingdom", BotTypes.Monitoring),
            R("UptimeRobot", "UptimeRobot", BotTypes.Monitoring),
            R("StatusCake|Site24x7|BetterUptime|Better Stack|HetrixTools|Datadog|NewRelic|Zabbix|Nagios|Uptime-Kuma|UptimeKuma", "Uptime monitor", BotTypes.Monitoring),
            R("WebPageTest|PTST", "WebPageTest", BotTypes.Monitoring),
            R(@"(^|\s)curl/", "curl", BotTypes.Scraper),
            R(@"\bWget\b", "Wget", BotTypes.Scraper),
            R("python-requests|python-urllib|python-httpx|aiohttp|httpx|Python/", "Python script", BotTypes.Scraper),
            R("Go-http-client", "Go client", BotTypes.Scraper),
            R("Java/|Apache-HttpClient|okhttp|Jakarta Commons", "Java client", BotTypes.Scraper),
            R(@"node-fetch|axios/|undici|got \(", "Node client", BotTypes.Scraper),
            R("libwww-perl|LWP::|Mechanize", "Perl client", BotTypes.Scraper),
            R("Scrapy|HTTrack|WebCopier|Offline Explorer", "Scraper", BotTypes.Scraper),
            R("PostmanRuntime|insomnia|Paw/|Thunder Client", "API client", BotTypes.Scraper),
            R("GuzzleHttp|Faraday|Ruby|Dart/|RestSharp|HttpClient|WinHttp", "HTTP library", BotTypes.Scraper),
            R("masscan|zgrab|nmap|sqlmap|nikto|Nuclei|Acunetix|Netsparker|Nessus|OpenVAS|wpscan|CensysInspect|Expanse|Shodan|internet-measurement", "Security scanner", BotTypes.Scraper),
        ];

        private static readonly Regex GenericBot = new(
            @"(?<![a-z])(bot|crawler|spider|scraper|crawl)(?![a-z])|[a-z]bot(?=[/;)\s]|$)|(fetcher|checker|validator|scanner)[/\s;)]",
            RegexOptions.IgnoreCase | RegexOptions.Compiled | RegexOptions.CultureInvariant, TimeSpan.FromMilliseconds(50));

        public static BotVerdict? ClassifyUserAgent(string? userAgent)
        {
            if (string.IsNullOrWhiteSpace(userAgent))
                return new BotVerdict(true, BotTypes.Unknown, "No user agent", 100);

            try
            {
                foreach (var rule in KnownBots)
                    if (rule.Pattern.IsMatch(userAgent))
                        return new BotVerdict(true, rule.Type, rule.Name, 100);

                if (!userAgent.Contains("cubot", StringComparison.OrdinalIgnoreCase) && GenericBot.IsMatch(userAgent))
                    return new BotVerdict(true, BotTypes.Unknown, "Unidentified bot", 90);
            }
            catch (RegexMatchTimeoutException)
            {
                return new BotVerdict(true, BotTypes.Unknown, "Malformed user agent", 80);
            }

            return null;
        }

        public static BotVerdict Evaluate(string? userAgent, string? acceptLanguage, ClientSignals? signals, int recentPageViews)
        {
            var known = ClassifyUserAgent(userAgent);
            if (known != null) return known;

            var score = 0;
            var parsed = UserAgentParser.Parse(userAgent, null);

            if (signals?.Webdriver == true) score += 60;
            if (string.IsNullOrWhiteSpace(acceptLanguage)) score += 25;
            if (signals?.Languages is 0) score += 25;
            if (signals?.ScreenWidth is 0 || signals?.ScreenHeight is 0) score += 25;
            if (signals?.Plugins is 0 && parsed.Browser == "Chrome" && parsed.DeviceType == "desktop") score += 10;
            if (parsed.BrowserMajor is > 0 and < 80) score += 15;
            if (recentPageViews > 20) score += 40;
            else if (recentPageViews > 10) score += 20;

            score = Math.Min(score, 99);
            if (score < SuspectedThreshold) return new BotVerdict(false, null, null, score);

            return signals?.Webdriver == true
                ? new BotVerdict(true, BotTypes.Headless, "Automated browser", score)
                : new BotVerdict(true, BotTypes.Suspected, "Suspected bot", score);
        }
    }
}
