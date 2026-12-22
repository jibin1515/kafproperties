using Kafproperties.Domain.Entities.Common;

namespace Kafproperties.Domain.Entities
{
    public class HomeSectionSetting : BaseEntity
    {
        public string SectionKey { get; set; } = string.Empty;
        public string SectionName { get; set; } = string.Empty;
        public int DisplayOrder { get; set; }
    }
}
