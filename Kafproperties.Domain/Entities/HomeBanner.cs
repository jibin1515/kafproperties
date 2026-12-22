using Kafproperties.Domain.Entities.Common;

namespace Kafproperties.Domain.Entities
{
    public class HomeBanner : BaseEntity, IOrderedEntity
    {
        public string? Title { get; set; }
        public string? TitleAr { get; set; }
        public string? Description { get; set; }
        public string? DescriptionAr { get; set; }
        public string? ButtonText { get; set; }
        public string? ButtonTextAr { get; set; }
        public string? ButtonLink { get; set; }
        public string MediaType { get; set; } = "Image";
        public string MediaPath { get; set; } = string.Empty;
        public string? MediaAltText { get; set; }
        public int DisplayOrder { get; set; }
    }
}
