using Kafproperties.Application.DTOs;
using Kafproperties.Domain.Entities;

namespace Kafproperties.Application.Services
{
    public interface IPropertyCatalogService
    {
        Task<PropertyAdminIndexDto> GetAdminIndexAsync(CancellationToken cancellationToken = default);
        Task<PropertyPublicIndexDto> GetPublicListAsync(bool isArabic, CancellationToken cancellationToken = default);
        Task<PropertyPublicDetailsDto?> GetPublicDetailsBySlugAsync(string pageUrl, bool isArabic, CancellationToken cancellationToken = default);
        Task<Property?> GetPublicPropertyByIdAsync(int id, CancellationToken cancellationToken = default);
        Task<Property?> GetFirstActivePropertyAsync(CancellationToken cancellationToken = default);
        Task<Property?> GetPropertyByIdAsync(int id, bool includeGallery = false, CancellationToken cancellationToken = default);
        Task<bool> IsPropertyPageUrlTakenAsync(string pageUrl, int? excludePropertyId = null, CancellationToken cancellationToken = default);
        Task<Property> SavePropertyAsync(Property property, CancellationToken cancellationToken = default);
        Task<Property?> DeletePropertyAsync(int id, CancellationToken cancellationToken = default);
        Task UpdatePropertyOrdersAsync(List<int> orderedIds, CancellationToken cancellationToken = default);

        Task<List<PropertyCategory>> GetCategoriesAsync(bool activeOnly = false, CancellationToken cancellationToken = default);
        Task<PropertyCategory?> GetCategoryByIdAsync(int id, CancellationToken cancellationToken = default);
        Task<bool> IsCategorySlugTakenAsync(string slug, int? excludeCategoryId = null, CancellationToken cancellationToken = default);
        Task<PropertyCategory> SaveCategoryAsync(PropertyCategory category, CancellationToken cancellationToken = default);
        Task<PropertyCategory?> DeleteCategoryAsync(int id, CancellationToken cancellationToken = default);
        Task UpdateCategoryOrdersAsync(List<int> orderedIds, CancellationToken cancellationToken = default);

        Task<List<PropertyGalleryImage>> GetGalleryImagesAsync(int propertyId, CancellationToken cancellationToken = default);
        Task<PropertyGalleryImage?> GetGalleryImageByIdAsync(int id, CancellationToken cancellationToken = default);
        Task<PropertyGalleryImage> SaveGalleryImageAsync(PropertyGalleryImage image, CancellationToken cancellationToken = default);
        Task<PropertyGalleryImage?> DeleteGalleryImageAsync(int id, CancellationToken cancellationToken = default);
        Task UpdateGalleryImageOrdersAsync(int propertyId, List<int> orderedIds, CancellationToken cancellationToken = default);
    }
}
