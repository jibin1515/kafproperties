using System.Text.RegularExpressions;
using Kafproperties.Application.Common;
using Kafproperties.Application.Helpers;
using Kafproperties.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Kafproperties.Web.Helpers
{
    public sealed record PublicPage(string Section, string Path, string Title, string? Description, DateTime? Modified);

    public sealed class PublicPageCatalog
    {
        private readonly KafpropertiesDbContext _db;
        private readonly SeoSettingsService _seo;

        public PublicPageCatalog(KafpropertiesDbContext db, SeoSettingsService seo)
        {
            _db = db;
            _seo = seo;
        }

        public async Task<List<PublicPage>> GetListedAsync()
        {
            var snapshot = await _seo.GetAsync();
            var all = await GetAsync();
            return all.Where(p =>
            {
                var rule = snapshot.Rule(p.Path);
                return rule == null || (!rule.NoIndex && !rule.ExcludeFromSitemap);
            }).ToList();
        }

        public async Task<List<PublicPage>> GetAsync()
        {
            var result = new List<PublicPage>();

            var pages = await _db.Pages.AsNoTracking()
                .Where(p => p.IsActive)
                .OrderBy(p => p.DisplayOrder)
                .ThenBy(p => p.Id)
                .ToListAsync();

            foreach (var page in pages)
            {
                var cleanSlug = (page.PageSlug ?? string.Empty).Trim().TrimStart('/');
                var path = cleanSlug is "index" or "home" or "" ? "/" : "/" + cleanSlug;
                var title = !string.IsNullOrWhiteSpace(page.MetaTitle)
                    ? page.MetaTitle!
                    : SeoDefaults.TitleForPage(cleanSlug, page.PageName);
                var desc = !string.IsNullOrWhiteSpace(page.MetaDescription)
                    ? page.MetaDescription!
                    : SeoDefaults.DescriptionForPage(cleanSlug);
                result.Add(new PublicPage("Main Pages", path, title, desc, page.UpdatedDate ?? page.CreatedDate));
            }

            foreach (var def in StandardPages.Definitions)
            {
                var path = def.Slug == StandardPages.HomeSlug ? "/" : "/" + def.Slug;
                if (result.All(p => !string.Equals(p.Path, path, StringComparison.OrdinalIgnoreCase)))
                {
                    result.Add(new PublicPage("Main Pages", path, def.DefaultSeoTitle, def.DefaultSeoDescription, null));
                }
            }

            var services = await _db.Services.AsNoTracking()
                .Where(s => s.IsActive)
                .OrderBy(s => s.DisplayOrder)
                .ThenBy(s => s.Id)
                .ToListAsync();
            foreach (var s in services)
            {
                var slug = !string.IsNullOrWhiteSpace(s.PageUrl) ? s.PageUrl.TrimStart('/') : s.Id.ToString();
                var path = $"/services/{slug}";
                var title = !string.IsNullOrWhiteSpace(s.MetaTitle) ? s.MetaTitle! : SeoDefaults.WithBrand($"{s.Title} | Services");
                var desc = !string.IsNullOrWhiteSpace(s.MetaDescription) ? s.MetaDescription! : SeoDefaults.Snippet(s.ShortDescription ?? s.Overview);
                result.Add(new PublicPage("Services", path, title, desc, s.UpdatedDate ?? s.CreatedDate));
            }

            var properties = await _db.Properties.AsNoTracking()
                .Where(p => p.IsActive)
                .OrderBy(p => p.DisplayOrder)
                .ThenBy(p => p.Id)
                .ToListAsync();
            foreach (var p in properties)
            {
                var slug = !string.IsNullOrWhiteSpace(p.PageUrl) ? p.PageUrl.TrimStart('/') : p.Id.ToString();
                var path = $"/properties/{slug}";
                var title = !string.IsNullOrWhiteSpace(p.MetaTitle) ? p.MetaTitle! : SeoDefaults.WithBrand($"{p.Title} | Our Properties");
                var desc = !string.IsNullOrWhiteSpace(p.MetaDescription) ? p.MetaDescription! : SeoDefaults.Snippet(p.Overview);
                result.Add(new PublicPage("Properties", path, title, desc, p.UpdatedDate ?? p.CreatedDate));
            }

            var news = await _db.NewsArticles.AsNoTracking()
                .Where(n => n.IsActive)
                .OrderBy(n => n.DisplayOrder)
                .ThenByDescending(n => n.PublishedDate)
                .ToListAsync();
            foreach (var n in news)
            {
                var slug = !string.IsNullOrWhiteSpace(n.PageUrl) ? n.PageUrl.TrimStart('/') : n.Id.ToString();
                var isInsight = string.Equals(n.ArticleType, "Insight", StringComparison.OrdinalIgnoreCase);
                var prefix = isInsight ? "/insights-articles/" : "/news/";
                var section = isInsight ? "Insights & Articles" : "News & Updates";
                var title = !string.IsNullOrWhiteSpace(n.MetaTitle) ? n.MetaTitle! : SeoDefaults.WithBrand($"{n.Title} | {section}");
                var desc = !string.IsNullOrWhiteSpace(n.MetaDescription) ? n.MetaDescription! : SeoDefaults.Snippet(n.Summary ?? n.Content);
                result.Add(new PublicPage(section, $"{prefix}{slug}", title, desc, n.PublishedDate));
            }

            return result;
        }

        public static string Clean(string? text) => Regex.Replace(text ?? string.Empty, @"\s+", " ").Trim();
    }
}
