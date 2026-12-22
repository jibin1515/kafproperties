using Kafproperties.Domain.Entities;
using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace Kafproperties.Web.Areas.Admin.Models
{
    public class PropertyCategoryFormModel
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(150)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(150)]
        public string? NameAr { get; set; }

        [Required]
        [MaxLength(150)]
        public string Slug { get; set; } = string.Empty;

        public int DisplayOrder { get; set; } = 1;
        public bool IsActive { get; set; } = true;
    }

    public class PropertyFormModel
    {
        public int Id { get; set; }

        public int? PropertyCategoryId { get; set; }
        public List<PropertyCategory> Categories { get; set; } = [];

        [Required]
        [MaxLength(250)]
        public string Title { get; set; } = string.Empty;

        [MaxLength(250)]
        public string? TitleAr { get; set; }

        [Required]
        [MaxLength(200)]
        public string PageUrl { get; set; } = string.Empty;

        [MaxLength(150)]
        public string? CategoryLabel { get; set; }

        [MaxLength(150)]
        public string? CategoryLabelAr { get; set; }

        [MaxLength(200)]
        public string? ClientName { get; set; }

        [MaxLength(200)]
        public string? ClientNameAr { get; set; }

        [MaxLength(150)]
        public string? Industry { get; set; }

        [MaxLength(150)]
        public string? IndustryAr { get; set; }

        [MaxLength(250)]
        public string? ServicesSummary { get; set; }

        [MaxLength(250)]
        public string? ServicesSummaryAr { get; set; }

        [MaxLength(300)]
        public string? WebsiteUrl { get; set; }

        [MaxLength(200)]
        public string? Location { get; set; }

        [MaxLength(200)]
        public string? LocationAr { get; set; }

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

    public class PropertyGalleryImageFormModel
    {
        public int Id { get; set; }
        public int PropertyId { get; set; }
        public string? ImagePath { get; set; }
        public string? AltText { get; set; }
        public IFormFile? ImageFile { get; set; }
        public bool RemoveImage { get; set; }

        public int DisplayOrder { get; set; } = 1;
        public bool IsActive { get; set; } = true;
    }
}
