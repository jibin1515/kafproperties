using Kafproperties.Domain.Entities;

namespace Kafproperties.Application.DTOs
{
    public class ContactAdminIndexDto
    {
        public ContactSetting? Settings { get; set; }
        public PageSetting? ContactPageSetting { get; set; }
        public List<ContactSubject> Subjects { get; set; } = [];
        public List<SocialMediaLink> SocialLinks { get; set; } = [];
        public List<ContactInquiry> Inquiries { get; set; } = [];
    }

    public class ContactPublicPageDto
    {
        public bool IsArabic { get; set; }
        public PageSetting? PageBanner { get; set; }
        public ContactSetting? Settings { get; set; }
        public List<ContactSubject> Subjects { get; set; } = [];
    }
}
