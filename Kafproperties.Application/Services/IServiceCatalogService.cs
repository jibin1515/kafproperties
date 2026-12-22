using Kafproperties.Application.DTOs;
using Kafproperties.Domain.Entities;

namespace Kafproperties.Application.Services
{
    public interface IServiceCatalogService
    {
        Task<ServiceAdminIndexDto> GetAdminIndexAsync(CancellationToken cancellationToken = default);
        Task<ServicePublicIndexDto> GetPublicListAsync(bool isArabic, CancellationToken cancellationToken = default);
        Task<ServicePublicDetailsDto?> GetPublicDetailsBySlugAsync(string pageUrl, bool isArabic, CancellationToken cancellationToken = default);
        Task<Service?> GetPublicServiceByIdAsync(int id, CancellationToken cancellationToken = default);
        Task<Service?> GetFirstActiveServiceAsync(CancellationToken cancellationToken = default);
        Task<List<ServiceNavItemDto>> GetMenuServicesAsync(CancellationToken cancellationToken = default);
        Task<Service?> GetByIdAsync(int id, bool includeFeatures = false, CancellationToken cancellationToken = default);
        Task<bool> IsPageUrlTakenAsync(string pageUrl, int? excludeServiceId = null, CancellationToken cancellationToken = default);
        Task<Service> SaveServiceAsync(Service entity, CancellationToken cancellationToken = default);
        Task<Service?> DeleteServiceAsync(int id, CancellationToken cancellationToken = default);
        Task UpdateServiceOrdersAsync(List<int> orderedIds, CancellationToken cancellationToken = default);

        Task<List<ServiceFeature>> GetFeaturesAsync(int serviceId, CancellationToken cancellationToken = default);
        Task<ServiceFeature?> GetFeatureByIdAsync(int id, CancellationToken cancellationToken = default);
        Task<ServiceFeature> SaveFeatureAsync(ServiceFeature feature, CancellationToken cancellationToken = default);
        Task<ServiceFeature?> DeleteFeatureAsync(int id, CancellationToken cancellationToken = default);
        Task UpdateFeatureOrdersAsync(int serviceId, List<int> orderedIds, CancellationToken cancellationToken = default);
    }
}
