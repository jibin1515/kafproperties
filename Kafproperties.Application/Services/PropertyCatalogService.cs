using Kafproperties.Application.Common;
using Kafproperties.Application.DTOs;
using Kafproperties.Application.Interfaces;
using Kafproperties.Domain.Entities;

namespace Kafproperties.Application.Services
{
    public class PropertyCatalogService : IPropertyCatalogService
    {
        private readonly IPropertyRepository _repository;

        public PropertyCatalogService(IPropertyRepository repository)
        {
            _repository = repository;
        }

        public async Task<PropertyAdminIndexDto> GetAdminIndexAsync(CancellationToken cancellationToken = default) =>
            new()
            {
                Categories = await _repository.GetOrderedListAsync<PropertyCategory>(activeOnly: false, cancellationToken),
                Properties = await _repository.GetPropertiesWithDetailsAsync(activeOnly: false, cancellationToken),
                PropertiesPageSetting = await _repository.GetPageBySlugAsync("properties", activeOnly: false, cancellationToken)
            };

        public async Task<PropertyPublicIndexDto> GetPublicListAsync(bool isArabic, CancellationToken cancellationToken = default) =>
            new()
            {
                IsArabic = isArabic,
                PageBanner = await _repository.GetPageBySlugAsync("properties", activeOnly: true, cancellationToken),
                Categories = await _repository.GetOrderedListAsync<PropertyCategory>(activeOnly: true, cancellationToken),
                Properties = await _repository.GetPropertiesWithDetailsAsync(activeOnly: true, cancellationToken)
            };

        public async Task<PropertyPublicDetailsDto?> GetPublicDetailsBySlugAsync(string pageUrl, bool isArabic, CancellationToken cancellationToken = default)
        {
            var normalized = SlugHelper.Normalize(pageUrl);
            if (string.IsNullOrEmpty(normalized)) return null;

            var property = await _repository.GetPropertyBySlugAsync(normalized, activeOnly: true, includeGallery: true, cancellationToken);
            if (property is null) return null;

            return new PropertyPublicDetailsDto
            {
                IsArabic = isArabic,
                PropertiesPageBanner = await _repository.GetPageBySlugAsync("properties", activeOnly: true, cancellationToken),
                Property = property,
                GalleryImages = property.GalleryImages.Where(g => g.IsActive).OrderBy(g => g.DisplayOrder).ThenBy(g => g.Id).ToList()
            };
        }

        public async Task<Property?> GetPublicPropertyByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            var property = await _repository.GetPropertyByIdAsync(id, includeGallery: false, cancellationToken);
            return property is not null && property.IsActive ? property : null;
        }

        public Task<Property?> GetFirstActivePropertyAsync(CancellationToken cancellationToken = default) =>
            _repository.GetFirstActivePropertyAsync(cancellationToken);

        public Task<Property?> GetPropertyByIdAsync(int id, bool includeGallery = false, CancellationToken cancellationToken = default) =>
            _repository.GetPropertyByIdAsync(id, includeGallery, cancellationToken);

        public Task<bool> IsPropertyPageUrlTakenAsync(string pageUrl, int? excludePropertyId = null, CancellationToken cancellationToken = default) =>
            _repository.IsPropertyPageUrlTakenAsync(SlugHelper.Normalize(pageUrl), excludePropertyId, cancellationToken);

        public Task<Property> SavePropertyAsync(Property property, CancellationToken cancellationToken = default)
        {
            property.PageUrl = SlugHelper.Normalize(property.PageUrl);
            return _repository.SaveOrderedAsync(property, cancellationToken);
        }

        public Task<Property?> DeletePropertyAsync(int id, CancellationToken cancellationToken = default) =>
            _repository.DeleteWithOrderShiftAsync<Property>(id, cancellationToken);

        public Task UpdatePropertyOrdersAsync(List<int> orderedIds, CancellationToken cancellationToken = default) =>
            _repository.UpdateDisplayOrdersAsync<Property>(orderedIds, cancellationToken);

        public Task<List<PropertyCategory>> GetCategoriesAsync(bool activeOnly = false, CancellationToken cancellationToken = default) =>
            _repository.GetOrderedListAsync<PropertyCategory>(activeOnly, cancellationToken);

        public Task<PropertyCategory?> GetCategoryByIdAsync(int id, CancellationToken cancellationToken = default) =>
            _repository.GetByIdAsync<PropertyCategory>(id, cancellationToken);

        public Task<bool> IsCategorySlugTakenAsync(string slug, int? excludeCategoryId = null, CancellationToken cancellationToken = default) =>
            _repository.IsCategorySlugTakenAsync(SlugHelper.Normalize(slug), excludeCategoryId, cancellationToken);

        public Task<PropertyCategory> SaveCategoryAsync(PropertyCategory category, CancellationToken cancellationToken = default)
        {
            category.Slug = SlugHelper.Normalize(category.Slug);
            return _repository.SaveOrderedAsync(category, cancellationToken);
        }

        public Task<PropertyCategory?> DeleteCategoryAsync(int id, CancellationToken cancellationToken = default) =>
            _repository.DeleteWithOrderShiftAsync<PropertyCategory>(id, cancellationToken);

        public Task UpdateCategoryOrdersAsync(List<int> orderedIds, CancellationToken cancellationToken = default) =>
            _repository.UpdateDisplayOrdersAsync<PropertyCategory>(orderedIds, cancellationToken);

        public Task<List<PropertyGalleryImage>> GetGalleryImagesAsync(int propertyId, CancellationToken cancellationToken = default) =>
            _repository.GetGalleryImagesByPropertyIdAsync(propertyId, activeOnly: false, cancellationToken);

        public Task<PropertyGalleryImage?> GetGalleryImageByIdAsync(int id, CancellationToken cancellationToken = default) =>
            _repository.GetByIdAsync<PropertyGalleryImage>(id, cancellationToken);

        public Task<PropertyGalleryImage> SaveGalleryImageAsync(PropertyGalleryImage image, CancellationToken cancellationToken = default) =>
            _repository.SaveGalleryImageAsync(image, cancellationToken);

        public Task<PropertyGalleryImage?> DeleteGalleryImageAsync(int id, CancellationToken cancellationToken = default) =>
            _repository.DeleteGalleryImageWithOrderShiftAsync(id, cancellationToken);

        public Task UpdateGalleryImageOrdersAsync(int propertyId, List<int> orderedIds, CancellationToken cancellationToken = default) =>
            _repository.UpdateGalleryDisplayOrdersAsync(propertyId, orderedIds, cancellationToken);
    }
}
