using Kafproperties.Application.Common;
using Kafproperties.Application.DTOs;
using Kafproperties.Application.Interfaces;
using Kafproperties.Domain.Entities;

namespace Kafproperties.Application.Services
{
    public class NewsCatalogService : INewsCatalogService
    {
        private readonly INewsRepository _repository;

        public NewsCatalogService(INewsRepository repository)
        {
            _repository = repository;
        }

        public async Task<NewsAdminIndexDto> GetAdminIndexAsync(string articleType = "News", CancellationToken cancellationToken = default)
        {
            var pageSlug = string.Equals(articleType, "Insight", StringComparison.OrdinalIgnoreCase) ? "insights-articles" : "news";
            return new NewsAdminIndexDto
            {
                ArticleType = articleType,
                Articles = await _repository.GetArticlesWithGalleryAsync(articleType, activeOnly: false, cancellationToken),
                NewsPageSetting = await _repository.GetPageBySlugAsync(pageSlug, activeOnly: false, cancellationToken)
            };
        }

        public async Task<NewsPublicIndexDto> GetPublicListAsync(string articleType, bool isArabic, CancellationToken cancellationToken = default)
        {
            var pageSlug = string.Equals(articleType, "Insight", StringComparison.OrdinalIgnoreCase) ? "insights-articles" : "news";
            return new NewsPublicIndexDto
            {
                IsArabic = isArabic,
                ArticleType = articleType,
                PageBanner = await _repository.GetPageBySlugAsync(pageSlug, activeOnly: true, cancellationToken),
                Articles = await _repository.GetArticlesWithGalleryAsync(articleType, activeOnly: true, cancellationToken)
            };
        }

        public async Task<NewsPublicDetailsDto?> GetPublicDetailsBySlugAsync(string pageUrl, string articleType, bool isArabic, CancellationToken cancellationToken = default)
        {
            var normalized = SlugHelper.Normalize(pageUrl);
            if (string.IsNullOrEmpty(normalized)) return null;

            var article = await _repository.GetArticleBySlugAsync(normalized, activeOnly: true, includeGallery: true, cancellationToken);
            if (article is null || !string.Equals(article.ArticleType, articleType, StringComparison.OrdinalIgnoreCase)) return null;

            var pageSlug = string.Equals(articleType, "Insight", StringComparison.OrdinalIgnoreCase) ? "insights-articles" : "news";
            return new NewsPublicDetailsDto
            {
                IsArabic = isArabic,
                NewsPageBanner = await _repository.GetPageBySlugAsync(pageSlug, activeOnly: true, cancellationToken),
                Article = article,
                GalleryImages = article.GalleryImages.Where(g => g.IsActive).OrderBy(g => g.DisplayOrder).ThenBy(g => g.Id).ToList()
            };
        }

        public async Task<NewsArticle?> GetPublicArticleByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            var article = await _repository.GetArticleByIdAsync(id, includeGallery: false, cancellationToken);
            return article is not null && article.IsActive ? article : null;
        }

        public Task<NewsArticle?> GetFirstActiveArticleAsync(string articleType = "News", CancellationToken cancellationToken = default) =>
            _repository.GetFirstActiveArticleAsync(articleType, cancellationToken);

        public Task<NewsArticle?> GetArticleByIdAsync(int id, bool includeGallery = false, CancellationToken cancellationToken = default) =>
            _repository.GetArticleByIdAsync(id, includeGallery, cancellationToken);

        public Task<bool> IsPageUrlTakenAsync(string pageUrl, int? excludeArticleId = null, CancellationToken cancellationToken = default) =>
            _repository.IsPageUrlTakenAsync(SlugHelper.Normalize(pageUrl), excludeArticleId, cancellationToken);

        public Task<NewsArticle> SaveArticleAsync(NewsArticle article, CancellationToken cancellationToken = default)
        {
            article.PageUrl = SlugHelper.Normalize(article.PageUrl);
            return _repository.SaveOrderedAsync(article, cancellationToken);
        }

        public Task<NewsArticle?> DeleteArticleAsync(int id, CancellationToken cancellationToken = default) =>
            _repository.DeleteWithOrderShiftAsync<NewsArticle>(id, cancellationToken);

        public Task UpdateArticleOrdersAsync(List<int> orderedIds, CancellationToken cancellationToken = default) =>
            _repository.UpdateDisplayOrdersAsync<NewsArticle>(orderedIds, cancellationToken);

        public Task<List<NewsGalleryImage>> GetGalleryImagesAsync(int articleId, CancellationToken cancellationToken = default) =>
            _repository.GetGalleryImagesByArticleIdAsync(articleId, activeOnly: false, cancellationToken);

        public Task<NewsGalleryImage?> GetGalleryImageByIdAsync(int id, CancellationToken cancellationToken = default) =>
            _repository.GetByIdAsync<NewsGalleryImage>(id, cancellationToken);

        public Task<NewsGalleryImage> SaveGalleryImageAsync(NewsGalleryImage image, CancellationToken cancellationToken = default) =>
            _repository.SaveGalleryImageAsync(image, cancellationToken);

        public Task<NewsGalleryImage?> DeleteGalleryImageAsync(int id, CancellationToken cancellationToken = default) =>
            _repository.DeleteGalleryImageWithOrderShiftAsync(id, cancellationToken);

        public Task UpdateGalleryImageOrdersAsync(int articleId, List<int> orderedIds, CancellationToken cancellationToken = default) =>
            _repository.UpdateGalleryDisplayOrdersAsync(articleId, orderedIds, cancellationToken);
    }
}
