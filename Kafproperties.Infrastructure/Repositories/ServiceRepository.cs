using Kafproperties.Application.Interfaces;
using Kafproperties.Domain.Entities;
using Kafproperties.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Kafproperties.Infrastructure.Repositories
{
    public class ServiceRepository : EfCmsRepository, IServiceRepository
    {
        public ServiceRepository(KafpropertiesDbContext context) : base(context)
        {
        }

        public Task<List<Service>> GetServicesWithFeaturesAsync(bool activeOnly = false, CancellationToken cancellationToken = default)
        {
            var query = Context.Services.AsNoTracking().Include(s => s.Features).AsQueryable();
            if (activeOnly) query = query.Where(s => s.IsActive);
            return query.OrderBy(s => s.DisplayOrder).ThenBy(s => s.Id).ToListAsync(cancellationToken);
        }

        public Task<Service?> GetServiceByIdAsync(int id, bool includeFeatures = false, CancellationToken cancellationToken = default)
        {
            var query = Context.Services.AsNoTracking().AsQueryable();
            if (includeFeatures) query = query.Include(s => s.Features.OrderBy(f => f.DisplayOrder).ThenBy(f => f.Id));
            return query.FirstOrDefaultAsync(s => s.Id == id, cancellationToken);
        }

        public Task<Service?> GetServiceBySlugAsync(string pageUrl, bool activeOnly = true, bool includeFeatures = true, CancellationToken cancellationToken = default)
        {
            var normalized = (pageUrl ?? string.Empty).Trim().Trim('/').ToLowerInvariant();
            var query = Context.Services.AsNoTracking().Where(s => s.PageUrl == normalized);
            if (activeOnly) query = query.Where(s => s.IsActive);
            if (includeFeatures) query = query.Include(s => s.Features.OrderBy(f => f.DisplayOrder).ThenBy(f => f.Id));
            return query.FirstOrDefaultAsync(cancellationToken);
        }

        public Task<bool> IsPageUrlTakenAsync(string pageUrl, int? excludeServiceId = null, CancellationToken cancellationToken = default)
        {
            var normalized = (pageUrl ?? string.Empty).Trim().Trim('/').ToLowerInvariant();
            return Context.Services.AnyAsync(
                s => s.PageUrl == normalized && (!excludeServiceId.HasValue || s.Id != excludeServiceId.Value),
                cancellationToken);
        }

        public Task<Service?> GetFirstActiveServiceAsync(CancellationToken cancellationToken = default) =>
            Context.Services.AsNoTracking().Where(s => s.IsActive).OrderBy(s => s.DisplayOrder).ThenBy(s => s.Id).FirstOrDefaultAsync(cancellationToken);

        public Task<List<ServiceFeature>> GetFeaturesByServiceIdAsync(int serviceId, bool activeOnly = false, CancellationToken cancellationToken = default)
        {
            var query = Context.ServiceFeatures.AsNoTracking().Where(f => f.ServiceId == serviceId);
            if (activeOnly) query = query.Where(f => f.IsActive);
            return query.OrderBy(f => f.DisplayOrder).ThenBy(f => f.Id).ToListAsync(cancellationToken);
        }

        public Task<ServiceFeature> SaveFeatureAsync(ServiceFeature feature, CancellationToken cancellationToken = default) =>
            SaveScopedOrderedAsync(feature, f => f.ServiceId == feature.ServiceId, (cur, old) => cur.ServiceId = old.ServiceId, cancellationToken);

        public Task<ServiceFeature?> DeleteFeatureWithOrderShiftAsync(int featureId, CancellationToken cancellationToken = default) =>
            DeleteScopedWithOrderShiftAsync<ServiceFeature>(featureId, e => x => x.ServiceId == e.ServiceId, cancellationToken);

        public Task UpdateFeatureDisplayOrdersAsync(int serviceId, List<int> orderedIds, CancellationToken cancellationToken = default) =>
            UpdateScopedDisplayOrdersAsync<ServiceFeature>(x => x.ServiceId == serviceId, orderedIds, cancellationToken);
    }
}
