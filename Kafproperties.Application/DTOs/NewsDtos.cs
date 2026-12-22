using Kafproperties.Domain.Entities;

namespace Kafproperties.Application.DTOs
{
    public class NewsAdminIndexDto
    {
        public string ArticleType { get; set; } = "News";
        public List<NewsArticle> Articles { get; set; } = [];
        public PageSetting? NewsPageSetting { get; set; }
    }

    public class NewsPublicIndexDto
    {
        public bool IsArabic { get; set; }
        public string ArticleType { get; set; } = "News";
        public PageSetting? PageBanner { get; set; }
        public List<NewsArticle> Articles { get; set; } = [];
    }

    public class NewsPublicDetailsDto
    {
        public bool IsArabic { get; set; }
        public PageSetting? NewsPageBanner { get; set; }
        public NewsArticle Article { get; set; } = null!;
        public List<NewsGalleryImage> GalleryImages { get; set; } = [];
    }
}
