using Kafproperties.Domain.Entities.Common;

namespace Kafproperties.Domain.Entities
{
    public class ContactInquiry : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? PhoneNumber { get; set; }
        public string? Subject { get; set; }
        public string Message { get; set; } = string.Empty;
        public bool IsArabic { get; set; }
        public bool IsRead { get; set; }
    }
}
