using Kafproperties.Domain.Entities;

namespace Kafproperties.Application.Interfaces
{
    public interface IHomepageRepository : ICmsRepository
    {
        Task<List<HomeSectionSetting>> GetSectionSettingsAsync(CancellationToken cancellationToken = default);
        Task SetSectionActiveAsync(string sectionKey, string sectionName, int displayOrder, bool isActive, CancellationToken cancellationToken = default);
        Task EnsureSectionSettingExistsAsync(string sectionKey, string sectionName, int displayOrder, CancellationToken cancellationToken = default);

        Task<List<Service>> GetActiveServicesListAsync(CancellationToken cancellationToken = default);
        Task<List<Property>> GetHomePropertiesListAsync(CancellationToken cancellationToken = default);
        Task<List<NewsArticle>> GetHomeNewsListAsync(CancellationToken cancellationToken = default);
        Task<List<SocialMediaLink>> GetActiveSocialLinksAsync(CancellationToken cancellationToken = default);
    }
}
