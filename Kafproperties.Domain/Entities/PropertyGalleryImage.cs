using Kafproperties.Domain.Entities.Common;

namespace Kafproperties.Domain.Entities
{
    public class PropertyGalleryImage : BaseEntity, IOrderedEntity
    {
        public int PropertyId { get; set; }
        public Property? Property { get; set; }
        public string ImagePath { get; set; } = string.Empty;
        public string? AltText { get; set; }
        public int DisplayOrder { get; set; }
    }
}
