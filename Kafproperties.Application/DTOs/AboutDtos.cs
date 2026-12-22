using Kafproperties.Domain.Entities;

namespace Kafproperties.Application.DTOs
{
    public class AboutAdminDto
    {
        public AboutOverview? Overview { get; set; }
        public List<AboutPresenceItem> PresenceItems { get; set; } = [];
        public VisionMissionSetting? VisionMission { get; set; }
        public List<CoreValueItem> CoreValues { get; set; } = [];
        public List<BoardMember> BoardMembers { get; set; } = [];
        public PageSetting? AboutPageSetting { get; set; }
    }

    public class AboutPublicPageDto
    {
        public bool IsArabic { get; set; }
        public PageSetting? PageBanner { get; set; }
        public AboutOverview? Overview { get; set; }
        public List<AboutPresenceItem> PresenceItems { get; set; } = [];
    }

    public class VisionMissionPublicPageDto
    {
        public bool IsArabic { get; set; }
        public PageSetting? PageBanner { get; set; }
        public VisionMissionSetting? Settings { get; set; }
        public List<CoreValueItem> CoreValues { get; set; } = [];
    }

    public class BoardDirectorsPublicPageDto
    {
        public bool IsArabic { get; set; }
        public PageSetting? PageBanner { get; set; }
        public VisionMissionSetting? Settings { get; set; }
        public List<BoardMember> Members { get; set; } = [];
    }
}
