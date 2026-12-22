using Kafproperties.Domain.Entities;

namespace Kafproperties.Application.DTOs
{
    public class PropertyAdminIndexDto
    {
        public List<PropertyCategory> Categories { get; set; } = [];
        public List<Property> Properties { get; set; } = [];
        public PageSetting? PropertiesPageSetting { get; set; }
    }

    public class PropertyPublicIndexDto
    {
        public bool IsArabic { get; set; }
        public PageSetting? PageBanner { get; set; }
        public List<PropertyCategory> Categories { get; set; } = [];
        public List<Property> Properties { get; set; } = [];
    }

    public class PropertyPublicDetailsDto
    {
        public bool IsArabic { get; set; }
        public PageSetting? PropertiesPageBanner { get; set; }
        public Property Property { get; set; } = null!;
        public List<PropertyGalleryImage> GalleryImages { get; set; } = [];
    }
}
