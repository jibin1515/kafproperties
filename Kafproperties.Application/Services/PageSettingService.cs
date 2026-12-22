using Kafproperties.Application.Common;
using Kafproperties.Application.Interfaces;
using Kafproperties.Domain.Entities;

namespace Kafproperties.Application.Services
{
    public class PageSettingService : IPageSettingService
    {
        private readonly ICmsRepository _repository;

        public PageSettingService(ICmsRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<PageSetting>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            var pages = await _repository.GetOrderedListAsync<PageSetting>(activeOnly: false, cancellationToken);
            return OrderPages(pages);
        }

        public async Task<List<PageSetting>> GetFooterPagesAsync(CancellationToken cancellationToken = default)
        {
            var pages = await _repository.GetOrderedListAsync<PageSetting>(activeOnly: true, cancellationToken);
            return OrderPages(pages.Where(p => p.ShowOnFooter));
        }

        private static List<PageSetting> OrderPages(IEnumerable<PageSetting> pages) =>
            pages
                .OrderByDescending(p => p.IsPermanent)
                .ThenBy(p => p.DisplayOrder)
                .ThenBy(p => p.Id)
                .ToList();

        public Task<PageSetting?> GetByIdAsync(int id, CancellationToken cancellationToken = default) =>
            _repository.GetByIdAsync<PageSetting>(id, cancellationToken);

        public Task<PageSetting?> GetBySlugAsync(string pageSlug, bool activeOnly = false, CancellationToken cancellationToken = default)
        {
            var normalized = StandardPages.IsHomeSlug(pageSlug)
                ? StandardPages.HomeSlug
                : StandardPages.NormalizeSlug(pageSlug);

            return _repository.GetPageBySlugAsync(normalized, activeOnly, cancellationToken);
        }

        public async Task<PageSetting> SaveAsync(PageSetting entity, CancellationToken cancellationToken = default)
        {
            var existing = entity.Id > 0
                ? await _repository.GetByIdAsync<PageSetting>(entity.Id, cancellationToken)
                : null;

            var isPermanent = existing?.IsPermanent == true
                || entity.IsPermanent
                || StandardPages.IsHomeSlug(entity.PageSlug);

            entity.IsPermanent = isPermanent;

            if (isPermanent)
            {
                entity.PageSlug = StandardPages.HomeSlug;
                entity.IsActive = true;
                entity.DisplayOrder = 1;
                entity.BannerImagePath = existing?.BannerImagePath;

                if (existing is null)
                {
                    await ShiftExistingPagesForPinnedHomeAsync(cancellationToken);
                }

                return await _repository.SaveEntityAsync(entity, cancellationToken);
            }

            entity.PageSlug = StandardPages.NormalizeSlug(entity.PageSlug);
            return await _repository.SaveOrderedAsync(entity, cancellationToken);
        }

        public async Task<PageSetting?> DeleteAsync(int id, CancellationToken cancellationToken = default)
        {
            var existing = await _repository.GetByIdAsync<PageSetting>(id, cancellationToken);
            if (existing is null || existing.IsPermanent)
            {
                return null;
            }

            return await _repository.DeleteWithOrderShiftAsync<PageSetting>(id, cancellationToken);
        }

        public async Task UpdateDisplayOrdersAsync(List<int> orderedIds, CancellationToken cancellationToken = default)
        {
            if (orderedIds.Count == 0)
            {
                return;
            }

            var allPages = await _repository.GetOrderedListAsync<PageSetting>(activeOnly: false, cancellationToken);
            var finalOrder = allPages.Where(p => p.IsPermanent).Select(p => p.Id).ToList();

            foreach (var id in orderedIds)
            {
                if (!finalOrder.Contains(id))
                {
                    finalOrder.Add(id);
                }
            }

            foreach (var page in allPages)
            {
                if (!finalOrder.Contains(page.Id))
                {
                    finalOrder.Add(page.Id);
                }
            }

            await _repository.UpdateDisplayOrdersAsync<PageSetting>(finalOrder, cancellationToken);
        }

        public async Task<int> SyncStandardPagesAsync(CancellationToken cancellationToken = default)
        {
            var existingPages = await _repository.GetOrderedListAsync<PageSetting>(activeOnly: false, cancellationToken);
            var existingSlugs = existingPages
                .Select(p => StandardPages.IsHomeSlug(p.PageSlug)
                    ? StandardPages.HomeSlug
                    : StandardPages.NormalizeSlug(p.PageSlug))
                .ToHashSet(StringComparer.OrdinalIgnoreCase);

            var addedCount = 0;
            foreach (var def in StandardPages.Definitions)
            {
                if (existingSlugs.Contains(def.Slug))
                {
                    continue;
                }

                await SaveAsync(new PageSetting
                {
                    PageSlug = def.Slug,
                    PageName = def.Name,
                    PageNameAr = def.BannerTitleAr,
                    ShowOnFooter = true,
                    BannerTitle = def.IsPermanent ? null : def.BannerTitle,
                    BannerTitleAr = def.IsPermanent ? null : def.BannerTitleAr,
                    BreadcrumbLabel = def.IsPermanent ? null : def.BannerTitle,
                    BreadcrumbLabelAr = def.IsPermanent ? null : def.BannerTitleAr,
                    MetaTitle = def.DefaultSeoTitle,
                    MetaTitleAr = def.DefaultSeoTitleAr,
                    MetaDescription = def.DefaultSeoDescription,
                    MetaDescriptionAr = def.DefaultSeoDescriptionAr,
                    IsPermanent = def.IsPermanent,
                    IsActive = true
                }, cancellationToken);

                existingSlugs.Add(def.Slug);
                addedCount++;
            }

            return addedCount;
        }

        private async Task ShiftExistingPagesForPinnedHomeAsync(CancellationToken cancellationToken)
        {
            var existingPages = await _repository.GetOrderedListAsync<PageSetting>(activeOnly: false, cancellationToken);
            var nonPermanentIds = existingPages.Where(p => !p.IsPermanent).Select(p => p.Id).ToList();
            if (nonPermanentIds.Count == 0)
            {
                return;
            }

            var ordered = new List<int> { 0 };
            ordered.AddRange(nonPermanentIds);
            await _repository.UpdateDisplayOrdersAsync<PageSetting>(ordered, cancellationToken);
        }
    }
}
