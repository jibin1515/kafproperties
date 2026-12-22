using Kafproperties.Application.DTOs.Seo;
using Kafproperties.Application.Helpers;
using Kafproperties.Application.Interfaces;
using Kafproperties.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Kafproperties.Infrastructure.Services
{
    public class SeoAdminService : ISeoAdminService
    {
        private readonly KafpropertiesDbContext _context;

        public const string Pages = "pages";
        public const string Services = "services";
        public const string Properties = "properties";
        public const string News = "news";

        public static readonly (string Type, string Label, string Hint)[] Types =
        [
            (Pages, "Main pages", "Home, Company Overview, Vision Mission Values, Board of Directors, Services, Our Properties, News, Insights, and Contact pages."),
            (Services, "Services", "Individual real estate service detail pages."),
            (Properties, "Properties", "Individual property detail pages."),
            (News, "News & Insights", "Individual news updates and insight articles.")
        ];

        public SeoAdminService(KafpropertiesDbContext context)
        {
            _context = context;
        }

        public async Task<List<SeoGroup>> LoadAllAsync()
        {
            var groups = new List<SeoGroup>();
            foreach (var (type, label, hint) in Types)
            {
                groups.Add(new SeoGroup(type, label, hint, await LoadAsync(type)));
            }

            MarkDuplicateTitles(groups.SelectMany(g => g.Rows).Where(r => r.Active).ToList());
            return groups;
        }

        public async Task<List<SeoRow>> LoadAsync(string type)
        {
            switch (type?.ToLowerInvariant())
            {
                case Pages:
                    var pages = await _context.Pages
                        .OrderBy(p => p.DisplayOrder)
                        .ThenBy(p => p.Id)
                        .ToListAsync();

                    return pages.Select(p =>
                    {
                        var cleanSlug = (p.PageSlug ?? string.Empty).Trim().TrimStart('/');
                        var path = cleanSlug is "index" or "home" or "" ? "/" : "/" + cleanSlug;

                        return new SeoRow
                        {
                            Type = Pages,
                            Id = p.Id,
                            Name = !string.IsNullOrWhiteSpace(p.PageName) ? p.PageName : cleanSlug,
                            Path = path,
                            Active = p.IsActive,
                            Title = p.MetaTitle ?? string.Empty,
                            Description = p.MetaDescription ?? string.Empty,
                            DefaultTitle = SeoDefaults.TitleForPage(cleanSlug, p.PageName),
                            DefaultDescription = SeoDefaults.DescriptionForPage(cleanSlug)
                        };
                    }).ToList();

                case Services:
                    var services = await _context.Services.OrderBy(s => s.DisplayOrder).ThenBy(s => s.Id).ToListAsync();
                    return services.Select(s =>
                    {
                        var slug = !string.IsNullOrWhiteSpace(s.PageUrl) ? s.PageUrl.TrimStart('/') : s.Id.ToString();
                        var titleName = !string.IsNullOrWhiteSpace(s.Title) ? s.Title : "Service";
                        return new SeoRow
                        {
                            Type = Services,
                            Id = s.Id,
                            Name = titleName,
                            Path = $"/services/{slug}",
                            Active = s.IsActive,
                            Title = s.MetaTitle ?? string.Empty,
                            Description = s.MetaDescription ?? string.Empty,
                            DefaultTitle = SeoDefaults.WithBrand($"{titleName} | Services"),
                            DefaultDescription = SeoDefaults.Snippet(s.ShortDescription ?? s.Overview)
                        };
                    }).ToList();

                case Properties:
                    var properties = await _context.Properties.OrderBy(p => p.DisplayOrder).ThenBy(p => p.Id).ToListAsync();
                    return properties.Select(p =>
                    {
                        var slug = !string.IsNullOrWhiteSpace(p.PageUrl) ? p.PageUrl.TrimStart('/') : p.Id.ToString();
                        var titleName = !string.IsNullOrWhiteSpace(p.Title) ? p.Title : "Property";
                        return new SeoRow
                        {
                            Type = Properties,
                            Id = p.Id,
                            Name = titleName,
                            Path = $"/properties/{slug}",
                            Active = p.IsActive,
                            Title = p.MetaTitle ?? string.Empty,
                            Description = p.MetaDescription ?? string.Empty,
                            DefaultTitle = SeoDefaults.WithBrand($"{titleName} | Our Properties"),
                            DefaultDescription = SeoDefaults.Snippet(p.Overview)
                        };
                    }).ToList();

                case News:
                    var news = await _context.NewsArticles.OrderBy(n => n.DisplayOrder).ThenByDescending(n => n.PublishedDate).ToListAsync();
                    return news.Select(n =>
                    {
                        var slug = !string.IsNullOrWhiteSpace(n.PageUrl) ? n.PageUrl.TrimStart('/') : n.Id.ToString();
                        var isInsight = string.Equals(n.ArticleType, "Insight", StringComparison.OrdinalIgnoreCase);
                        var prefix = isInsight ? "/insights-articles/" : "/news/";
                        var titleName = !string.IsNullOrWhiteSpace(n.Title) ? n.Title : "Article";
                        return new SeoRow
                        {
                            Type = News,
                            Id = n.Id,
                            Name = titleName,
                            Path = $"{prefix}{slug}",
                            Active = n.IsActive,
                            Title = n.MetaTitle ?? string.Empty,
                            Description = n.MetaDescription ?? string.Empty,
                            DefaultTitle = SeoDefaults.WithBrand($"{titleName} | {(isInsight ? "Insights & Articles" : "News")}"),
                            DefaultDescription = SeoDefaults.Snippet(n.Summary ?? n.Content)
                        };
                    }).ToList();

                default:
                    return new List<SeoRow>();
            }
        }

        public async Task<SeoRow?> SaveAsync(SeoSaveRequest request)
        {
            if (request == null) return null;

            var title = Clean(request.Title, 200);
            var description = Clean(request.Description, 400);

            switch (request.Type?.ToLowerInvariant())
            {
                case Pages:
                {
                    var e = await _context.Pages.FindAsync((int)request.Id);
                    if (e == null) return null;
                    e.MetaTitle = title;
                    e.MetaDescription = description;
                    await _context.SaveChangesAsync();
                    break;
                }
                case Services:
                {
                    var e = await _context.Services.FindAsync((int)request.Id);
                    if (e == null) return null;
                    e.MetaTitle = title;
                    e.MetaDescription = description;
                    await _context.SaveChangesAsync();
                    break;
                }
                case Properties:
                {
                    var e = await _context.Properties.FindAsync((int)request.Id);
                    if (e == null) return null;
                    e.MetaTitle = title;
                    e.MetaDescription = description;
                    await _context.SaveChangesAsync();
                    break;
                }
                case News:
                {
                    var e = await _context.NewsArticles.FindAsync((int)request.Id);
                    if (e == null) return null;
                    e.MetaTitle = title;
                    e.MetaDescription = description;
                    await _context.SaveChangesAsync();
                    break;
                }
                default:
                    return null;
            }

            var rows = await LoadAsync(request.Type!);
            return rows.FirstOrDefault(r => r.Id == request.Id);
        }

        private static void MarkDuplicateTitles(List<SeoRow> rows)
        {
            var dup = rows
                .Where(r => !string.IsNullOrWhiteSpace(r.EffectiveTitle))
                .GroupBy(r => r.EffectiveTitle.Trim(), StringComparer.OrdinalIgnoreCase)
                .Where(g => g.Count() > 1)
                .SelectMany(g => g)
                .ToHashSet();

            foreach (var r in rows) r.DuplicateTitle = dup.Contains(r);
        }

        private static string? Clean(string? s, int max)
        {
            if (string.IsNullOrWhiteSpace(s)) return null;
            var t = s.Trim();
            return t.Length <= max ? t : t[..max];
        }
    }
}
