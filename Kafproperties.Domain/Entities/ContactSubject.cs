using Kafproperties.Domain.Entities.Common;

namespace Kafproperties.Domain.Entities
{
    public class ContactSubject : BaseEntity, IOrderedEntity
    {
        public string Title { get; set; } = string.Empty;
        public string? TitleAr { get; set; }
        public int DisplayOrder { get; set; }
    }
}
