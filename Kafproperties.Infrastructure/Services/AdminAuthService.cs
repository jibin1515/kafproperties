using System.Security.Cryptography;
using System.Text;
using Kafproperties.Application.Services;
using Kafproperties.Domain.Entities;
using Kafproperties.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace Kafproperties.Infrastructure.Services
{
    public class AdminAuthService : IAdminAuthService
    {
        private const int SaltSize = 16;
        private const int KeySize = 32;
        private const int Pbkdf2Iterations = 100_000;

        private readonly KafpropertiesDbContext _dbContext;
        private readonly IConfiguration _configuration;

        public AdminAuthService(KafpropertiesDbContext dbContext, IConfiguration configuration)
        {
            _dbContext = dbContext;
            _configuration = configuration;
        }

        public async Task<AdminAuthResult> ValidateCredentialsAsync(string email, string password, CancellationToken cancellationToken = default)
        {
            var normalizedEmail = NormalizeEmail(email);
            if (string.IsNullOrEmpty(normalizedEmail) || string.IsNullOrEmpty(password))
            {
                return new AdminAuthResult(false, string.Empty, string.Empty);
            }

            var account = await _dbContext.AdminAccounts
                .AsNoTracking()
                .FirstOrDefaultAsync(a => a.Email == normalizedEmail, cancellationToken);

            if (account is not null)
            {
                if (!account.IsActive) return new AdminAuthResult(false, string.Empty, string.Empty);

                var isMatch = VerifyHash(password, account.PasswordHash, account.PasswordSalt);
                return isMatch
                    ? new AdminAuthResult(true, account.Email, account.DisplayName)
                    : new AdminAuthResult(false, string.Empty, string.Empty);
            }

            var configuredEmail = NormalizeEmail(_configuration["AdminAuth:Email"]);
            var configuredPassword = _configuration["AdminAuth:Password"] ?? string.Empty;
            var configuredDisplayName = _configuration["AdminAuth:DisplayName"] ?? "KAF Properties Administrator";

            if (string.Equals(normalizedEmail, configuredEmail, StringComparison.OrdinalIgnoreCase)
                && !string.IsNullOrEmpty(configuredPassword)
                && FixedTimeEquals(password, configuredPassword))
            {
                return new AdminAuthResult(true, configuredEmail, configuredDisplayName);
            }

            return new AdminAuthResult(false, string.Empty, string.Empty);
        }

        public async Task<ChangePasswordResult> ChangePasswordAsync(
            string email,
            string currentPassword,
            string newPassword,
            CancellationToken cancellationToken = default)
        {
            var configuredEmail = NormalizeEmail(_configuration["AdminAuth:Email"]);
            var normalizedEmail = NormalizeEmail(email);
            if (string.IsNullOrEmpty(normalizedEmail)) normalizedEmail = configuredEmail;
            if (string.IsNullOrEmpty(normalizedEmail)) return new ChangePasswordResult(false, "Unable to determine admin account.");

            var account = await _dbContext.AdminAccounts.FirstOrDefaultAsync(a => a.Email == normalizedEmail, cancellationToken);

            if (account is not null)
            {
                if (!account.IsActive || !VerifyHash(currentPassword, account.PasswordHash, account.PasswordSalt))
                {
                    return new ChangePasswordResult(false, "Current password is incorrect.");
                }
            }
            else
            {
                var configuredPassword = _configuration["AdminAuth:Password"] ?? string.Empty;
                if (!string.Equals(normalizedEmail, configuredEmail, StringComparison.OrdinalIgnoreCase)
                    || string.IsNullOrEmpty(configuredPassword)
                    || !FixedTimeEquals(currentPassword, configuredPassword))
                {
                    return new ChangePasswordResult(false, "Current password is incorrect.");
                }
            }

            if (FixedTimeEquals(currentPassword, newPassword))
            {
                return new ChangePasswordResult(false, "New password must be different from your current password.");
            }

            CreateHash(newPassword, out var hash, out var salt);
            var utcNow = DateTime.UtcNow;

            if (account is null)
            {
                var displayName = _configuration["AdminAuth:DisplayName"] ?? "KAF Properties Administrator";
                _dbContext.AdminAccounts.Add(new AdminAccount
                {
                    Email = normalizedEmail,
                    DisplayName = displayName,
                    PasswordHash = hash,
                    PasswordSalt = salt,
                    PasswordChangedDate = utcNow,
                    IsActive = true
                });
            }
            else
            {
                account.PasswordHash = hash;
                account.PasswordSalt = salt;
                account.PasswordChangedDate = utcNow;
                account.UpdatedDate = utcNow;
            }

            await _dbContext.SaveChangesAsync(cancellationToken);
            return new ChangePasswordResult(true);
        }

        private static string NormalizeEmail(string? email) =>
            (email ?? string.Empty).Trim().ToLowerInvariant();

        private static void CreateHash(string password, out string hashBase64, out string saltBase64)
        {
            var salt = RandomNumberGenerator.GetBytes(SaltSize);
            var hash = Rfc2898DeriveBytes.Pbkdf2(password, salt, Pbkdf2Iterations, HashAlgorithmName.SHA256, KeySize);
            saltBase64 = Convert.ToBase64String(salt);
            hashBase64 = Convert.ToBase64String(hash);
        }

        private static bool VerifyHash(string password, string hashBase64, string saltBase64)
        {
            try
            {
                var salt = Convert.FromBase64String(saltBase64);
                var expectedHash = Convert.FromBase64String(hashBase64);
                var actualHash = Rfc2898DeriveBytes.Pbkdf2(password, salt, Pbkdf2Iterations, HashAlgorithmName.SHA256, expectedHash.Length);
                return CryptographicOperations.FixedTimeEquals(actualHash, expectedHash);
            }
            catch (FormatException)
            {
                return false;
            }
        }

        private static bool FixedTimeEquals(string left, string right) =>
            CryptographicOperations.FixedTimeEquals(Encoding.UTF8.GetBytes(left), Encoding.UTF8.GetBytes(right));
    }
}
