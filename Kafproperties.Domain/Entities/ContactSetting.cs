using Kafproperties.Domain.Entities.Common;

namespace Kafproperties.Domain.Entities
{
    public class ContactSetting : BaseEntity
    {
        // Contact Page Info Cards
        public string? CallTitle { get; set; }
        public string? CallTitleAr { get; set; }
        public string? Phone1 { get; set; }
        public string? Phone2 { get; set; }

        public string? EmailTitle { get; set; }
        public string? EmailTitleAr { get; set; }
        public string? Email1 { get; set; }
        public string? Email2 { get; set; }

        public string? AddressTitle { get; set; }
        public string? AddressTitleAr { get; set; }
        public string? Address { get; set; }
        public string? AddressAr { get; set; }

        // Homepage Feedback Section & Contact Page Form
        public string? HomeFormSubTitle { get; set; }
        public string? HomeFormSubTitleAr { get; set; }
        public string? HomeFormTitle { get; set; }
        public string? HomeFormTitleAr { get; set; }
        public string? HomeAddressTitle { get; set; }
        public string? HomeAddressTitleAr { get; set; }
        public string? HomeAddress { get; set; }
        public string? HomeAddressAr { get; set; }

        public string? FormSubTitle { get; set; }
        public string? FormSubTitleAr { get; set; }
        public string? FormTitle { get; set; }
        public string? FormTitleAr { get; set; }
        public string? FormBackgroundImagePath { get; set; }
        public string? FormBackgroundImageAltText { get; set; }

        public string? MapEmbedUrl { get; set; }
        public string? CopyrightText { get; set; }
        public string? CopyrightTextAr { get; set; }
    }
}
