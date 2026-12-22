using System.Net;
using Kafproperties.Application.Common;
using Kafproperties.Application.Interfaces;
using Kafproperties.Domain.Entities;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MimeKit;
using MimeKit.Text;

namespace Kafproperties.Infrastructure.Services
{
    public class MailKitEmailNotificationService : IEmailNotificationService
    {
        private readonly ICmsRepository _cmsRepository;
        private readonly EmailSettingsOptions _fallbackOptions;
        private readonly ILogger<MailKitEmailNotificationService> _logger;

        public MailKitEmailNotificationService(
            ICmsRepository cmsRepository,
            IOptions<EmailSettingsOptions> fallbackOptions,
            ILogger<MailKitEmailNotificationService> logger)
        {
            _cmsRepository = cmsRepository;
            _fallbackOptions = fallbackOptions.Value;
            _logger = logger;
        }

        public async Task SendContactInquiryAlertAsync(
            ContactInquiry inquiry,
            string? fallbackAdminEmail,
            CancellationToken cancellationToken = default)
        {
            var smtpConfig = await ResolveSmtpConfigAsync(fallbackAdminEmail, cancellationToken);
            if (smtpConfig is null) return;

            var recipients = (smtpConfig.RecipientsRaw ?? string.Empty)
                .Split([',', ';'], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .Where(e => MailboxAddress.TryParse(e, out _))
                .ToList();

            if (recipients.Count == 0 || string.IsNullOrWhiteSpace(smtpConfig.FromEmail) || !MailboxAddress.TryParse(smtpConfig.FromEmail, out _))
            {
                _logger.LogWarning("MailKit skipped sending inquiry #{InquiryId}: missing valid recipient or sender email.", inquiry.Id);
                return;
            }

            try
            {
                var message = new MimeMessage();
                message.From.Add(new MailboxAddress(smtpConfig.FromName, smtpConfig.FromEmail));
                foreach (var recipient in recipients) message.To.Add(MailboxAddress.Parse(recipient));

                if (MailboxAddress.TryParse(inquiry.Email, out var visitorAddress))
                {
                    message.ReplyTo.Add(new MailboxAddress(inquiry.Name, visitorAddress.Address));
                }

                var subjectTopic = string.IsNullOrWhiteSpace(inquiry.Subject) ? "Website Feedback / Inquiry" : inquiry.Subject;
                message.Subject = $"New Contact Inquiry: {subjectTopic} - {inquiry.Name}";

                var htmlBody = $"""
                    <div style="font-family: Arial, sans-serif; color: #1e293b; max-width: 640px; margin: 0 auto; border: 1px solid #e2e8f0; border-radius: 8px; overflow: hidden;">
                        <div style="background: #5b002c; color: #ffffff; padding: 18px 24px;">
                            <h2 style="margin: 0; font-size: 18px;">New KAF Properties Inquiry</h2>
                        </div>
                        <div style="padding: 24px; line-height: 1.6;">
                            <table style="width: 100%; border-collapse: collapse;">
                                <tr><td style="padding: 6px 0; font-weight: bold; width: 140px;">Name:</td><td>{WebUtility.HtmlEncode(inquiry.Name)}</td></tr>
                                <tr><td style="padding: 6px 0; font-weight: bold;">Email:</td><td>{WebUtility.HtmlEncode(inquiry.Email)}</td></tr>
                                <tr><td style="padding: 6px 0; font-weight: bold;">Phone:</td><td>{WebUtility.HtmlEncode(string.IsNullOrWhiteSpace(inquiry.PhoneNumber) ? "-" : inquiry.PhoneNumber)}</td></tr>
                                <tr><td style="padding: 6px 0; font-weight: bold;">Subject:</td><td>{WebUtility.HtmlEncode(subjectTopic)}</td></tr>
                                <tr><td style="padding: 6px 0; font-weight: bold;">Language:</td><td>{(inquiry.IsArabic ? "Arabic (/ar)" : "English (/)")}</td></tr>
                                <tr><td style="padding: 6px 0; font-weight: bold;">Submitted (UTC):</td><td>{inquiry.CreatedDate:dd MMM yyyy HH:mm}</td></tr>
                            </table>
                            <hr style="border: 0; border-top: 1px solid #e2e8f0; margin: 18px 0;" />
                            <p style="margin: 0 0 6px; font-weight: bold;">Message:</p>
                            <div style="background: #f8fafc; padding: 14px; border-radius: 6px; white-space: pre-line;">{WebUtility.HtmlEncode(inquiry.Message)}</div>
                        </div>
                    </div>
                    """;

                message.Body = new TextPart(TextFormat.Html) { Text = htmlBody };

                using var client = new SmtpClient();
                await client.ConnectAsync(smtpConfig.Host, smtpConfig.Port, smtpConfig.SocketOptions, cancellationToken);
                if (!string.IsNullOrWhiteSpace(smtpConfig.Username) && !string.IsNullOrWhiteSpace(smtpConfig.Password))
                {
                    await client.AuthenticateAsync(smtpConfig.Username, smtpConfig.Password, cancellationToken);
                }

                await client.SendAsync(message, cancellationToken);
                await client.DisconnectAsync(true, cancellationToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "MailKit failed to send notification for inquiry #{InquiryId}.", inquiry.Id);
            }
        }

        private async Task<ResolvedSmtpConfig?> ResolveSmtpConfigAsync(string? fallbackAdminEmail, CancellationToken cancellationToken)
        {
            var records = await _cmsRepository.GetListAsync<SmtpSetting>(activeOnly: false, cancellationToken);
            var dbSetting = records.FirstOrDefault(x => string.Equals(x.PurposeKey, SmtpPurposes.ContactUs, StringComparison.OrdinalIgnoreCase));

            if (dbSetting is not null)
            {
                if (!dbSetting.IsActive || string.IsNullOrWhiteSpace(dbSetting.SmtpHost)) return null;

                var port = dbSetting.Port > 0 ? dbSetting.Port : 587;
                var socket = port == 465
                    ? SecureSocketOptions.SslOnConnect
                    : (dbSetting.EnableSsl ? SecureSocketOptions.StartTls : SecureSocketOptions.None);

                var senderEmail = !string.IsNullOrWhiteSpace(dbSetting.FromEmail) ? dbSetting.FromEmail : dbSetting.Username;
                var recipients = !string.IsNullOrWhiteSpace(dbSetting.NotificationRecipients)
                    ? dbSetting.NotificationRecipients
                    : fallbackAdminEmail;

                return new ResolvedSmtpConfig(
                    dbSetting.SmtpHost.Trim(),
                    port,
                    socket,
                    dbSetting.Username?.Trim(),
                    dbSetting.Password,
                    string.IsNullOrWhiteSpace(dbSetting.FromName) ? "KAF Properties" : dbSetting.FromName.Trim(),
                    senderEmail?.Trim(),
                    recipients);
            }

            if (!_fallbackOptions.IsConfigured || string.IsNullOrWhiteSpace(_fallbackOptions.SmtpHost)) return null;

            var fallbackSocket = _fallbackOptions.UseSsl
                ? SecureSocketOptions.SslOnConnect
                : (_fallbackOptions.UseStartTls ? SecureSocketOptions.StartTls : SecureSocketOptions.Auto);

            var fallbackFrom = !string.IsNullOrWhiteSpace(_fallbackOptions.FromEmail) ? _fallbackOptions.FromEmail : _fallbackOptions.Username;
            var fallbackRecipients = !string.IsNullOrWhiteSpace(_fallbackOptions.AdminRecipientEmail)
                ? _fallbackOptions.AdminRecipientEmail
                : fallbackAdminEmail;

            return new ResolvedSmtpConfig(
                _fallbackOptions.SmtpHost.Trim(),
                _fallbackOptions.SmtpPort > 0 ? _fallbackOptions.SmtpPort : 587,
                fallbackSocket,
                _fallbackOptions.Username?.Trim(),
                _fallbackOptions.Password,
                string.IsNullOrWhiteSpace(_fallbackOptions.FromName) ? "KAF Properties" : _fallbackOptions.FromName.Trim(),
                fallbackFrom?.Trim(),
                fallbackRecipients);
        }

        private sealed record ResolvedSmtpConfig(
            string Host,
            int Port,
            SecureSocketOptions SocketOptions,
            string? Username,
            string? Password,
            string FromName,
            string? FromEmail,
            string? RecipientsRaw);
    }
}
