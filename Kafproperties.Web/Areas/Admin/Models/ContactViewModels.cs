using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace Kafproperties.Web.Areas.Admin.Models
{
    public class ContactSettingFormModel
    {
        [MaxLength(120)]
        public string? CallTitle { get; set; }

        [MaxLength(120)]
        public string? CallTitleAr { get; set; }

        [MaxLength(60)]
        public string? Phone1 { get; set; }

        [MaxLength(60)]
        public string? Phone2 { get; set; }

        [MaxLength(120)]
        public string? EmailTitle { get; set; }

        [MaxLength(120)]
        public string? EmailTitleAr { get; set; }

        [MaxLength(150)]
        public string? Email1 { get; set; }

        [MaxLength(150)]
        public string? Email2 { get; set; }

        [MaxLength(120)]
        public string? AddressTitle { get; set; }

        [MaxLength(120)]
        public string? AddressTitleAr { get; set; }

        public string? Address { get; set; }
        public string? AddressAr { get; set; }

        [MaxLength(200)]
        public string? HomeFormSubTitle { get; set; }

        [MaxLength(200)]
        public string? HomeFormSubTitleAr { get; set; }

        [MaxLength(200)]
        public string? HomeFormTitle { get; set; }

        [MaxLength(200)]
        public string? HomeFormTitleAr { get; set; }

        [MaxLength(150)]
        public string? HomeAddressTitle { get; set; }

        [MaxLength(150)]
        public string? HomeAddressTitleAr { get; set; }

        public string? HomeAddress { get; set; }
        public string? HomeAddressAr { get; set; }

        [MaxLength(200)]
        public string? FormSubTitle { get; set; }

        [MaxLength(200)]
        public string? FormSubTitleAr { get; set; }

        [MaxLength(200)]
        public string? FormTitle { get; set; }

        [MaxLength(200)]
        public string? FormTitleAr { get; set; }

        public string? FormBackgroundImagePath { get; set; }
        public string? FormBackgroundImageAltText { get; set; }
        public IFormFile? FormBackgroundImageFile { get; set; }
        public bool RemoveFormBackgroundImage { get; set; }

        [MaxLength(1000)]
        public string? MapEmbedUrl { get; set; }

        [MaxLength(300)]
        public string? CopyrightText { get; set; }

        [MaxLength(300)]
        public string? CopyrightTextAr { get; set; }

        public bool IsActive { get; set; } = true;
    }

    public class SocialMediaLinkFormModel
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(80)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [MaxLength(300)]
        public string Url { get; set; } = string.Empty;

        [MaxLength(80)]
        public string? IconClass { get; set; }

        public int DisplayOrder { get; set; } = 1;
        public bool IsActive { get; set; } = true;
    }

    public class ContactSubjectFormModel
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(150)]
        public string Title { get; set; } = string.Empty;

        [MaxLength(150)]
        public string? TitleAr { get; set; }

        public int DisplayOrder { get; set; } = 1;
        public bool IsActive { get; set; } = true;
    }
}
