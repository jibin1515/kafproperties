using Kafproperties.Application.Common;
using Kafproperties.Application.Services;
using Kafproperties.Domain.Entities;
using Microsoft.Extensions.Caching.Memory;

namespace Kafproperties.Web.Helpers
{
    public sealed record PageRouteMap(
        IReadOnlyDictionary<string, string> CanonicalToSlug,
        IReadOnlyDictionary<string, string> SlugToCanonical,
        IReadOnlyDictionary<string, PageSetting> CanonicalToPageSetting)
    {
        public bool IsPageActive(string canonicalSlug) =>
            !CanonicalToPageSetting.TryGetValue(canonicalSlug, out var page) || page.IsActive;
    }

    public sealed class PageRouteResolver
    {
        private const string CacheKey = "kaf_dynamic_page_route_map_v1";
        private static readonly TimeSpan CacheTtl = TimeSpan.FromMinutes(10);

        private readonly IServiceScopeFactory _scopeFactory;
        private readonly IMemoryCache _cache;

        public PageRouteResolver(IServiceScopeFactory scopeFactory, IMemoryCache cache)
        {
            _scopeFactory = scopeFactory;
            _cache = cache;
        }

        public void Invalidate()
        {
            _cache.Remove(CacheKey);
        }

        public async Task<PageRouteMap> GetMapAsync(CancellationToken cancellationToken = default)
        {
            if (_cache.TryGetValue(CacheKey, out PageRouteMap? cached) && cached is not null)
            {
                return cached;
            }

            List<PageSetting> pages;
            using (var scope = _scopeFactory.CreateScope())
            {
                var pageService = scope.ServiceProvider.GetRequiredService<IPageSettingService>();
                pages = await pageService.GetAllAsync(cancellationToken);
            }

            var canonicalToSlug = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            var slugToCanonical = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            var canonicalToSetting = new Dictionary<string, PageSetting>(StringComparer.OrdinalIgnoreCase);
            var matchedIds = new HashSet<int>();

            // Pass 1: exact canonical slug match
            foreach (var def in StandardPages.Definitions)
            {
                var match = pages.FirstOrDefault(p =>
                    !matchedIds.Contains(p.Id) &&
                    string.Equals(StandardPages.NormalizeSlug(p.PageSlug), def.Slug, StringComparison.OrdinalIgnoreCase));
                if (match is not null)
                {
                    Assign(def.Slug, match);
                }
            }

            // Pass 2: match renamed standard pages by PageName
            foreach (var def in StandardPages.Definitions)
            {
                if (canonicalToSlug.ContainsKey(def.Slug)) continue;

                var match = pages.FirstOrDefault(p =>
                    !matchedIds.Contains(p.Id) &&
                    string.Equals(p.PageName?.Trim(), def.Name, StringComparison.OrdinalIgnoreCase));
                if (match is not null)
                {
                    Assign(def.Slug, match);
                }
            }

            // Pass 3: match remaining renamed standard pages by DisplayOrder (1..N)
            for (var i = 0; i < StandardPages.Definitions.Count; i++)
            {
                var def = StandardPages.Definitions[i];
                if (canonicalToSlug.ContainsKey(def.Slug)) continue;

                var expectedOrder = i + 1;
                var match = pages.FirstOrDefault(p =>
                    !matchedIds.Contains(p.Id) &&
                    p.DisplayOrder == expectedOrder &&
                    !p.IsPermanent);
                if (match is not null)
                {
                    Assign(def.Slug, match);
                }
            }

            // Fallback defaults for any unmatched standard page
            foreach (var def in StandardPages.Definitions)
            {
                if (!canonicalToSlug.ContainsKey(def.Slug))
                {
                    canonicalToSlug[def.Slug] = def.Slug;
                    slugToCanonical.TryAdd(def.Slug, def.Slug);
                }
            }

            void Assign(string canonical, PageSetting page)
            {
                matchedIds.Add(page.Id);
                var activeSlug = string.Equals(canonical, StandardPages.HomeSlug, StringComparison.OrdinalIgnoreCase)
                    ? StandardPages.HomeSlug
                    : StandardPages.NormalizeSlug(page.PageSlug);
                if (string.IsNullOrEmpty(activeSlug))
                {
                    activeSlug = canonical;
                }

                canonicalToSlug[canonical] = activeSlug;
                canonicalToSetting[canonical] = page;
                slugToCanonical[activeSlug] = canonical;
            }

            var map = new PageRouteMap(canonicalToSlug, slugToCanonical, canonicalToSetting);
            _cache.Set(CacheKey, map, CacheTtl);
            return map;
        }

        public async Task<string> GetSlugAsync(string canonicalSlug, CancellationToken cancellationToken = default)
        {
            var map = await GetMapAsync(cancellationToken);
            return map.CanonicalToSlug.TryGetValue(canonicalSlug, out var slug) ? slug : canonicalSlug;
        }

        public async Task<string> GetPublicPathAsync(string canonicalSlug, bool isArabic, CancellationToken cancellationToken = default)
        {
            var slug = await GetSlugAsync(canonicalSlug, cancellationToken);
            if (string.Equals(slug, StandardPages.HomeSlug, StringComparison.OrdinalIgnoreCase))
            {
                return isArabic ? "/ar" : "/";
            }

            return isArabic ? $"/ar/{slug}" : $"/{slug}";
        }

        public async Task<PageSetting?> GetPageBannerAsync(string canonicalSlug, CancellationToken cancellationToken = default)
        {
            var map = await GetMapAsync(cancellationToken);
            if (map.CanonicalToPageSetting.TryGetValue(canonicalSlug, out var page) && page.IsActive)
            {
                return page;
            }

            return null;
        }
    }
}
