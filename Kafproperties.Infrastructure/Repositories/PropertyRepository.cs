using Kafproperties.Application.Interfaces;
using Kafproperties.Domain.Entities;
using Kafproperties.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Kafproperties.Infrastructure.Repositories
{
    public class PropertyRepository : EfCmsRepository, IPropertyRepository
    {
        public PropertyRepository(KafpropertiesDbContext context) : base(context)
        {
        }

        public Task<List<Property>> GetPropertiesWithDetailsAsync(bool activeOnly = false, CancellationToken cancellationToken = default)
        {
            var query = Context.Properties.AsNoTracking().Include(p => p.PropertyCategory).Include(p => p.GalleryImages).AsQueryable();
            if (activeOnly) query = query.Where(p => p.IsActive);
            return query.OrderBy(p => p.DisplayOrder).ThenBy(p => p.Id).ToListAsync(cancellationToken);
        }

        public Task<Property?> GetPropertyByIdAsync(int id, bool includeGallery = false, CancellationToken cancellationToken = default)
        {
            var query = Context.Properties.AsNoTracking().Include(p => p.PropertyCategory).AsQueryable();
            if (includeGallery) query = query.Include(p => p.GalleryImages.OrderBy(g => g.DisplayOrder).ThenBy(g => g.Id));
            return query.FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
        }

        public Task<Property?> GetPropertyBySlugAsync(string pageUrl, bool activeOnly = true, bool includeGallery = true, CancellationToken cancellationToken = default)
        {
            var normalized = (pageUrl ?? string.Empty).Trim().Trim('/').ToLowerInvariant();
            var query = Context.Properties.AsNoTracking().Include(p => p.PropertyCategory).Where(p => p.PageUrl == normalized);
            if (activeOnly) query = query.Where(p => p.IsActive);
            if (includeGallery) query = query.Include(p => p.GalleryImages.OrderBy(g => g.DisplayOrder).ThenBy(g => g.Id));
            return query.FirstOrDefaultAsync(cancellationToken);
        }

        public Task<bool> IsPropertyPageUrlTakenAsync(string pageUrl, int? excludePropertyId = null, CancellationToken cancellationToken = default)
        {
            var normalized = (pageUrl ?? string.Empty).Trim().Trim('/').ToLowerInvariant();
            return Context.Properties.AnyAsync(
                p => p.PageUrl == normalized && (!excludePropertyId.HasValue || p.Id != excludePropertyId.Value),
                cancellationToken);
        }

        public Task<bool> IsCategorySlugTakenAsync(string slug, int? excludeCategoryId = null, CancellationToken cancellationToken = default)
        {
            var normalized = (slug ?? string.Empty).Trim().Trim('/').ToLowerInvariant();
            return Context.PropertyCategories.AnyAsync(
                c => c.Slug == normalized && (!excludeCategoryId.HasValue || c.Id != excludeCategoryId.Value),
                cancellationToken);
        }

        public Task<Property?> GetFirstActivePropertyAsync(CancellationToken cancellationToken = default) =>
            Context.Properties.AsNoTracking().Include(p => p.PropertyCategory).Where(p => p.IsActive).OrderBy(p => p.DisplayOrder).ThenBy(p => p.Id).FirstOrDefaultAsync(cancellationToken);

        public Task<List<PropertyGalleryImage>> GetGalleryImagesByPropertyIdAsync(int propertyId, bool activeOnly = false, CancellationToken cancellationToken = default)
        {
            var query = Context.PropertyGalleryImages.AsNoTracking().Where(g => g.PropertyId == propertyId);
            if (activeOnly) query = query.Where(g => g.IsActive);
            return query.OrderBy(g => g.DisplayOrder).ThenBy(g => g.Id).ToListAsync(cancellationToken);
        }

        public Task<PropertyGalleryImage> SaveGalleryImageAsync(PropertyGalleryImage image, CancellationToken cancellationToken = default) =>
            SaveScopedOrderedAsync(image, g => g.PropertyId == image.PropertyId, (cur, old) => cur.PropertyId = old.PropertyId, cancellationToken);

        public Task<PropertyGalleryImage?> DeleteGalleryImageWithOrderShiftAsync(int imageId, CancellationToken cancellationToken = default) =>
            DeleteScopedWithOrderShiftAsync<PropertyGalleryImage>(imageId, e => x => x.PropertyId == e.PropertyId, cancellationToken);

        public Task UpdateGalleryDisplayOrdersAsync(int propertyId, List<int> orderedIds, CancellationToken cancellationToken = default) =>
            UpdateScopedDisplayOrdersAsync<PropertyGalleryImage>(x => x.PropertyId == propertyId, orderedIds, cancellationToken);
    }
}
