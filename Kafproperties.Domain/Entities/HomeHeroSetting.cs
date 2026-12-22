using Kafproperties.Domain.Entities.Common;

namespace Kafproperties.Domain.Entities
{
    public class HomeHeroSetting : BaseEntity
    {
        public string? Tagline { get; set; }
        public string? TaglineAr { get; set; }
        public string? LogoPath { get; set; }
        public string? LogoAltText { get; set; }
    }
}
