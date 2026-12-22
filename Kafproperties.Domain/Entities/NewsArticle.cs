using Kafproperties.Domain.Entities.Common;

namespace Kafproperties.Domain.Entities
{
    public class NewsArticle : BaseEntity, IOrderedEntity
    {
        public string ArticleType { get; set; } = "News";
        public string Title { get; set; } = string.Empty;
        public string? TitleAr { get; set; }
        public string PageUrl { get; set; } = string.Empty;
        public string? Category { get; set; }
        public string? CategoryAr { get; set; }
        public DateTime PublishedDate { get; set; }
        public string? Summary { get; set; }
        public string? SummaryAr { get; set; }
        public string? Content { get; set; }
        public string? ContentAr { get; set; }
        public string? CardImagePath { get; set; }
        public string? CardImageAltText { get; set; }
        public string? DetailImagePath { get; set; }
        public string? DetailImageAltText { get; set; }
        public string? BannerImagePath { get; set; }
        public string? BannerImageAltText { get; set; }
        public string? ButtonText { get; set; }
        public string? ButtonTextAr { get; set; }
        public bool ShowOnHome { get; set; } = true;
        public int DisplayOrder { get; set; }
        public string? MetaTitle { get; set; }
        public string? MetaTitleAr { get; set; }
        public string? MetaDescription { get; set; }
        public string? MetaDescriptionAr { get; set; }

        public ICollection<NewsGalleryImage> GalleryImages { get; set; } = new List<NewsGalleryImage>();
    }
}
