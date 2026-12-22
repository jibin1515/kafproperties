using System.Text.RegularExpressions;
using Kafproperties.Application.DTOs.Social;
using Kafproperties.Application.Helpers;
using Kafproperties.Application.Interfaces;
using Kafproperties.Domain.Entities;
using Kafproperties.Infrastructure.Persistence;
using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Kafproperties.Infrastructure.Services
{
    public class SocialService : ISocialService
    {
        public const string DefaultImageKey = "*default*";

        private readonly KafpropertiesDbContext _context;
        private readonly ISeoAdminService _seoAdminService;
        private readonly IWebHostEnvironment _env;
        private readonly ILogger<SocialService> _log;
        private static readonly HttpClient _http = new() { Timeout = TimeSpan.FromSeconds(15) };

        public SocialService(
            KafpropertiesDbContext context,
            ISeoAdminService seoAdminService,
            IWebHostEnvironment env,
            ILogger<SocialService> log)
        {
            _context = context;
            _seoAdminService = seoAdminService;
            _env = env;
            _log = log;
        }

        public static string NormalizePath(string? path)
        {
            if (string.IsNullOrWhiteSpace(path)) return "/";
            var clean = path.Trim();
            if (!clean.StartsWith('/')) clean = "/" + clean;
            clean = clean.TrimEnd('/');
            return string.IsNullOrEmpty(clean) ? "/" : clean.ToLowerInvariant();
        }

        public async Task<List<SocialPageVm>> GetPagesAsync(string? section = null)
        {
            var savedSocials = (await _context.SeoSocials.AsNoTracking().ToListAsync())
                .GroupBy(s => NormalizePath(s.Path), StringComparer.OrdinalIgnoreCase)
                .ToDictionary(g => g.Key, g => g.First(), StringComparer.OrdinalIgnoreCase);

            var seoGroups = await _seoAdminService.LoadAllAsync();
            var pages = new List<SocialPageVm>();

            foreach (var group in seoGroups)
            {
                foreach (var row in group.Rows)
                {
                    var key = NormalizePath(row.Path);
                    savedSocials.TryGetValue(key, out var saved);

                    pages.Add(new SocialPageVm
                    {
                        Section = group.Label,
                        Path = row.Path,
                        Name = row.Name,
                        Saved = saved,
                        DefaultTitle = !string.IsNullOrWhiteSpace(row.EffectiveTitle) ? row.EffectiveTitle : row.Name,
                        DefaultDescription = !string.IsNullOrWhiteSpace(row.EffectiveDescription) ? row.EffectiveDescription : string.Empty
                    });
                }
            }

            if (!string.IsNullOrWhiteSpace(section))
            {
                return pages.Where(p => string.Equals(p.Section, section, StringComparison.OrdinalIgnoreCase)).ToList();
            }

            return pages;
        }

        public async Task<List<(string Name, int Count, int Custom)>> GetSectionsSummaryAsync()
        {
            var pages = await GetPagesAsync();
            return pages.GroupBy(p => p.Section)
                .Select(g => (Name: g.Key, Count: g.Count(), Custom: g.Count(x => x.HasCustom)))
                .ToList();
        }

        public static string? CleanUrl(string? value)
        {
            value = Regex.Replace(value ?? string.Empty, @"\s+", " ").Trim();
            if (value.Length == 0) return string.Empty;
            if (value.Length > 500 || value.IndexOfAny([' ', '<', '>', '"']) >= 0) return null;
            if (value.StartsWith('/') && !value.StartsWith("//")) return value;
            return Uri.TryCreate(value, UriKind.Absolute, out var u) && (u.Scheme is "http" or "https") ? value : null;
        }

        public async Task<string?> SaveAsync(SocialSaveRequest request)
        {
            var key = NormalizePath(request.Path);
            var cleanUrl = CleanUrl(request.Url);
            if (cleanUrl == null)
            {
                return "The website address must be a full https:// address or a path starting with /.";
            }

            static string? Truncate(string? v, int max)
            {
                v = Regex.Replace(v ?? string.Empty, @"\s+", " ").Trim();
                return v.Length == 0 ? null : v.Length > max ? v[..max] : v;
            }

            var row = await _context.SeoSocials.FirstOrDefaultAsync(s => s.Path == key);
            var isNew = row == null;
            row ??= new SeoSocial { Path = key };

            row.Title = Truncate(request.Title, 200);
            row.Description = Truncate(request.Description, 500);
            row.Url = string.IsNullOrEmpty(cleanUrl) ? null : cleanUrl;
            row.UpdatedAt = DateTime.UtcNow;

            var isEmpty = string.IsNullOrWhiteSpace(row.Title)
                       && string.IsNullOrWhiteSpace(row.Description)
                       && string.IsNullOrWhiteSpace(row.Image)
                       && string.IsNullOrWhiteSpace(row.Url);

            if (isNew)
            {
                if (!isEmpty) _context.SeoSocials.Add(row);
            }
            else if (isEmpty)
            {
                _context.SeoSocials.Remove(row);
            }
            else
            {
                _context.SeoSocials.Update(row);
            }

            await _context.SaveChangesAsync();
            return null;
        }

        public async Task<SocialImageResult> SaveImageAsync(string path, Stream stream, long length, string fileName)
        {
            var (width, height, ext) = SocialImageHelper.ReadDimensions(stream);
            var check = SocialImageHelper.Validate(width, height, length, ext);
            if (!check.Ok)
            {
                throw new InvalidOperationException(string.Join(" ", check.Errors));
            }

            var webRoot = GetWebRoot();
            var uploadDir = Path.Combine(webRoot, "uploads", "social");
            Directory.CreateDirectory(uploadDir);

            var savedFileName = $"{Guid.NewGuid():N}{ext}";
            var physicalPath = Path.Combine(uploadDir, savedFileName);

            if (stream.CanSeek) stream.Position = 0;
            await using (var fileStream = new FileStream(physicalPath, FileMode.Create))
            {
                await stream.CopyToAsync(fileStream);
            }

            var relativePath = $"/uploads/social/{savedFileName}";

            if (path == DefaultImageKey)
            {
                var setting = await _context.SocialSettings.FirstOrDefaultAsync(s => s.Key == SocialSetting.OgDefaultImage);
                var old = setting?.Value;

                if (setting == null)
                {
                    _context.SocialSettings.Add(new SocialSetting
                    {
                        Key = SocialSetting.OgDefaultImage,
                        Value = relativePath,
                        UpdatedAt = DateTime.UtcNow
                    });
                }
                else
                {
                    setting.Value = relativePath;
                    setting.UpdatedAt = DateTime.UtcNow;
                }

                await _context.SaveChangesAsync();
                DeletePhysicalFile(old);
            }
            else
            {
                var key = NormalizePath(path);
                var row = await _context.SeoSocials.FirstOrDefaultAsync(s => s.Path == key);
                var old = row?.Image;

                if (row == null)
                {
                    _context.SeoSocials.Add(new SeoSocial
                    {
                        Path = key,
                        Image = relativePath,
                        ImageWidth = width,
                        ImageHeight = height,
                        CreatedAt = DateTime.UtcNow,
                        UpdatedAt = DateTime.UtcNow
                    });
                }
                else
                {
                    row.Image = relativePath;
                    row.ImageWidth = width;
                    row.ImageHeight = height;
                    row.UpdatedAt = DateTime.UtcNow;
                }

                await _context.SaveChangesAsync();
                DeletePhysicalFile(old);
            }

            return new SocialImageResult(relativePath + "?v=" + DateTime.UtcNow.Ticks, width, height, check.Warnings);
        }

        public async Task RemoveImageAsync(string path)
        {
            if (path == DefaultImageKey)
            {
                var setting = await _context.SocialSettings.FirstOrDefaultAsync(s => s.Key == SocialSetting.OgDefaultImage);
                if (setting != null)
                {
                    DeletePhysicalFile(setting.Value);
                    setting.Value = null;
                    setting.UpdatedAt = DateTime.UtcNow;
                    await _context.SaveChangesAsync();
                }
                return;
            }

            var key = NormalizePath(path);
            var row = await _context.SeoSocials.FirstOrDefaultAsync(s => s.Path == key);
            if (row == null) return;

            DeletePhysicalFile(row.Image);
            row.Image = null;
            row.ImageWidth = null;
            row.ImageHeight = null;
            row.UpdatedAt = DateTime.UtcNow;

            var isEmpty = string.IsNullOrWhiteSpace(row.Title)
                       && string.IsNullOrWhiteSpace(row.Description)
                       && string.IsNullOrWhiteSpace(row.Url);

            if (isEmpty) _context.SeoSocials.Remove(row);
            await _context.SaveChangesAsync();
        }

        public async Task ResetAsync(string path)
        {
            var key = NormalizePath(path);
            var row = await _context.SeoSocials.FirstOrDefaultAsync(s => s.Path == key);
            if (row != null)
            {
                DeletePhysicalFile(row.Image);
                _context.SeoSocials.Remove(row);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<Dictionary<string, string>> GetSettingsAsync()
        {
            var list = await _context.SocialSettings.AsNoTracking().ToListAsync();
            return list.ToDictionary(s => s.Key, s => s.Value ?? string.Empty, StringComparer.OrdinalIgnoreCase);
        }

        public async Task<string?> SaveSettingsAsync(string? siteName, string? twitter, string? appId, string? appSecret)
        {
            static string Clean(string? v) => Regex.Replace(v ?? string.Empty, @"\s+", " ").Trim();
            siteName = Clean(siteName);
            twitter = Clean(twitter).TrimStart('@');
            appId = Clean(appId);
            appSecret = Clean(appSecret);

            if (twitter.Length > 0 && !Regex.IsMatch(twitter, @"^[A-Za-z0-9_]{1,15}$"))
                return "The X (Twitter) handle must contain letters, numbers, and _ only (up to 15 characters).";
            if (appId.Length > 0 && !Regex.IsMatch(appId, @"^[0-9]{6,25}$"))
                return "The Facebook App ID must be numeric (6 to 25 digits).";
            if (appSecret.Length > 0 && !Regex.IsMatch(appSecret, @"^[A-Za-z0-9]{16,64}$"))
                return "The Facebook App secret must contain letters and numbers (16 to 64 characters).";

            var settingsDict = await _context.SocialSettings.ToDictionaryAsync(s => s.Key, StringComparer.OrdinalIgnoreCase);

            void SetValue(string key, string? val)
            {
                if (settingsDict.TryGetValue(key, out var existing))
                {
                    existing.Value = val;
                    existing.UpdatedAt = DateTime.UtcNow;
                }
                else
                {
                    _context.SocialSettings.Add(new SocialSetting { Key = key, Value = val, UpdatedAt = DateTime.UtcNow });
                }
            }

            SetValue(SocialSetting.OgSiteName, siteName);
            SetValue(SocialSetting.TwitterHandle, twitter);
            SetValue(SocialSetting.FacebookAppId, appId);

            if (appSecret.Length > 0 || appId.Length == 0) SetValue(SocialSetting.FacebookAppSecret, appSecret);

            await _context.SaveChangesAsync();
            return null;
        }

        public async Task<bool> IsFacebookConfiguredAsync()
        {
            var settings = await GetSettingsAsync();
            return !string.IsNullOrWhiteSpace(settings.GetValueOrDefault(SocialSetting.FacebookAppId))
                && !string.IsNullOrWhiteSpace(settings.GetValueOrDefault(SocialSetting.FacebookAppSecret));
        }

        public async Task<string> RefreshFacebookAsync(string path, string? siteBaseUrl = null)
        {
            var settings = await GetSettingsAsync();
            var appId = settings.GetValueOrDefault(SocialSetting.FacebookAppId);
            var appSecret = settings.GetValueOrDefault(SocialSetting.FacebookAppSecret);

            if (string.IsNullOrWhiteSpace(appId) || string.IsNullOrWhiteSpace(appSecret))
                return "Facebook App ID and App Secret are not configured (Defaults & Platforms).";

            var siteUrl = string.IsNullOrWhiteSpace(siteBaseUrl) ? $"https://{SeoDefaults.Host}" : siteBaseUrl.TrimEnd('/');
            var fullUrl = siteUrl + NormalizePath(path);

            try
            {
                var request = new HttpRequestMessage(HttpMethod.Post, "https://graph.facebook.com/v19.0/")
                {
                    Content = new FormUrlEncodedContent(new Dictionary<string, string>
                    {
                        ["id"] = fullUrl,
                        ["scrape"] = "true",
                        ["access_token"] = $"{appId}|{appSecret}"
                    })
                };

                using var response = await _http.SendAsync(request);
                return response.IsSuccessStatusCode
                    ? "Facebook has successfully re-scraped this page preview."
                    : $"Facebook answered with HTTP {(int)response.StatusCode}. Check your App ID & Secret.";
            }
            catch (Exception ex)
            {
                _log.LogWarning(ex, "Facebook refresh failed for {Url}", fullUrl);
                return "Could not reach Facebook. Please check network connection.";
            }
        }

        public async Task<SeoSocial?> GetSocialForPathAsync(string path)
        {
            var key = NormalizePath(path);
            return await _context.SeoSocials.AsNoTracking().FirstOrDefaultAsync(s => s.Path == key);
        }

        private void DeletePhysicalFile(string? relativePath)
        {
            if (string.IsNullOrWhiteSpace(relativePath)) return;
            try
            {
                var clean = relativePath.TrimStart('/').Replace('/', Path.DirectorySeparatorChar);
                var full = Path.Combine(GetWebRoot(), clean);
                if (File.Exists(full)) File.Delete(full);
            }
            catch (Exception ex)
            {
                _log.LogWarning(ex, "Could not delete old social preview image {Path}", relativePath);
            }
        }

        private string GetWebRoot() =>
            string.IsNullOrWhiteSpace(_env.WebRootPath)
                ? Path.Combine(_env.ContentRootPath, "wwwroot")
                : _env.WebRootPath;
    }
}
