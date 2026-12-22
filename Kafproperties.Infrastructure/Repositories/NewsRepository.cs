using Kafproperties.Application.Interfaces;
using Kafproperties.Domain.Entities;
using Kafproperties.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Kafproperties.Infrastructure.Repositories
{
    public class NewsRepository : EfCmsRepository, INewsRepository
    {
        public NewsRepository(KafpropertiesDbContext context) : base(context)
        {
        }

        public Task<List<NewsArticle>> GetArticlesWithGalleryAsync(string? articleType = null, bool activeOnly = false, CancellationToken cancellationToken = default)
        {
            var query = Context.NewsArticles.AsNoTracking().Include(n => n.GalleryImages).AsQueryable();
            if (!string.IsNullOrWhiteSpace(articleType)) query = query.Where(n => n.ArticleType == articleType);
            if (activeOnly) query = query.Where(n => n.IsActive);
            return query.OrderBy(n => n.DisplayOrder).ThenByDescending(n => n.PublishedDate).ThenBy(n => n.Id).ToListAsync(cancellationToken);
        }

        public Task<NewsArticle?> GetArticleByIdAsync(int id, bool includeGallery = false, CancellationToken cancellationToken = default)
        {
            var query = Context.NewsArticles.AsNoTracking().AsQueryable();
            if (includeGallery) query = query.Include(n => n.GalleryImages.OrderBy(g => g.DisplayOrder).ThenBy(g => g.Id));
            return query.FirstOrDefaultAsync(n => n.Id == id, cancellationToken);
        }

        public Task<NewsArticle?> GetArticleBySlugAsync(string pageUrl, bool activeOnly = true, bool includeGallery = true, CancellationToken cancellationToken = default)
        {
            var normalized = (pageUrl ?? string.Empty).Trim().Trim('/').ToLowerInvariant();
            var query = Context.NewsArticles.AsNoTracking().Where(n => n.PageUrl == normalized);
            if (activeOnly) query = query.Where(n => n.IsActive);
            if (includeGallery) query = query.Include(n => n.GalleryImages.OrderBy(g => g.DisplayOrder).ThenBy(g => g.Id));
            return query.FirstOrDefaultAsync(cancellationToken);
        }

        public Task<bool> IsPageUrlTakenAsync(string pageUrl, int? excludeArticleId = null, CancellationToken cancellationToken = default)
        {
            var normalized = (pageUrl ?? string.Empty).Trim().Trim('/').ToLowerInvariant();
            return Context.NewsArticles.AnyAsync(
                n => n.PageUrl == normalized && (!excludeArticleId.HasValue || n.Id != excludeArticleId.Value),
                cancellationToken);
        }

        public Task<NewsArticle?> GetFirstActiveArticleAsync(string? articleType = null, CancellationToken cancellationToken = default)
        {
            var query = Context.NewsArticles.AsNoTracking().Where(n => n.IsActive);
            if (!string.IsNullOrWhiteSpace(articleType)) query = query.Where(n => n.ArticleType == articleType);
            return query.OrderBy(n => n.DisplayOrder).ThenByDescending(n => n.PublishedDate).ThenBy(n => n.Id).FirstOrDefaultAsync(cancellationToken);
        }

        public Task<List<NewsGalleryImage>> GetGalleryImagesByArticleIdAsync(int articleId, bool activeOnly = false, CancellationToken cancellationToken = default)
        {
            var query = Context.NewsGalleryImages.AsNoTracking().Where(g => g.NewsArticleId == articleId);
            if (activeOnly) query = query.Where(g => g.IsActive);
            return query.OrderBy(g => g.DisplayOrder).ThenBy(g => g.Id).ToListAsync(cancellationToken);
        }

        public Task<NewsGalleryImage> SaveGalleryImageAsync(NewsGalleryImage image, CancellationToken cancellationToken = default) =>
            SaveScopedOrderedAsync(image, g => g.NewsArticleId == image.NewsArticleId, (cur, old) => cur.NewsArticleId = old.NewsArticleId, cancellationToken);

        public Task<NewsGalleryImage?> DeleteGalleryImageWithOrderShiftAsync(int imageId, CancellationToken cancellationToken = default) =>
            DeleteScopedWithOrderShiftAsync<NewsGalleryImage>(imageId, e => x => x.NewsArticleId == e.NewsArticleId, cancellationToken);

        public Task UpdateGalleryDisplayOrdersAsync(int articleId, List<int> orderedIds, CancellationToken cancellationToken = default) =>
            UpdateScopedDisplayOrdersAsync<NewsGalleryImage>(x => x.NewsArticleId == articleId, orderedIds, cancellationToken);
    }
}
