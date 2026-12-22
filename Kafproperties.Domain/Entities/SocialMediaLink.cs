using Kafproperties.Domain.Entities.Common;

namespace Kafproperties.Domain.Entities
{
    public class SocialMediaLink : BaseEntity, IOrderedEntity
    {
        public string Name { get; set; } = string.Empty;
        public string Url { get; set; } = string.Empty;
        public string IconClass { get; set; } = "fab fa-linkedin-in";
        public int DisplayOrder { get; set; }
    }
}
