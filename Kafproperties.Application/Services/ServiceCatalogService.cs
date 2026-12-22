using Kafproperties.Application.Common;
using Kafproperties.Application.DTOs;
using Kafproperties.Application.Interfaces;
using Kafproperties.Domain.Entities;

namespace Kafproperties.Application.Services
{
    public class ServiceCatalogService : IServiceCatalogService
    {
        private readonly IServiceRepository _repository;

        public ServiceCatalogService(IServiceRepository repository)
        {
            _repository = repository;
        }

        public async Task<ServiceAdminIndexDto> GetAdminIndexAsync(CancellationToken cancellationToken = default) =>
            new()
            {
                Services = await _repository.GetServicesWithFeaturesAsync(activeOnly: false, cancellationToken),
                ServicesPageSetting = await _repository.GetPageBySlugAsync("services", activeOnly: false, cancellationToken)
            };

        public async Task<ServicePublicIndexDto> GetPublicListAsync(bool isArabic, CancellationToken cancellationToken = default) =>
            new()
            {
                IsArabic = isArabic,
                PageBanner = await _repository.GetPageBySlugAsync("services", activeOnly: true, cancellationToken),
                Services = await _repository.GetOrderedListAsync<Service>(activeOnly: true, cancellationToken)
            };

        public async Task<ServicePublicDetailsDto?> GetPublicDetailsBySlugAsync(string pageUrl, bool isArabic, CancellationToken cancellationToken = default)
        {
            var normalized = SlugHelper.Normalize(pageUrl);
            if (string.IsNullOrEmpty(normalized)) return null;

            var service = await _repository.GetServiceBySlugAsync(normalized, activeOnly: true, includeFeatures: true, cancellationToken);
            if (service is null) return null;

            return new ServicePublicDetailsDto
            {
                IsArabic = isArabic,
                ServicesPageBanner = await _repository.GetPageBySlugAsync("services", activeOnly: true, cancellationToken),
                Service = service,
                Features = service.Features.Where(f => f.IsActive).OrderBy(f => f.DisplayOrder).ThenBy(f => f.Id).ToList()
            };
        }

        public async Task<Service?> GetPublicServiceByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            var service = await _repository.GetByIdAsync<Service>(id, cancellationToken);
            return service is not null && service.IsActive ? service : null;
        }

        public Task<Service?> GetFirstActiveServiceAsync(CancellationToken cancellationToken = default) =>
            _repository.GetFirstActiveServiceAsync(cancellationToken);

        public async Task<List<ServiceNavItemDto>> GetMenuServicesAsync(CancellationToken cancellationToken = default)
        {
            var services = await _repository.GetOrderedListAsync<Service>(activeOnly: true, cancellationToken);
            return services
                .Where(s => !string.IsNullOrWhiteSpace(s.PageUrl))
                .Select(s => new ServiceNavItemDto { Title = s.Title, TitleAr = s.TitleAr, PageUrl = s.PageUrl })
                .ToList();
        }

        public Task<Service?> GetByIdAsync(int id, bool includeFeatures = false, CancellationToken cancellationToken = default) =>
            _repository.GetServiceByIdAsync(id, includeFeatures, cancellationToken);

        public Task<bool> IsPageUrlTakenAsync(string pageUrl, int? excludeServiceId = null, CancellationToken cancellationToken = default) =>
            _repository.IsPageUrlTakenAsync(SlugHelper.Normalize(pageUrl), excludeServiceId, cancellationToken);

        public Task<Service> SaveServiceAsync(Service entity, CancellationToken cancellationToken = default)
        {
            entity.PageUrl = SlugHelper.Normalize(entity.PageUrl);
            return _repository.SaveOrderedAsync(entity, cancellationToken);
        }

        public Task<Service?> DeleteServiceAsync(int id, CancellationToken cancellationToken = default) =>
            _repository.DeleteWithOrderShiftAsync<Service>(id, cancellationToken);

        public Task UpdateServiceOrdersAsync(List<int> orderedIds, CancellationToken cancellationToken = default) =>
            _repository.UpdateDisplayOrdersAsync<Service>(orderedIds, cancellationToken);

        public Task<List<ServiceFeature>> GetFeaturesAsync(int serviceId, CancellationToken cancellationToken = default) =>
            _repository.GetFeaturesByServiceIdAsync(serviceId, activeOnly: false, cancellationToken);

        public Task<ServiceFeature?> GetFeatureByIdAsync(int id, CancellationToken cancellationToken = default) =>
            _repository.GetByIdAsync<ServiceFeature>(id, cancellationToken);

        public Task<ServiceFeature> SaveFeatureAsync(ServiceFeature feature, CancellationToken cancellationToken = default) =>
            _repository.SaveFeatureAsync(feature, cancellationToken);

        public Task<ServiceFeature?> DeleteFeatureAsync(int id, CancellationToken cancellationToken = default) =>
            _repository.DeleteFeatureWithOrderShiftAsync(id, cancellationToken);

        public Task UpdateFeatureOrdersAsync(int serviceId, List<int> orderedIds, CancellationToken cancellationToken = default) =>
            _repository.UpdateFeatureDisplayOrdersAsync(serviceId, orderedIds, cancellationToken);
    }
}
