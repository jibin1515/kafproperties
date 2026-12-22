namespace Kafproperties.Application.Services
{
    public sealed record AdminAuthResult(bool Succeeded, string Email, string DisplayName);
    public sealed record ChangePasswordResult(bool Succeeded, string? ErrorMessage = null);

    public interface IAdminAuthService
    {
        Task<AdminAuthResult> ValidateCredentialsAsync(string email, string password, CancellationToken cancellationToken = default);
        Task<ChangePasswordResult> ChangePasswordAsync(string email, string currentPassword, string newPassword, CancellationToken cancellationToken = default);
    }
}
