using Kafproperties.Domain.Entities;

namespace Kafproperties.Application.DTOs
{
    public class HomeAdminDashboardDto
    {
        public Dictionary<string, bool> SectionActiveStates { get; set; } = new(StringComparer.OrdinalIgnoreCase);

        public HomeHeroSetting? HeroSetting { get; set; }
        public List<HomeBanner> Banners { get; set; } = [];
        public HomeIntro? Intro { get; set; }
        public HomeService? ServiceSection { get; set; }
        public HomeProperty? PropertySection { get; set; }
        public HomeNews? NewsSection { get; set; }
        public ContactSetting? ContactSetting { get; set; }

        public int ActiveServicesCount { get; set; }
        public int ActivePropertiesCount { get; set; }
        public int ActiveNewsCount { get; set; }
    }

    public class HomePublicPageDto
    {
        public bool IsArabic { get; set; }
        public Dictionary<string, bool> SectionVisibility { get; set; } = new(StringComparer.OrdinalIgnoreCase);

        public HomeHeroSetting? HeroSetting { get; set; }
        public List<HomeBanner> Banners { get; set; } = [];
        public HomeIntro? Intro { get; set; }
        public HomeService? ServiceSection { get; set; }
        public HomeProperty? PropertySection { get; set; }
        public List<Property> Properties { get; set; } = [];
        public HomeNews? NewsSection { get; set; }
        public List<NewsArticle> NewsArticles { get; set; } = [];
        public ContactSetting? ContactSetting { get; set; }
        public List<SocialMediaLink> SocialLinks { get; set; } = [];
    }
}
