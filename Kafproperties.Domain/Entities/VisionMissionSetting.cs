using Kafproperties.Domain.Entities.Common;

namespace Kafproperties.Domain.Entities
{
    public class VisionMissionSetting : BaseEntity
    {
        public string? VisionTitle { get; set; }
        public string? VisionTitleAr { get; set; }
        public string? VisionDescription { get; set; }
        public string? VisionDescriptionAr { get; set; }
        public string? VisionImagePath { get; set; }
        public string? VisionImageAltText { get; set; }

        public string? MissionTitle { get; set; }
        public string? MissionTitleAr { get; set; }
        public string? MissionDescription { get; set; }
        public string? MissionDescriptionAr { get; set; }
        public string? MissionImagePath { get; set; }
        public string? MissionImageAltText { get; set; }

        public string? ValuesTitle { get; set; }
        public string? ValuesTitleAr { get; set; }
        public string? ValuesImagePath { get; set; }
        public string? ValuesImageAltText { get; set; }

        public string? BoardIntroText { get; set; }
        public string? BoardIntroTextAr { get; set; }
    }
}
