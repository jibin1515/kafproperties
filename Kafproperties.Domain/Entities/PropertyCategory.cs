using Kafproperties.Domain.Entities.Common;

namespace Kafproperties.Domain.Entities
{
    public class PropertyCategory : BaseEntity, IOrderedEntity
    {
        public string Name { get; set; } = string.Empty;
        public string? NameAr { get; set; }
        public string Slug { get; set; } = string.Empty;
        public int DisplayOrder { get; set; }

        public ICollection<Property> Properties { get; set; } = new List<Property>();
    }
}
