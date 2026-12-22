using Kafproperties.Domain.Entities.Common;

namespace Kafproperties.Domain.Entities
{
    public class ServiceFeature : BaseEntity, IOrderedEntity
    {
        public int ServiceId { get; set; }
        public Service? Service { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? TitleAr { get; set; }
        public string? Description { get; set; }
        public string? DescriptionAr { get; set; }
        public string? ImagePath { get; set; }
        public string? ImageAltText { get; set; }
        public int DisplayOrder { get; set; }
    }
}
