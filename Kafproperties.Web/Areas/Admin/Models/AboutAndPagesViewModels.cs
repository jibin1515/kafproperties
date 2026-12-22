using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace Kafproperties.Web.Areas.Admin.Models
{
    public class PageSettingFormModel
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(120)]
        public string PageName { get; set; } = string.Empty;

        [MaxLength(120)]
        public string? PageNameAr { get; set; }

        [Required]
        [MaxLength(120)]
        public string PageSlug { get; set; } = string.Empty;

        [MaxLength(250)]
        public string? BannerTitle { get; set; }

        [MaxLength(250)]
        public string? BannerTitleAr { get; set; }

        public string? BannerImagePath { get; set; }
        public string? BannerAltText { get; set; }
        public IFormFile? BannerImageFile { get; set; }
        public bool RemoveBannerImage { get; set; }

        [MaxLength(150)]
        public string? BreadcrumbLabel { get; set; }

        [MaxLength(150)]
        public string? BreadcrumbLabelAr { get; set; }

        [MaxLength(250)]
        public string? MetaTitle { get; set; }

        [MaxLength(250)]
        public string? MetaTitleAr { get; set; }

        [MaxLength(500)]
        public string? MetaDescription { get; set; }

        [MaxLength(500)]
        public string? MetaDescriptionAr { get; set; }

        public int DisplayOrder { get; set; } = 1;
        public bool IsActive { get; set; } = true;
        public bool ShowOnFooter { get; set; }
        public bool IsPermanent { get; set; }
    }

    public class AboutOverviewFormModel
    {
        [MaxLength(120)]
        public string? SectionLabel { get; set; }

        [MaxLength(120)]
        public string? SectionLabelAr { get; set; }

        [MaxLength(250)]
        public string? Title { get; set; }

        [MaxLength(250)]
        public string? TitleAr { get; set; }

        public string? Description { get; set; }
        public string? DescriptionAr { get; set; }

        public string? ImagePath { get; set; }
        public string? ImageAltText { get; set; }
        public IFormFile? ImageFile { get; set; }
        public bool RemoveImage { get; set; }

        [MaxLength(250)]
        public string? PresenceTitle { get; set; }

        [MaxLength(250)]
        public string? PresenceTitleAr { get; set; }

        public string? PresenceDescription { get; set; }
        public string? PresenceDescriptionAr { get; set; }

        public string? PresenceImagePath { get; set; }
        public string? PresenceImageAltText { get; set; }
        public IFormFile? PresenceImageFile { get; set; }
        public bool RemovePresenceImage { get; set; }

        [MaxLength(250)]
        public string? RegionalSectionTitle { get; set; }

        [MaxLength(250)]
        public string? RegionalSectionTitleAr { get; set; }

        public bool IsActive { get; set; } = true;
    }

    public class AboutPresenceFormModel
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(150)]
        public string Title { get; set; } = string.Empty;

        [MaxLength(150)]
        public string? TitleAr { get; set; }

        public string? Description { get; set; }
        public string? DescriptionAr { get; set; }

        public string? ImagePath { get; set; }
        public string? ImageAltText { get; set; }
        public IFormFile? ImageFile { get; set; }
        public bool RemoveImage { get; set; }

        public int DisplayOrder { get; set; } = 1;
        public bool IsActive { get; set; } = true;
    }

    public class VisionMissionFormModel
    {
        [MaxLength(200)]
        public string? VisionTitle { get; set; }

        [MaxLength(200)]
        public string? VisionTitleAr { get; set; }

        public string? VisionDescription { get; set; }
        public string? VisionDescriptionAr { get; set; }
        public string? VisionImagePath { get; set; }
        public string? VisionImageAltText { get; set; }
        public IFormFile? VisionImageFile { get; set; }
        public bool RemoveVisionImage { get; set; }

        [MaxLength(200)]
        public string? MissionTitle { get; set; }

        [MaxLength(200)]
        public string? MissionTitleAr { get; set; }

        public string? MissionDescription { get; set; }
        public string? MissionDescriptionAr { get; set; }
        public string? MissionImagePath { get; set; }
        public string? MissionImageAltText { get; set; }
        public IFormFile? MissionImageFile { get; set; }
        public bool RemoveMissionImage { get; set; }

        [MaxLength(200)]
        public string? ValuesTitle { get; set; }

        [MaxLength(200)]
        public string? ValuesTitleAr { get; set; }

        public string? ValuesImagePath { get; set; }
        public string? ValuesImageAltText { get; set; }
        public IFormFile? ValuesImageFile { get; set; }
        public bool RemoveValuesImage { get; set; }

        public string? BoardIntroText { get; set; }
        public string? BoardIntroTextAr { get; set; }

        public bool IsActive { get; set; } = true;
    }

    public class CoreValueFormModel
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(150)]
        public string Title { get; set; } = string.Empty;

        [MaxLength(150)]
        public string? TitleAr { get; set; }

        public string? Description { get; set; }
        public string? DescriptionAr { get; set; }
        public int DisplayOrder { get; set; } = 1;
        public bool IsActive { get; set; } = true;
    }

    public class BoardMemberFormModel
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(150)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(150)]
        public string? NameAr { get; set; }

        [MaxLength(150)]
        public string? RoleTitle { get; set; }

        [MaxLength(150)]
        public string? RoleTitleAr { get; set; }

        public string? ImagePath { get; set; }
        public string? ImageAltText { get; set; }
        public IFormFile? ImageFile { get; set; }
        public bool RemoveImage { get; set; }

        [MaxLength(300)]
        public string? FacebookUrl { get; set; }

        [MaxLength(300)]
        public string? InstagramUrl { get; set; }

        [MaxLength(300)]
        public string? LinkedInUrl { get; set; }

        public int DisplayOrder { get; set; } = 1;
        public bool IsActive { get; set; } = true;
    }
}
