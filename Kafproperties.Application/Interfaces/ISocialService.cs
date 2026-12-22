using Kafproperties.Application.DTOs.Social;
using Kafproperties.Domain.Entities;

namespace Kafproperties.Application.Interfaces
{
    public interface ISocialService
    {
        Task<List<SocialPageVm>> GetPagesAsync(string? section = null);
        Task<List<(string Name, int Count, int Custom)>> GetSectionsSummaryAsync();
        Task<string?> SaveAsync(SocialSaveRequest request);
        Task<SocialImageResult> SaveImageAsync(string path, Stream stream, long length, string fileName);
        Task RemoveImageAsync(string path);
        Task ResetAsync(string path);
        Task<Dictionary<string, string>> GetSettingsAsync();
        Task<string?> SaveSettingsAsync(string? siteName, string? twitter, string? appId, string? appSecret);
        Task<bool> IsFacebookConfiguredAsync();
        Task<string> RefreshFacebookAsync(string path, string? siteBaseUrl = null);
        Task<SeoSocial?> GetSocialForPathAsync(string path);
    }
}
