using Kafproperties.Domain.Entities.Common;

namespace Kafproperties.Domain.Entities
{
    public class HomeIntro : BaseEntity
    {
        public string? Title { get; set; }
        public string? TitleAr { get; set; }
        public string? Description { get; set; }
        public string? DescriptionAr { get; set; }
    }
}
