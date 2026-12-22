namespace Kafproperties.Application.Common
{
    public class EmailSettingsOptions
    {
        public const string SectionName = "EmailSettings";

        public bool Enabled { get; set; }
        public string? SmtpHost { get; set; }
        public int SmtpPort { get; set; } = 587;
        public bool UseSsl { get; set; }
        public bool UseStartTls { get; set; } = true;
        public string? Username { get; set; }
        public string? Password { get; set; }
        public string? FromName { get; set; }
        public string? FromEmail { get; set; }
        public string? AdminRecipientEmail { get; set; }

        public bool IsConfigured => Enabled && !string.IsNullOrWhiteSpace(SmtpHost);
    }
}
