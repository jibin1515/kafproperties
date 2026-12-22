using Kafproperties.Domain.Entities.Common;

namespace Kafproperties.Domain.Entities
{
    public class SmtpSetting : BaseEntity
    {
        public string PurposeKey { get; set; } = "ContactUs";
        public string? SmtpHost { get; set; }
        public int Port { get; set; } = 587;
        public string? Username { get; set; }
        public string? Password { get; set; }
        public string? FromName { get; set; }
        public string? FromEmail { get; set; }
        public string? NotificationRecipients { get; set; }
        public bool EnableSsl { get; set; } = true;
    }
}
