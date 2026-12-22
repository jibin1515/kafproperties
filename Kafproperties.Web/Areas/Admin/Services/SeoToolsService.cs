using System.Text.RegularExpressions;
using Kafproperties.Application.DTOs.Seo;
using Kafproperties.Domain.Entities;
using Kafproperties.Infrastructure.Persistence;
using Kafproperties.Web.Helpers;
using Microsoft.EntityFrameworkCore;

namespace Kafproperties.Web.Areas.Admin.Services
{
    public sealed class SeoToolsService
    {
        private readonly KafpropertiesDbContext _db;
        private readonly SeoSettingsService _cache;

        public SeoToolsService(KafpropertiesDbContext db, SeoSettingsService cache)
        {
            _db = db;
            _cache = cache;
        }

        public bool TablesMissing { get; private set; }

        private async Task<T> Read<T>(Func<Task<T>> read, T fallback)
        {
            try { return await read(); }
            catch { TablesMissing = true; return fallback; }
        }

        public async Task<Dictionary<string, string>> SettingsAsync()
        {
            var result = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            var list = await Read(async () => await _db.SeoSettings.AsNoTracking().ToListAsync(), new List<SeoSetting>());
            foreach (var s in list) result[s.SettingKey] = s.SettingValue ?? string.Empty;
            return result;
        }

        public async Task SetManyAsync(IDictionary<string, string?> values)
        {
            var existing = (await _db.SeoSettings.ToListAsync()).ToDictionary(s => s.SettingKey, StringComparer.OrdinalIgnoreCase);
            foreach (var (key, value) in values)
            {
                var text = value?.Trim() ?? string.Empty;
                if (existing.TryGetValue(key, out var row))
                {
                    row.SettingValue = text;
                    _db.SeoSettings.Update(row);
                }
                else if (text.Length > 0)
                {
                    await _db.SeoSettings.AddAsync(new SeoSetting { SettingKey = key, SettingValue = text });
                }
            }
            await _db.SaveChangesAsync();
            _cache.Invalidate();
        }

        public async Task<string?> SaveRobotsAsync(string? text)
        {
            text = (text ?? string.Empty).Replace("\r\n", "\n").Trim();
            if (text.Length > 0)
            {
                var lines = text.Split('\n').Select(l => Regex.Replace(l.Split('#')[0], @"\s+", " ").Trim().ToLowerInvariant());
                if (lines.Any(l => l == "disallow: /")) return "Not saved: \"Disallow: /\" would block search engines from the entire site.";
                if (text.Length > 20000) return "Not saved: the text is too long.";
            }
            await SetManyAsync(new Dictionary<string, string?>
            {
                [SeoKeys.RobotsTxt] = text == SeoSettingsService.DefaultRobots.Trim() ? string.Empty : text
            });
            return null;
        }

        public async Task<string?> SaveTrackingAsync(string? ga4, string? gtm, string? ads, string? pixel, string? google, string? bing)
        {
            ga4 = Clean(ga4); gtm = Clean(gtm); ads = Clean(ads); pixel = Clean(pixel); google = Clean(google); bing = Clean(bing);
            if (ga4.Length > 0 && !TrackingScript.IsGa4(ga4)) return "Google Analytics ID must look like G-XXXXXXXXXX.";
            if (gtm.Length > 0 && !TrackingScript.IsGtm(gtm)) return "Google Tag Manager ID must look like GTM-XXXXXXX.";
            if (ads.Length > 0 && !TrackingScript.IsAds(ads)) return "Google Ads ID must look like AW-123456789.";
            if (pixel.Length > 0 && !TrackingScript.IsPixel(pixel)) return "Meta Pixel ID must be 8 to 20 digits.";
            if (google.Length > 0 && !TrackingScript.IsToken(google)) return "Google verification: paste only the token from content=\"...\".";
            if (bing.Length > 0 && !TrackingScript.IsToken(bing)) return "Bing verification: paste only the token from content=\"...\".";

            await SetManyAsync(new Dictionary<string, string?>
            {
                [SeoKeys.Ga4] = ga4,
                [SeoKeys.Gtm] = gtm,
                [SeoKeys.GoogleAds] = ads,
                [SeoKeys.MetaPixel] = pixel,
                [SeoKeys.GoogleVerification] = google,
                [SeoKeys.BingVerification] = bing,
            });
            return null;
        }

        public async Task<string?> SaveSitemapExtraAsync(string? text)
        {
            var lines = (text ?? string.Empty).Replace("\r", "").Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).ToList();
            foreach (var line in lines)
            {
                if (!line.StartsWith('/') || line.StartsWith("//") || line.IndexOfAny([' ', '<', '>', '"', '?', '#']) >= 0 || line.Length > 300)
                    return $"Not saved: \"{line}\" is not a valid path. Start each path with / (for example /brochures).";
            }
            await SetManyAsync(new Dictionary<string, string?> { [SeoKeys.SitemapExtra] = string.Join("\n", lines) });
            return null;
        }

        public async Task<Dictionary<string, SeoPageRule>> RulesAsync()
        {
            var list = await Read(async () => await _db.SeoPageRules.AsNoTracking().ToListAsync(), new List<SeoPageRule>());
            return list.ToDictionary(r => SeoSettingsService.Normalize(r.Path), StringComparer.OrdinalIgnoreCase);
        }

        public async Task<string?> SaveRuleAsync(string? path, bool noIndex, bool excludeFromSitemap, string? canonical)
        {
            var key = SeoSettingsService.Normalize(path);
            canonical = Clean(canonical);
            if (canonical.Length > 0)
            {
                var site = canonical.StartsWith('/') && !canonical.StartsWith("//");
                var full = Uri.TryCreate(canonical, UriKind.Absolute, out var uri) && (uri.Scheme == "http" || uri.Scheme == "https");
                if ((!site && !full) || canonical.Length > 500 || canonical.IndexOfAny([' ', '<', '>', '"']) >= 0)
                    return "Canonical address must be a full https:// URL or a site path starting with /.";
            }

            var existing = await _db.SeoPageRules.FirstOrDefaultAsync(r => r.Path == key);
            var isDefault = !noIndex && !excludeFromSitemap && canonical.Length == 0;
            if (existing == null)
            {
                if (!isDefault)
                {
                    await _db.SeoPageRules.AddAsync(new SeoPageRule
                    {
                        Path = key,
                        NoIndex = noIndex,
                        ExcludeFromSitemap = excludeFromSitemap,
                        CanonicalUrl = canonical.Length == 0 ? null : canonical
                    });
                }
            }
            else if (isDefault) _db.SeoPageRules.Remove(existing);
            else
            {
                existing.NoIndex = noIndex;
                existing.ExcludeFromSitemap = excludeFromSitemap;
                existing.CanonicalUrl = canonical.Length == 0 ? null : canonical;
                _db.SeoPageRules.Update(existing);
            }
            await _db.SaveChangesAsync();
            _cache.Invalidate();
            return null;
        }

        public async Task<List<SeoRedirect>> RedirectsAsync()
        {
            var list = await Read(async () => await _db.SeoRedirects.AsNoTracking().ToListAsync(), new List<SeoRedirect>());
            return list.OrderBy(r => r.FromPath).ToList();
        }

        public async Task<string?> AddRedirectAsync(string? from, string? to, bool permanent)
        {
            from = Clean(from); to = Clean(to);
            if (from.Length == 0 || to.Length == 0) return "Fill in both the old and the new path.";
            if (from.StartsWith("http", StringComparison.OrdinalIgnoreCase))
            {
                if (!Uri.TryCreate(from, UriKind.Absolute, out var u)) return "The old address is not valid.";
                from = u.AbsolutePath;
            }
            if (!from.StartsWith('/') || from.StartsWith("//") || from.IndexOfAny([' ', '<', '>', '"', '?', '#']) >= 0)
                return "The old address must be a path starting with / (for example /old-page).";
            var fromKey = SeoSettingsService.Normalize(from);
            if (fromKey == "/" || fromKey.StartsWith("/admin") || fromKey.StartsWith("/css") || fromKey.StartsWith("/js") || fromKey.StartsWith("/en/assets") || fromKey.StartsWith("/ar/assests"))
                return "That system path cannot be redirected.";

            var siteTarget = to.StartsWith('/') && !to.StartsWith("//");
            var fullTarget = Uri.TryCreate(to, UriKind.Absolute, out var t) && (t.Scheme == "http" || t.Scheme == "https");
            if ((!siteTarget && !fullTarget) || to.Length > 500 || to.IndexOfAny([' ', '<', '>', '"']) >= 0)
                return "The destination must be a full https:// URL or a path starting with /.";
            if (siteTarget && SeoSettingsService.Normalize(to) == fromKey) return "The old and destination addresses cannot be the same.";

            var all = await _db.SeoRedirects.AsNoTracking().ToListAsync();
            if (all.Any(r => SeoSettingsService.Normalize(r.FromPath) == fromKey)) return "A redirect already exists for that old path.";
            if (siteTarget && all.Any(r => SeoSettingsService.Normalize(r.FromPath) == SeoSettingsService.Normalize(to)))
                return "The destination is already redirected elsewhere; point directly to the final address.";
            if (all.Any(r => r.ToUrl.StartsWith('/') && SeoSettingsService.Normalize(r.ToUrl) == fromKey))
                return "Another redirect already points to that old path, which would form a chain.";

            await _db.SeoRedirects.AddAsync(new SeoRedirect { FromPath = fromKey, ToUrl = to, Permanent = permanent, IsActive = true, CreatedAt = DateTime.UtcNow });
            await _db.SaveChangesAsync();
            _cache.Invalidate();
            return null;
        }

        public async Task DeleteRedirectAsync(int id)
        {
            var row = await _db.SeoRedirects.FindAsync(id);
            if (row == null) return;
            _db.SeoRedirects.Remove(row);
            await _db.SaveChangesAsync();
            _cache.Invalidate();
        }

        public async Task ToggleRedirectAsync(int id)
        {
            var row = await _db.SeoRedirects.FindAsync(id);
            if (row == null) return;
            row.IsActive = !row.IsActive;
            _db.SeoRedirects.Update(row);
            await _db.SaveChangesAsync();
            _cache.Invalidate();
        }

        private static string Clean(string? text) => Regex.Replace(text ?? string.Empty, @"\s+", " ").Trim();
    }
}
