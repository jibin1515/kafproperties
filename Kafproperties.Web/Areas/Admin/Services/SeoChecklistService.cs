using System.Diagnostics;
using System.Net;
using System.Text.RegularExpressions;
using Kafproperties.Application.DTOs.Seo;
using Kafproperties.Web.Helpers;

namespace Kafproperties.Web.Areas.Admin.Services
{
    public enum CheckStatus { Pass, Warn, Fail, Manual }

    public sealed record CheckItem(string Group, string Name, CheckStatus Status, string Summary, List<string> Details, string? FixController = null, string? FixAction = null);

    public sealed class ChecklistResult
    {
        public List<CheckItem> Items { get; } = [];
        public int Pages { get; set; }
        public int Links { get; set; }
        public string Host { get; set; } = string.Empty;
        public double Seconds { get; set; }
        public DateTime At { get; } = DateTime.UtcNow;
    }

    public sealed class SeoChecklistService
    {
        private const int MaxPages = 30, MaxLinks = 80;
        private static readonly HttpClient Plain = CreateClient();

        private readonly PublicPageCatalog _catalog;
        private readonly SeoSettingsService _seo;

        public SeoChecklistService(PublicPageCatalog catalog, SeoSettingsService seo)
        {
            _catalog = catalog;
            _seo = seo;
        }

        private static HttpClient CreateClient()
        {
            var handler = new HttpClientHandler
            {
                AllowAutoRedirect = false,
                AutomaticDecompression = DecompressionMethods.All,
                ServerCertificateCustomValidationCallback = (_, _, _, _) => true
            };
            var client = new HttpClient(handler) { Timeout = TimeSpan.FromSeconds(10) };
            client.DefaultRequestHeaders.UserAgent.ParseAdd("KAFPropertiesSeoChecklist/1.0 (+site self-check)");
            return client;
        }

        public async Task<ChecklistResult> RunAsync(string host, bool isHttps)
        {
            var timer = Stopwatch.StartNew();
            var result = new ChecklistResult { Host = host };
            var snapshot = await _seo.GetAsync();

            var listed = await _catalog.GetListedAsync();
            var sample = listed.Take(MaxPages).Select(p => p.Path).Distinct().ToList();

            var pages = (await Task.WhenAll(sample.Select(path => FetchPageAsync(host, path)))).Where(p => p != null).Select(p => p!).ToList();
            result.Pages = pages.Count;

            var homeHeaders = await FetchHeadersAsync(host + "/");
            var robots = await FetchTextAsync(host + "/robots.txt");
            var sitemap = await FetchTextAsync(host + "/sitemap.xml");
            var llms = await FetchTextAsync(host + "/llms.txt");
            var favicon = await FetchStatusCodeAsync(host + "/en/assets/images/favicon.png");

            var internalLinks = pages.SelectMany(p => p.Links)
                .Where(l => l.StartsWith('/') && !l.StartsWith("//") && !l.StartsWith("/admin", StringComparison.OrdinalIgnoreCase))
                .Distinct()
                .Take(MaxLinks)
                .ToList();
            var linkCodes = await Task.WhenAll(internalLinks.Select(async l => (link: l, code: await FetchStatusCodeAsync(host + l))));
            var broken = linkCodes.Where(r => r.code == 0 || r.code >= 400).Select(r => $"{r.link} (code {r.code})").ToList();
            result.Links = internalLinks.Count;

            var hsts = homeHeaders.ContainsKey("Strict-Transport-Security");
            Add(result, "Technical", "HTTPS is enabled",
                !isHttps ? CheckStatus.Manual : (hsts ? CheckStatus.Pass : CheckStatus.Warn),
                !isHttps ? "Running on local HTTP test address. Production site should enforce HTTPS." : (hsts ? "HTTPS with HSTS header enabled." : "HTTPS active; HSTS header not detected."));

            Add(result, "Technical", "Site icon configured",
                favicon == 200 ? CheckStatus.Pass : CheckStatus.Warn,
                favicon == 200 ? "KAF Properties favicon responds with HTTP 200." : $"Favicon asset returned HTTP status {favicon}.");

            var missingViewport = pages.Where(p => !p.HasViewport).Select(p => p.Path).ToList();
            Add(result, "Technical", "Mobile Viewport Meta Tag",
                missingViewport.Count == 0 ? CheckStatus.Pass : CheckStatus.Fail,
                missingViewport.Count == 0 ? "All scanned pages include a responsive viewport meta tag." : $"{missingViewport.Count} page(s) missing viewport meta tag.", missingViewport);

            var missingCanonical = pages.Where(p => string.IsNullOrWhiteSpace(p.Canonical)).Select(p => p.Path).ToList();
            Add(result, "On-page SEO", "Canonical Tags",
                missingCanonical.Count == 0 ? CheckStatus.Pass : CheckStatus.Warn,
                missingCanonical.Count == 0 ? "All crawled pages define canonical tags." : $"{missingCanonical.Count} page(s) missing canonical link tag.", missingCanonical, "Seo", "Indexing");

            var missingTitles = pages.Where(p => string.IsNullOrWhiteSpace(p.Title)).Select(p => p.Path).ToList();
            var badLengthTitles = pages.Where(p => !string.IsNullOrWhiteSpace(p.Title) && (p.Title.Length < 20 || p.Title.Length > 70)).Select(p => $"{p.Path} ({p.Title.Length} chars)").ToList();
            Add(result, "On-page SEO", "Title Tags",
                missingTitles.Count == 0 && badLengthTitles.Count == 0 ? CheckStatus.Pass : (missingTitles.Count > 0 ? CheckStatus.Fail : CheckStatus.Warn),
                missingTitles.Count == 0 ? (badLengthTitles.Count == 0 ? "All page titles have optimal length." : $"{badLengthTitles.Count} page title(s) are outside 20-70 characters.") : $"{missingTitles.Count} page(s) have empty title tags.",
                missingTitles.Concat(badLengthTitles).ToList(), "Seo", "Titles");

            var missingDesc = pages.Where(p => string.IsNullOrWhiteSpace(p.Description)).Select(p => p.Path).ToList();
            Add(result, "On-page SEO", "Meta Descriptions",
                missingDesc.Count == 0 ? CheckStatus.Pass : CheckStatus.Warn,
                missingDesc.Count == 0 ? "All scanned pages have meta descriptions defined." : $"{missingDesc.Count} page(s) lack meta descriptions.", missingDesc, "Seo", "Titles");

            Add(result, "Content & Navigation", "Internal Links Integrity",
                broken.Count == 0 ? CheckStatus.Pass : CheckStatus.Fail,
                broken.Count == 0 ? $"All {internalLinks.Count} internal links answered with HTTP 200/3xx." : $"{broken.Count} broken link(s) found.", broken);

            var missingAlts = pages.SelectMany(p => p.ImagesWithoutAlt.Select(img => $"{p.Path} -> {img}")).ToList();
            Add(result, "Content & Navigation", "Image Alt Text",
                missingAlts.Count == 0 ? CheckStatus.Pass : CheckStatus.Warn,
                missingAlts.Count == 0 ? "All scanned images contain alt attributes." : $"{missingAlts.Count} image(s) missing alt text.", missingAlts);

            Add(result, "Search Engine Files", "Robots.txt",
                !string.IsNullOrWhiteSpace(robots) && !robots.Contains("Disallow: /") ? CheckStatus.Pass : CheckStatus.Fail,
                !string.IsNullOrWhiteSpace(robots) ? "robots.txt is live and reachable." : "robots.txt is empty or unreachable.", [], "Seo", "Files");

            Add(result, "Search Engine Files", "Sitemap.xml",
                !string.IsNullOrWhiteSpace(sitemap) && sitemap.Contains("<urlset") ? CheckStatus.Pass : CheckStatus.Fail,
                !string.IsNullOrWhiteSpace(sitemap) && sitemap.Contains("<urlset") ? "sitemap.xml is a valid XML urlset." : "sitemap.xml could not be verified.", [], "Seo", "Indexing");

            Add(result, "Search Engine Files", "AI Context File (llms.txt)",
                !string.IsNullOrWhiteSpace(llms) && llms.Contains("# ") ? CheckStatus.Pass : CheckStatus.Warn,
                !string.IsNullOrWhiteSpace(llms) ? "llms.txt is published for AI crawlers." : "llms.txt could not be reached.", [], "Seo", "Files");

            var ga4 = snapshot.Setting(SeoKeys.Ga4);
            var gtm = snapshot.Setting(SeoKeys.Gtm);
            var google = snapshot.Setting(SeoKeys.GoogleVerification);
            var hasAnalytics = TrackingScript.IsGa4(ga4) || TrackingScript.IsGtm(gtm);
            var hasGsc = TrackingScript.IsToken(google);
            Add(result, "Marketing & Analytics", "Analytics / Tag Manager",
                hasAnalytics ? CheckStatus.Pass : CheckStatus.Warn,
                hasAnalytics ? "Google Analytics 4 / Google Tag Manager connected." : "No GA4 or GTM ID saved.", [], "Seo", "Tracking");
            Add(result, "Marketing & Analytics", "Google Search Console Verification",
                hasGsc ? CheckStatus.Pass : CheckStatus.Warn,
                hasGsc ? "Search Console verification meta tag configured." : "Search Console verification code not entered.", [], "Seo", "Tracking");

            timer.Stop();
            result.Seconds = Math.Round(timer.Elapsed.TotalSeconds, 2);
            return result;
        }

        private static void Add(ChecklistResult res, string group, string name, CheckStatus status, string summary, List<string>? details = null, string? fixCtrl = null, string? fixAction = null)
            => res.Items.Add(new CheckItem(group, name, status, summary, details ?? [], fixCtrl, fixAction));

        private sealed record PageInfo(string Path, int Status, string Title, string Description, string Canonical, bool HasViewport, List<string> Links, List<string> ImagesWithoutAlt);

        private static async Task<PageInfo?> FetchPageAsync(string host, string path)
        {
            try
            {
                var res = await Plain.GetAsync(host + path);
                var status = (int)res.StatusCode;
                if (!res.IsSuccessStatusCode)
                    return new PageInfo(path, status, string.Empty, string.Empty, string.Empty, false, [], []);

                var html = await res.Content.ReadAsStringAsync();
                var titleMatch = Regex.Match(html, @"<title[^>]*>(.*?)</title>", RegexOptions.IgnoreCase | RegexOptions.Singleline);
                var title = titleMatch.Success ? WebUtility.HtmlDecode(titleMatch.Groups[1].Value.Trim()) : string.Empty;

                var descMatch = Regex.Match(html, @"<meta[^>]*name=[""']description[""'][^>]*content=[""']([^""']*)[""']", RegexOptions.IgnoreCase);
                if (!descMatch.Success)
                    descMatch = Regex.Match(html, @"<meta[^>]*content=[""']([^""']*)[""'][^>]*name=[""']description[""']", RegexOptions.IgnoreCase);
                var desc = descMatch.Success ? WebUtility.HtmlDecode(descMatch.Groups[1].Value.Trim()) : string.Empty;

                var canonMatch = Regex.Match(html, @"<link[^>]*rel=[""']canonical[""'][^>]*href=[""']([^""']*)[""']", RegexOptions.IgnoreCase);
                var canonical = canonMatch.Success ? canonMatch.Groups[1].Value.Trim() : string.Empty;

                var hasViewport = Regex.IsMatch(html, @"<meta[^>]*name=[""']viewport[""']", RegexOptions.IgnoreCase);

                var links = new List<string>();
                foreach (Match m in Regex.Matches(html, @"<a[^>]*href=[""']([^""'#]+)[""']", RegexOptions.IgnoreCase))
                {
                    var href = m.Groups[1].Value.Trim();
                    if (!string.IsNullOrEmpty(href)) links.Add(href);
                }

                var imagesWithoutAlt = new List<string>();
                foreach (Match m in Regex.Matches(html, @"<img\s+[^>]*>", RegexOptions.IgnoreCase))
                {
                    var tag = m.Value;
                    if (!Regex.IsMatch(tag, @"alt=[""'][^""']*[""']", RegexOptions.IgnoreCase))
                    {
                        var srcMatch = Regex.Match(tag, @"src=[""']([^""']*)[""']", RegexOptions.IgnoreCase);
                        imagesWithoutAlt.Add(srcMatch.Success ? srcMatch.Groups[1].Value : "image");
                    }
                }

                return new PageInfo(path, status, title, desc, canonical, hasViewport, links, imagesWithoutAlt);
            }
            catch { return null; }
        }

        private static async Task<Dictionary<string, string>> FetchHeadersAsync(string url)
        {
            var dict = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            try
            {
                using var req = new HttpRequestMessage(HttpMethod.Head, url);
                using var res = await Plain.SendAsync(req);
                foreach (var h in res.Headers) dict[h.Key] = string.Join(", ", h.Value);
            }
            catch { }
            return dict;
        }

        private static async Task<string> FetchTextAsync(string url)
        {
            try { return await Plain.GetStringAsync(url); }
            catch { return string.Empty; }
        }

        private static async Task<int> FetchStatusCodeAsync(string url)
        {
            try { using var res = await Plain.GetAsync(url); return (int)res.StatusCode; }
            catch { return 0; }
        }
    }
}
