using Kafproperties.Domain.Entities;

namespace Kafproperties.Application.Interfaces
{
    public interface IEmailNotificationService
    {
        Task SendContactInquiryAlertAsync(ContactInquiry inquiry, string? fallbackAdminEmail, CancellationToken cancellationToken = default);
    }
}
