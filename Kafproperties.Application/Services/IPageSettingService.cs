using Kafproperties.Domain.Entities;

namespace Kafproperties.Application.Services
{
    public interface IPageSettingService
    {
        Task<List<PageSetting>> GetAllAsync(CancellationToken cancellationToken = default);
        Task<List<PageSetting>> GetFooterPagesAsync(CancellationToken cancellationToken = default);
        Task<PageSetting?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
        Task<PageSetting?> GetBySlugAsync(string pageSlug, bool activeOnly = false, CancellationToken cancellationToken = default);
        Task<PageSetting> SaveAsync(PageSetting entity, CancellationToken cancellationToken = default);
        Task<PageSetting?> DeleteAsync(int id, CancellationToken cancellationToken = default);
        Task UpdateDisplayOrdersAsync(List<int> orderedIds, CancellationToken cancellationToken = default);
        Task<int> SyncStandardPagesAsync(CancellationToken cancellationToken = default);
    }
}
