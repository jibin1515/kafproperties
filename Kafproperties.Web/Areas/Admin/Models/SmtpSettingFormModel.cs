using System.ComponentModel.DataAnnotations;

namespace Kafproperties.Web.Areas.Admin.Models
{
    public class SmtpSettingFormModel
    {
        public string PurposeKey { get; set; } = "ContactUs";

        [Required(ErrorMessage = "SMTP Server / Host is required when enabling SMTP.")]
        [MaxLength(250)]
        public string SmtpHost { get; set; } = string.Empty;

        [Required]
        [Range(1, 65535)]
        public int Port { get; set; } = 587;

        [Required(ErrorMessage = "Sender Email / Username is required.")]
        [MaxLength(250)]
        public string Username { get; set; } = string.Empty;

        [MaxLength(500)]
        public string? Password { get; set; }

        public bool HasSavedPassword { get; set; }

        [MaxLength(200)]
        public string? FromName { get; set; }

        [MaxLength(250)]
        public string? FromEmail { get; set; }

        [MaxLength(2000)]
        public string? NotificationRecipients { get; set; }

        public bool EnableSsl { get; set; } = true;
        public bool IsActive { get; set; } = true;
    }
}
