using Kafproperties.Domain.Entities.Common;

namespace Kafproperties.Domain.Entities
{
    public class AboutOverview : BaseEntity
    {
        public string? SectionLabel { get; set; }
        public string? SectionLabelAr { get; set; }
        public string? Title { get; set; }
        public string? TitleAr { get; set; }
        public string? Description { get; set; }
        public string? DescriptionAr { get; set; }
        public string? ImagePath { get; set; }
        public string? ImageAltText { get; set; }
        public string? PresenceTitle { get; set; }
        public string? PresenceTitleAr { get; set; }
        public string? PresenceDescription { get; set; }
        public string? PresenceDescriptionAr { get; set; }
        public string? PresenceImagePath { get; set; }
        public string? PresenceImageAltText { get; set; }
        public string? RegionalSectionTitle { get; set; }
        public string? RegionalSectionTitleAr { get; set; }
    }
}
