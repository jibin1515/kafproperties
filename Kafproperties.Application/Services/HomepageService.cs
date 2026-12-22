using Kafproperties.Application.Common;
using Kafproperties.Application.DTOs;
using Kafproperties.Application.Interfaces;
using Kafproperties.Domain.Entities;
using Kafproperties.Domain.Entities.Common;

namespace Kafproperties.Application.Services
{
    public class HomepageService : IHomepageService
    {
        private readonly IHomepageRepository _repository;

        public HomepageService(IHomepageRepository repository)
        {
            _repository = repository;
        }

        public async Task<HomeAdminDashboardDto> GetAdminDashboardAsync(CancellationToken cancellationToken = default)
        {
            var settings = await _repository.GetSectionSettingsAsync(cancellationToken);
            var heroSetting = await _repository.GetSingleAsync<HomeHeroSetting>(cancellationToken);
            var intro = await _repository.GetSingleAsync<HomeIntro>(cancellationToken);
            var serviceSection = await _repository.GetSingleAsync<HomeService>(cancellationToken);
            var propertySection = await _repository.GetSingleAsync<HomeProperty>(cancellationToken);
            var newsSection = await _repository.GetSingleAsync<HomeNews>(cancellationToken);
            var contactSetting = await _repository.GetSingleAsync<ContactSetting>(cancellationToken);

            var activeStates = BuildSectionStateMap(settings, new Dictionary<string, bool?>
            {
                [HomepageSections.Intro] = intro?.IsActive,
                [HomepageSections.Services] = serviceSection?.IsActive,
                [HomepageSections.Properties] = propertySection?.IsActive,
                [HomepageSections.News] = newsSection?.IsActive,
                [HomepageSections.Contact] = contactSetting?.IsActive
            });

            return new HomeAdminDashboardDto
            {
                SectionActiveStates = activeStates,
                HeroSetting = heroSetting,
                Banners = await _repository.GetOrderedListAsync<HomeBanner>(false, cancellationToken),
                Intro = intro,
                ServiceSection = serviceSection,
                PropertySection = propertySection,
                NewsSection = newsSection,
                ContactSetting = contactSetting,
                ActiveServicesCount = (await _repository.GetActiveServicesListAsync(cancellationToken)).Count,
                ActivePropertiesCount = (await _repository.GetHomePropertiesListAsync(cancellationToken)).Count,
                ActiveNewsCount = (await _repository.GetHomeNewsListAsync(cancellationToken)).Count
            };
        }

        public async Task<HomePublicPageDto> GetPublicHomepageAsync(bool isArabic, CancellationToken cancellationToken = default)
        {
            var settings = await _repository.GetSectionSettingsAsync(cancellationToken);
            var heroSetting = await _repository.GetSingleAsync<HomeHeroSetting>(cancellationToken);
            var intro = await _repository.GetSingleAsync<HomeIntro>(cancellationToken);
            var serviceSection = await _repository.GetSingleAsync<HomeService>(cancellationToken);
            var propertySection = await _repository.GetSingleAsync<HomeProperty>(cancellationToken);
            var newsSection = await _repository.GetSingleAsync<HomeNews>(cancellationToken);
            var contactSetting = await _repository.GetSingleAsync<ContactSetting>(cancellationToken);

            var visibility = BuildSectionStateMap(settings, new Dictionary<string, bool?>
            {
                [HomepageSections.Intro] = intro?.IsActive,
                [HomepageSections.Services] = serviceSection?.IsActive,
                [HomepageSections.Properties] = propertySection?.IsActive,
                [HomepageSections.News] = newsSection?.IsActive,
                [HomepageSections.Contact] = contactSetting?.IsActive
            });

            var banners = visibility[HomepageSections.Banner]
                ? await _repository.GetOrderedListAsync<HomeBanner>(true, cancellationToken)
                : [];

            var properties = visibility[HomepageSections.Properties]
                ? await _repository.GetHomePropertiesListAsync(cancellationToken)
                : [];

            var newsArticles = visibility[HomepageSections.News]
                ? await _repository.GetHomeNewsListAsync(cancellationToken)
                : [];

            var socialLinks = visibility[HomepageSections.Contact]
                ? await _repository.GetActiveSocialLinksAsync(cancellationToken)
                : [];

            return new HomePublicPageDto
            {
                IsArabic = isArabic,
                SectionVisibility = visibility,
                HeroSetting = visibility[HomepageSections.Banner] ? heroSetting : null,
                Banners = banners,
                Intro = visibility[HomepageSections.Intro] ? intro : null,
                ServiceSection = visibility[HomepageSections.Services] ? serviceSection : null,
                PropertySection = visibility[HomepageSections.Properties] ? propertySection : null,
                Properties = properties,
                NewsSection = visibility[HomepageSections.News] ? newsSection : null,
                NewsArticles = newsArticles,
                ContactSetting = visibility[HomepageSections.Contact] ? contactSetting : null,
                SocialLinks = socialLinks
            };
        }

        public async Task ToggleSectionAsync(string sectionKey, bool isActive, CancellationToken cancellationToken = default)
        {
            if (!HomepageSections.TryGetMetadata(sectionKey, out var meta))
            {
                throw new ArgumentException($"Unknown homepage section key: {sectionKey}", nameof(sectionKey));
            }

            await _repository.SetSectionActiveAsync(meta.Key, meta.Name, meta.Order, isActive, cancellationToken);

            switch (meta.Key)
            {
                case HomepageSections.Intro:
                    await SyncSingleEntityActiveAsync<HomeIntro>(isActive, cancellationToken);
                    break;
                case HomepageSections.Services:
                    await SyncSingleEntityActiveAsync<HomeService>(isActive, cancellationToken);
                    break;
                case HomepageSections.Properties:
                    await SyncSingleEntityActiveAsync<HomeProperty>(isActive, cancellationToken);
                    break;
                case HomepageSections.News:
                    await SyncSingleEntityActiveAsync<HomeNews>(isActive, cancellationToken);
                    break;
                case HomepageSections.Contact:
                    await SyncSingleEntityActiveAsync<ContactSetting>(isActive, cancellationToken);
                    break;
            }
        }

        public async Task SaveHeroSettingAsync(HomeHeroSetting entity, CancellationToken cancellationToken = default)
        {
            await _repository.UpsertSingleAsync(entity, cancellationToken);
            if (HomepageSections.TryGetMetadata(HomepageSections.Banner, out var meta))
            {
                await _repository.EnsureSectionSettingExistsAsync(meta.Key, meta.Name, meta.Order, cancellationToken);
            }
        }

        public Task SaveIntroAsync(HomeIntro entity, CancellationToken cancellationToken = default) =>
            SaveSingleWithSectionAsync(entity, HomepageSections.Intro, cancellationToken);

        public Task SaveServiceSectionAsync(HomeService entity, CancellationToken cancellationToken = default) =>
            SaveSingleWithSectionAsync(entity, HomepageSections.Services, cancellationToken);

        public Task SavePropertySectionAsync(HomeProperty entity, CancellationToken cancellationToken = default) =>
            SaveSingleWithSectionAsync(entity, HomepageSections.Properties, cancellationToken);

        public Task SaveNewsSectionAsync(HomeNews entity, CancellationToken cancellationToken = default) =>
            SaveSingleWithSectionAsync(entity, HomepageSections.News, cancellationToken);

        public Task<T?> GetSingleSectionAsync<T>(CancellationToken cancellationToken = default) where T : BaseEntity =>
            _repository.GetSingleAsync<T>(cancellationToken);

        public Task<List<T>> GetOrderedItemsAsync<T>(CancellationToken cancellationToken = default) where T : BaseEntity, IOrderedEntity =>
            _repository.GetOrderedListAsync<T>(false, cancellationToken);

        public Task<T?> GetOrderedItemByIdAsync<T>(int id, CancellationToken cancellationToken = default) where T : BaseEntity, IOrderedEntity =>
            _repository.GetByIdAsync<T>(id, cancellationToken);

        public async Task<T> SaveOrderedItemAsync<T>(T entity, string sectionKey, CancellationToken cancellationToken = default) where T : BaseEntity, IOrderedEntity
        {
            if (HomepageSections.TryGetMetadata(sectionKey, out var meta))
            {
                await _repository.EnsureSectionSettingExistsAsync(meta.Key, meta.Name, meta.Order, cancellationToken);
            }

            return await _repository.SaveOrderedAsync(entity, cancellationToken);
        }

        public Task<T?> DeleteOrderedItemAsync<T>(int id, CancellationToken cancellationToken = default) where T : BaseEntity, IOrderedEntity =>
            _repository.DeleteWithOrderShiftAsync<T>(id, cancellationToken);

        public Task UpdateDisplayOrdersAsync<T>(List<int> orderedIds, CancellationToken cancellationToken = default) where T : BaseEntity, IOrderedEntity =>
            _repository.UpdateDisplayOrdersAsync<T>(orderedIds, cancellationToken);

        private async Task SaveSingleWithSectionAsync<T>(T entity, string sectionKey, CancellationToken cancellationToken) where T : BaseEntity
        {
            await _repository.UpsertSingleAsync(entity, cancellationToken);
            if (HomepageSections.TryGetMetadata(sectionKey, out var meta))
            {
                await _repository.SetSectionActiveAsync(meta.Key, meta.Name, meta.Order, entity.IsActive, cancellationToken);
            }
        }

        private async Task SyncSingleEntityActiveAsync<T>(bool isActive, CancellationToken cancellationToken) where T : BaseEntity
        {
            var existing = await _repository.GetSingleAsync<T>(cancellationToken);
            if (existing is not null)
            {
                await _repository.ToggleActiveAsync<T>(existing.Id, isActive, cancellationToken);
            }
        }

        private static Dictionary<string, bool> BuildSectionStateMap(
            List<HomeSectionSetting> settings,
            Dictionary<string, bool?> singleEntityStates)
        {
            var map = new Dictionary<string, bool>(StringComparer.OrdinalIgnoreCase);
            var settingsLookup = settings.ToDictionary(s => s.SectionKey, s => s.IsActive, StringComparer.OrdinalIgnoreCase);

            foreach (var section in HomepageSections.All)
            {
                if (settingsLookup.TryGetValue(section.Key, out var configuredActive))
                {
                    map[section.Key] = configuredActive;
                }
                else if (singleEntityStates.TryGetValue(section.Key, out var entityActive) && entityActive.HasValue)
                {
                    map[section.Key] = entityActive.Value;
                }
                else
                {
                    map[section.Key] = true;
                }
            }

            return map;
        }
    }
}
