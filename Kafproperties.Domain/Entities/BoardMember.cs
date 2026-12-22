using Kafproperties.Domain.Entities.Common;

namespace Kafproperties.Domain.Entities
{
    public class BoardMember : BaseEntity, IOrderedEntity
    {
        public string Name { get; set; } = string.Empty;
        public string? NameAr { get; set; }
        public string? RoleTitle { get; set; }
        public string? RoleTitleAr { get; set; }
        public string? ImagePath { get; set; }
        public string? ImageAltText { get; set; }
        public string? FacebookUrl { get; set; }
        public string? InstagramUrl { get; set; }
        public string? LinkedInUrl { get; set; }
        public int DisplayOrder { get; set; }
    }
}
