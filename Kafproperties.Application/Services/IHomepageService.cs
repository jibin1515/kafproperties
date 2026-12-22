using Kafproperties.Application.DTOs;
using Kafproperties.Domain.Entities;
using Kafproperties.Domain.Entities.Common;

namespace Kafproperties.Application.Services
{
    public interface IHomepageService
    {
        Task<HomeAdminDashboardDto> GetAdminDashboardAsync(CancellationToken cancellationToken = default);
        Task<HomePublicPageDto> GetPublicHomepageAsync(bool isArabic, CancellationToken cancellationToken = default);
        Task ToggleSectionAsync(string sectionKey, bool isActive, CancellationToken cancellationToken = default);

        Task SaveHeroSettingAsync(HomeHeroSetting entity, CancellationToken cancellationToken = default);
        Task SaveIntroAsync(HomeIntro entity, CancellationToken cancellationToken = default);
        Task SaveServiceSectionAsync(HomeService entity, CancellationToken cancellationToken = default);
        Task SavePropertySectionAsync(HomeProperty entity, CancellationToken cancellationToken = default);
        Task SaveNewsSectionAsync(HomeNews entity, CancellationToken cancellationToken = default);

        Task<T?> GetSingleSectionAsync<T>(CancellationToken cancellationToken = default) where T : BaseEntity;
        Task<List<T>> GetOrderedItemsAsync<T>(CancellationToken cancellationToken = default) where T : BaseEntity, IOrderedEntity;
        Task<T?> GetOrderedItemByIdAsync<T>(int id, CancellationToken cancellationToken = default) where T : BaseEntity, IOrderedEntity;
        Task<T> SaveOrderedItemAsync<T>(T entity, string sectionKey, CancellationToken cancellationToken = default) where T : BaseEntity, IOrderedEntity;
        Task<T?> DeleteOrderedItemAsync<T>(int id, CancellationToken cancellationToken = default) where T : BaseEntity, IOrderedEntity;
        Task UpdateDisplayOrdersAsync<T>(List<int> orderedIds, CancellationToken cancellationToken = default) where T : BaseEntity, IOrderedEntity;
    }
}
