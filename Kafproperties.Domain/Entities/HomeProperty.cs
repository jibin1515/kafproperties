using Kafproperties.Domain.Entities.Common;

namespace Kafproperties.Domain.Entities
{
    public class HomeProperty : BaseEntity
    {
        public string? SidePanelTitle { get; set; }
        public string? SidePanelTitleAr { get; set; }
        public string? SidePanelLocations { get; set; }
        public string? SidePanelLocationsAr { get; set; }
        public string? Title { get; set; }
        public string? TitleAr { get; set; }
        public string? Description { get; set; }
        public string? DescriptionAr { get; set; }
    }
}
