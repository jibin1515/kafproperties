using Kafproperties.Application.Interfaces;
using Kafproperties.Domain.Entities;
using Kafproperties.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Kafproperties.Infrastructure.Repositories
{
    public class HomepageRepository : EfCmsRepository, IHomepageRepository
    {
        public HomepageRepository(KafpropertiesDbContext context) : base(context)
        {
        }

        public Task<List<HomeSectionSetting>> GetSectionSettingsAsync(CancellationToken cancellationToken = default) =>
            Context.HomeSectionSettings
                .AsNoTracking()
                .OrderBy(x => x.DisplayOrder)
                .ToListAsync(cancellationToken);

        public async Task SetSectionActiveAsync(string sectionKey, string sectionName, int displayOrder, bool isActive, CancellationToken cancellationToken = default)
        {
            var setting = await Context.HomeSectionSettings
                .FirstOrDefaultAsync(x => x.SectionKey == sectionKey, cancellationToken);

            if (setting is null)
            {
                Context.HomeSectionSettings.Add(new HomeSectionSetting
                {
                    SectionKey = sectionKey,
                    SectionName = sectionName,
                    DisplayOrder = displayOrder,
                    IsActive = isActive
                });
            }
            else
            {
                setting.SectionName = sectionName;
                setting.DisplayOrder = displayOrder;
                setting.IsActive = isActive;
            }

            await Context.SaveChangesAsync(cancellationToken);
        }

        public async Task EnsureSectionSettingExistsAsync(string sectionKey, string sectionName, int displayOrder, CancellationToken cancellationToken = default)
        {
            var exists = await Context.HomeSectionSettings.AnyAsync(x => x.SectionKey == sectionKey, cancellationToken);
            if (!exists)
            {
                Context.HomeSectionSettings.Add(new HomeSectionSetting
                {
                    SectionKey = sectionKey,
                    SectionName = sectionName,
                    DisplayOrder = displayOrder,
                    IsActive = true
                });
                await Context.SaveChangesAsync(cancellationToken);
            }
        }

        public Task<List<Service>> GetActiveServicesListAsync(CancellationToken cancellationToken = default) =>
            Context.Services
                .AsNoTracking()
                .Where(x => x.IsActive && x.ShowOnHome)
                .OrderBy(x => x.DisplayOrder)
                .ThenBy(x => x.Id)
                .ToListAsync(cancellationToken);

        public Task<List<Property>> GetHomePropertiesListAsync(CancellationToken cancellationToken = default) =>
            Context.Properties
                .AsNoTracking()
                .Include(x => x.PropertyCategory)
                .Where(x => x.IsActive && x.ShowOnHome)
                .OrderBy(x => x.DisplayOrder)
                .ThenBy(x => x.Id)
                .ToListAsync(cancellationToken);

        public Task<List<NewsArticle>> GetHomeNewsListAsync(CancellationToken cancellationToken = default) =>
            Context.NewsArticles
                .AsNoTracking()
                .Where(x => x.IsActive && x.ShowOnHome && x.ArticleType == "News")
                .OrderBy(x => x.DisplayOrder)
                .ThenByDescending(x => x.PublishedDate)
                .ToListAsync(cancellationToken);

        public Task<List<SocialMediaLink>> GetActiveSocialLinksAsync(CancellationToken cancellationToken = default) =>
            Context.SocialMediaLinks
                .AsNoTracking()
                .Where(x => x.IsActive)
                .OrderBy(x => x.DisplayOrder)
                .ThenBy(x => x.Id)
                .ToListAsync(cancellationToken);
    }
}
