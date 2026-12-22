using Kafproperties.Domain.Entities;

namespace Kafproperties.Application.Interfaces
{
    public interface IServiceRepository : ICmsRepository
    {
        Task<List<Service>> GetServicesWithFeaturesAsync(bool activeOnly = false, CancellationToken cancellationToken = default);
        Task<Service?> GetServiceByIdAsync(int id, bool includeFeatures = false, CancellationToken cancellationToken = default);
        Task<Service?> GetServiceBySlugAsync(string pageUrl, bool activeOnly = true, bool includeFeatures = true, CancellationToken cancellationToken = default);
        Task<Service?> GetFirstActiveServiceAsync(CancellationToken cancellationToken = default);
        Task<bool> IsPageUrlTakenAsync(string pageUrl, int? excludeServiceId = null, CancellationToken cancellationToken = default);

        Task<List<ServiceFeature>> GetFeaturesByServiceIdAsync(int serviceId, bool activeOnly = false, CancellationToken cancellationToken = default);
        Task<ServiceFeature> SaveFeatureAsync(ServiceFeature feature, CancellationToken cancellationToken = default);
        Task<ServiceFeature?> DeleteFeatureWithOrderShiftAsync(int id, CancellationToken cancellationToken = default);
        Task UpdateFeatureDisplayOrdersAsync(int serviceId, List<int> orderedIds, CancellationToken cancellationToken = default);
    }
}
