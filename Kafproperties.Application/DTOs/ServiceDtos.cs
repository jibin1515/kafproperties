using Kafproperties.Domain.Entities;

namespace Kafproperties.Application.DTOs
{
    public class ServiceAdminIndexDto
    {
        public List<Service> Services { get; set; } = [];
        public PageSetting? ServicesPageSetting { get; set; }
    }

    public class ServicePublicIndexDto
    {
        public bool IsArabic { get; set; }
        public PageSetting? PageBanner { get; set; }
        public List<Service> Services { get; set; } = [];
    }

    public class ServicePublicDetailsDto
    {
        public bool IsArabic { get; set; }
        public PageSetting? ServicesPageBanner { get; set; }
        public Service Service { get; set; } = null!;
        public List<ServiceFeature> Features { get; set; } = [];
    }

    public class ServiceNavItemDto
    {
        public string Title { get; set; } = string.Empty;
        public string? TitleAr { get; set; }
        public string PageUrl { get; set; } = string.Empty;
    }
}
