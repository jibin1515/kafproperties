using Kafproperties.Application.DTOs;
using Kafproperties.Domain.Entities;

namespace Kafproperties.Application.Services
{
    public interface INewsCatalogService
    {
        Task<NewsAdminIndexDto> GetAdminIndexAsync(string articleType = "News", CancellationToken cancellationToken = default);
        Task<NewsPublicIndexDto> GetPublicListAsync(string articleType, bool isArabic, CancellationToken cancellationToken = default);
        Task<NewsPublicDetailsDto?> GetPublicDetailsBySlugAsync(string pageUrl, string articleType, bool isArabic, CancellationToken cancellationToken = default);
        Task<NewsArticle?> GetPublicArticleByIdAsync(int id, CancellationToken cancellationToken = default);
        Task<NewsArticle?> GetFirstActiveArticleAsync(string articleType = "News", CancellationToken cancellationToken = default);
        Task<NewsArticle?> GetArticleByIdAsync(int id, bool includeGallery = false, CancellationToken cancellationToken = default);
        Task<bool> IsPageUrlTakenAsync(string pageUrl, int? excludeArticleId = null, CancellationToken cancellationToken = default);
        Task<NewsArticle> SaveArticleAsync(NewsArticle article, CancellationToken cancellationToken = default);
        Task<NewsArticle?> DeleteArticleAsync(int id, CancellationToken cancellationToken = default);
        Task UpdateArticleOrdersAsync(List<int> orderedIds, CancellationToken cancellationToken = default);

        Task<List<NewsGalleryImage>> GetGalleryImagesAsync(int articleId, CancellationToken cancellationToken = default);
        Task<NewsGalleryImage?> GetGalleryImageByIdAsync(int id, CancellationToken cancellationToken = default);
        Task<NewsGalleryImage> SaveGalleryImageAsync(NewsGalleryImage image, CancellationToken cancellationToken = default);
        Task<NewsGalleryImage?> DeleteGalleryImageAsync(int id, CancellationToken cancellationToken = default);
        Task UpdateGalleryImageOrdersAsync(int articleId, List<int> orderedIds, CancellationToken cancellationToken = default);
    }
}
