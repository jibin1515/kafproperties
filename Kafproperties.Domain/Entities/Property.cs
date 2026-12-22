using Kafproperties.Domain.Entities.Common;

namespace Kafproperties.Domain.Entities
{
    public class Property : BaseEntity, IOrderedEntity
    {
        public int? PropertyCategoryId { get; set; }
        public PropertyCategory? PropertyCategory { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? TitleAr { get; set; }
        public string PageUrl { get; set; } = string.Empty;
        public string? CategoryLabel { get; set; }
        public string? CategoryLabelAr { get; set; }
        public string? ClientName { get; set; }
        public string? ClientNameAr { get; set; }
        public string? Industry { get; set; }
        public string? IndustryAr { get; set; }
        public string? ServicesSummary { get; set; }
        public string? ServicesSummaryAr { get; set; }
        public string? WebsiteUrl { get; set; }
        public string? Location { get; set; }
        public string? LocationAr { get; set; }
        public string? Overview { get; set; }
        public string? OverviewAr { get; set; }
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

        public ICollection<PropertyGalleryImage> GalleryImages { get; set; } = new List<PropertyGalleryImage>();
    }
}
