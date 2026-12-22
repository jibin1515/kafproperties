using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace Kafproperties.Web.Areas.Admin.Models
{
    public class HomeBannerFormModel
    {
        public int Id { get; set; }

        [MaxLength(200)]
        public string? Title { get; set; }

        [MaxLength(200)]
        public string? TitleAr { get; set; }

        [MaxLength(400)]
        public string? Description { get; set; }

        [MaxLength(400)]
        public string? DescriptionAr { get; set; }

        [MaxLength(100)]
        public string? ButtonText { get; set; }

        [MaxLength(100)]
        public string? ButtonTextAr { get; set; }

        [MaxLength(300)]
        public string? ButtonLink { get; set; }

        [Required]
        public string MediaType { get; set; } = "Image";

        public string? MediaPath { get; set; }
        public string? MediaAltText { get; set; }

        public int DisplayOrder { get; set; } = 1;
        public bool IsActive { get; set; } = true;

        public IFormFile? MediaFile { get; set; }
        public bool RemoveMedia { get; set; }
    }

    public class HomeHeroSettingFormModel
    {
        [MaxLength(250)]
        public string? Tagline { get; set; }

        [MaxLength(250)]
        public string? TaglineAr { get; set; }

        public string? LogoPath { get; set; }
        public string? LogoAltText { get; set; }

        public IFormFile? LogoFile { get; set; }
        public bool RemoveLogo { get; set; }
    }

    public class HomeIntroFormModel
    {
        [MaxLength(300)]
        public string? Title { get; set; }

        [MaxLength(300)]
        public string? TitleAr { get; set; }

        public string? Description { get; set; }
        public string? DescriptionAr { get; set; }
        public bool IsActive { get; set; } = true;
    }

    public class HomeServiceFormModel
    {
        [MaxLength(120)]
        public string? SidePanelTitle { get; set; }

        [MaxLength(120)]
        public string? SidePanelTitleAr { get; set; }

        [MaxLength(300)]
        public string? Title { get; set; }

        [MaxLength(300)]
        public string? TitleAr { get; set; }

        public string? Description { get; set; }
        public string? DescriptionAr { get; set; }

        public string? Image1Path { get; set; }
        public string? Image1AltText { get; set; }
        public IFormFile? Image1File { get; set; }
        public bool RemoveImage1 { get; set; }

        public string? Image2Path { get; set; }
        public string? Image2AltText { get; set; }
        public IFormFile? Image2File { get; set; }
        public bool RemoveImage2 { get; set; }

        [MaxLength(100)]
        public string? ButtonText { get; set; }

        [MaxLength(100)]
        public string? ButtonTextAr { get; set; }

        [MaxLength(300)]
        public string? ButtonLink { get; set; }

        public bool IsActive { get; set; } = true;
    }

    public class HomePropertyFormModel
    {
        [MaxLength(120)]
        public string? SidePanelTitle { get; set; }

        [MaxLength(120)]
        public string? SidePanelTitleAr { get; set; }

        [MaxLength(200)]
        public string? SidePanelLocations { get; set; }

        [MaxLength(200)]
        public string? SidePanelLocationsAr { get; set; }

        [MaxLength(300)]
        public string? Title { get; set; }

        [MaxLength(300)]
        public string? TitleAr { get; set; }

        public string? Description { get; set; }
        public string? DescriptionAr { get; set; }
        public bool IsActive { get; set; } = true;
    }

    public class HomeNewsFormModel
    {
        [MaxLength(120)]
        public string? SidePanelTitle { get; set; }

        [MaxLength(120)]
        public string? SidePanelTitleAr { get; set; }

        [MaxLength(300)]
        public string? Title { get; set; }

        [MaxLength(300)]
        public string? TitleAr { get; set; }

        public string? Description { get; set; }
        public string? DescriptionAr { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
