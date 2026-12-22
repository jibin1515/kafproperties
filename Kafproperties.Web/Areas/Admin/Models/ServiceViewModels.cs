using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace Kafproperties.Web.Areas.Admin.Models
{
    public class ServiceFormModel
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(200)]
        public string Title { get; set; } = string.Empty;

        [MaxLength(200)]
        public string? TitleAr { get; set; }

        [Required]
        [MaxLength(200)]
        public string PageUrl { get; set; } = string.Empty;

        [MaxLength(500)]
        public string? ShortDescription { get; set; }

        [MaxLength(500)]
        public string? ShortDescriptionAr { get; set; }

        public string? Overview { get; set; }
        public string? OverviewAr { get; set; }

        public string? CardImagePath { get; set; }
        public string? CardImageAltText { get; set; }
        public IFormFile? CardImageFile { get; set; }
        public bool RemoveCardImage { get; set; }

        public string? DetailImagePath { get; set; }
        public string? DetailImageAltText { get; set; }
        public IFormFile? DetailImageFile { get; set; }
        public bool RemoveDetailImage { get; set; }

        public string? BannerImagePath { get; set; }
        public string? BannerImageAltText { get; set; }
        public IFormFile? BannerImageFile { get; set; }
        public bool RemoveBannerImage { get; set; }

        [MaxLength(100)]
        public string? ButtonText { get; set; }

        [MaxLength(100)]
        public string? ButtonTextAr { get; set; }

        [MaxLength(200)]
        public string? FeaturesSectionTitle { get; set; }

        [MaxLength(200)]
        public string? FeaturesSectionTitleAr { get; set; }

        public bool ShowOnHome { get; set; } = true;
        public int DisplayOrder { get; set; } = 1;
        public bool IsActive { get; set; } = true;

        [MaxLength(250)]
        public string? MetaTitle { get; set; }

        [MaxLength(250)]
        public string? MetaTitleAr { get; set; }

        [MaxLength(500)]
        public string? MetaDescription { get; set; }

        [MaxLength(500)]
        public string? MetaDescriptionAr { get; set; }
    }

    public class ServiceFeatureFormModel
    {
        public int Id { get; set; }
        public int ServiceId { get; set; }

        [Required]
        [MaxLength(200)]
        public string Title { get; set; } = string.Empty;

        [MaxLength(200)]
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
}
