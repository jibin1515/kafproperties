using Kafproperties.Application.Interfaces;
using Microsoft.AspNetCore.Hosting;

namespace Kafproperties.Infrastructure.Services
{
    public class LocalFileStorageService : IFileStorageService
    {
        private static readonly HashSet<string> ImageExtensions = new(StringComparer.OrdinalIgnoreCase)
        {
            ".jpg", ".jpeg", ".png", ".gif", ".webp", ".svg", ".avif"
        };

        private static readonly HashSet<string> VideoExtensions = new(StringComparer.OrdinalIgnoreCase)
        {
            ".mp4", ".webm", ".ogg"
        };

        private readonly string _webRootPath;

        public LocalFileStorageService(IWebHostEnvironment environment)
        {
            _webRootPath = string.IsNullOrWhiteSpace(environment.WebRootPath)
                ? Path.Combine(environment.ContentRootPath, "wwwroot")
                : environment.WebRootPath;
        }

        public bool IsAllowedImage(string fileName) =>
            ImageExtensions.Contains(Path.GetExtension(fileName));

        public bool IsAllowedVideo(string fileName) =>
            VideoExtensions.Contains(Path.GetExtension(fileName));

        public async Task<string> SaveFileAsync(Stream fileStream, string originalFileName, string subFolder, CancellationToken cancellationToken = default)
        {
            var safeFolder = new string(subFolder.Where(c => char.IsLetterOrDigit(c) || c == '-' || c == '_').ToArray());
            if (string.IsNullOrWhiteSpace(safeFolder)) safeFolder = "general";

            var extension = Path.GetExtension(originalFileName).ToLowerInvariant();
            if (!ImageExtensions.Contains(extension) && !VideoExtensions.Contains(extension))
            {
                throw new InvalidOperationException($"Unsupported file type: {extension}");
            }

            var uploadsFolder = Path.Combine(_webRootPath, "uploads", safeFolder);
            Directory.CreateDirectory(uploadsFolder);

            var uniqueName = $"{Guid.NewGuid():N}{extension}";
            var fullPath = Path.Combine(uploadsFolder, uniqueName);

            await using var output = new FileStream(fullPath, FileMode.Create, FileAccess.Write, FileShare.None);
            await fileStream.CopyToAsync(output, cancellationToken);

            return $"/uploads/{safeFolder}/{uniqueName}";
        }

        public void DeleteFile(string? relativeWebPath)
        {
            if (string.IsNullOrWhiteSpace(relativeWebPath)) return;

            var trimmed = relativeWebPath.Trim().TrimStart('~').TrimStart('/');
            if (!trimmed.StartsWith("uploads/", StringComparison.OrdinalIgnoreCase)) return;

            var uploadsRoot = Path.GetFullPath(Path.Combine(_webRootPath, "uploads"));
            var fullPath = Path.GetFullPath(Path.Combine(_webRootPath, trimmed.Replace('/', Path.DirectorySeparatorChar)));

            if (!fullPath.StartsWith(uploadsRoot + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase)) return;
            if (File.Exists(fullPath)) File.Delete(fullPath);
        }
    }
}
