using Kafproperties.Domain.Entities;

namespace Kafproperties.Application.Interfaces
{
    public interface IPropertyRepository : ICmsRepository
    {
        Task<List<Property>> GetPropertiesWithDetailsAsync(bool activeOnly = false, CancellationToken cancellationToken = default);
        Task<Property?> GetPropertyByIdAsync(int id, bool includeGallery = false, CancellationToken cancellationToken = default);
        Task<Property?> GetPropertyBySlugAsync(string pageUrl, bool activeOnly = true, bool includeGallery = true, CancellationToken cancellationToken = default);
        Task<Property?> GetFirstActivePropertyAsync(CancellationToken cancellationToken = default);
        Task<bool> IsPropertyPageUrlTakenAsync(string pageUrl, int? excludePropertyId = null, CancellationToken cancellationToken = default);
        Task<bool> IsCategorySlugTakenAsync(string slug, int? excludeCategoryId = null, CancellationToken cancellationToken = default);

        Task<List<PropertyGalleryImage>> GetGalleryImagesByPropertyIdAsync(int propertyId, bool activeOnly = false, CancellationToken cancellationToken = default);
        Task<PropertyGalleryImage> SaveGalleryImageAsync(PropertyGalleryImage image, CancellationToken cancellationToken = default);
        Task<PropertyGalleryImage?> DeleteGalleryImageWithOrderShiftAsync(int id, CancellationToken cancellationToken = default);
        Task UpdateGalleryDisplayOrdersAsync(int propertyId, List<int> orderedIds, CancellationToken cancellationToken = default);
    }
}
