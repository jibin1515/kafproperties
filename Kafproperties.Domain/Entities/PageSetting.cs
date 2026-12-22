using Kafproperties.Domain.Entities.Common;

namespace Kafproperties.Domain.Entities
{
    public class PageSetting : BaseEntity, IOrderedEntity
    {
        public int DisplayOrder { get; set; }
        public bool IsPermanent { get; set; }
        public string PageSlug { get; set; } = string.Empty;
        public string PageName { get; set; } = string.Empty;
        public string? PageNameAr { get; set; }
        public bool ShowOnFooter { get; set; }
        public string? BannerTitle { get; set; }
        public string? BannerTitleAr { get; set; }
        public string? BannerImagePath { get; set; }
        public string? BannerAltText { get; set; }
        public string? BreadcrumbLabel { get; set; }
        public string? BreadcrumbLabelAr { get; set; }
        public string? MetaTitle { get; set; }
        public string? MetaTitleAr { get; set; }
        public string? MetaDescription { get; set; }
        public string? MetaDescriptionAr { get; set; }
    }
}
