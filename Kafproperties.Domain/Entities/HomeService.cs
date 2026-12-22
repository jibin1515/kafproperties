using Kafproperties.Domain.Entities.Common;

namespace Kafproperties.Domain.Entities
{
    public class HomeService : BaseEntity
    {
        public string? SidePanelTitle { get; set; }
        public string? SidePanelTitleAr { get; set; }
        public string? Title { get; set; }
        public string? TitleAr { get; set; }
        public string? Description { get; set; }
        public string? DescriptionAr { get; set; }
        public string? Image1Path { get; set; }
        public string? Image1AltText { get; set; }
        public string? Image2Path { get; set; }
        public string? Image2AltText { get; set; }
        public string? ButtonText { get; set; }
        public string? ButtonTextAr { get; set; }
        public string? ButtonLink { get; set; }
    }
}
