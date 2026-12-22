using Kafproperties.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Kafproperties.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize]
    public abstract class AdminControllerBase : Controller
    {
        protected void SetSuccess(string message) => TempData["Success"] = message;

        protected void SetError(string message) => TempData["Error"] = message;

        protected IActionResult RedirectToAdmin(string action = "Index", object? routeValues = null)
        {
            var values = routeValues is not null
                ? new Microsoft.AspNetCore.Routing.RouteValueDictionary(routeValues)
                : new Microsoft.AspNetCore.Routing.RouteValueDictionary();
            values["area"] = "Admin";
            return RedirectToAction(action, ControllerContext.ActionDescriptor.ControllerName, values);
        }

        protected static string? CleanAlt(string? value) =>
            string.IsNullOrWhiteSpace(value) ? null : value.Trim();

        protected async Task<(bool Ok, string? Path, string? Error)> ProcessUploadedImageAsync(
            IFileStorageService storage,
            IFormFile? file,
            string? existingPath,
            bool removeImage,
            string subFolder,
            string fieldLabel = "Image",
            CancellationToken cancellationToken = default)
        {
            if (file is { Length: > 0 })
            {
                if (!storage.IsAllowedImage(file.FileName))
                {
                    return (false, existingPath, $"{fieldLabel}: only valid image files (.jpg, .jpeg, .png, .webp, .gif, .svg) are allowed.");
                }

                await using var stream = file.OpenReadStream();
                var savedPath = await storage.SaveFileAsync(stream, file.FileName, subFolder, cancellationToken);
                if (!string.IsNullOrWhiteSpace(existingPath) && !string.Equals(existingPath, savedPath, StringComparison.OrdinalIgnoreCase))
                {
                    storage.DeleteFile(existingPath);
                }

                return (true, savedPath, null);
            }

            if (removeImage)
            {
                if (!string.IsNullOrWhiteSpace(existingPath))
                {
                    storage.DeleteFile(existingPath);
                }

                return (true, null, null);
            }

            return (true, existingPath, null);
        }

        protected async Task<(bool Ok, string? Path, string? Error)> ProcessUploadedMediaAsync(
            IFileStorageService storage,
            IFormFile? file,
            string? existingPath,
            bool removeMedia,
            string mediaType,
            string subFolder,
            string fieldLabel = "Media",
            CancellationToken cancellationToken = default)
        {
            var isVideo = string.Equals(mediaType, "Video", StringComparison.OrdinalIgnoreCase);

            if (file is { Length: > 0 })
            {
                var valid = isVideo ? storage.IsAllowedVideo(file.FileName) : storage.IsAllowedImage(file.FileName);
                if (!valid)
                {
                    var expected = isVideo
                        ? "video files (.mp4, .webm, .ogg, .mov)"
                        : "image files (.jpg, .jpeg, .png, .webp, .gif, .svg)";
                    return (false, existingPath, $"{fieldLabel}: only valid {expected} are allowed for {mediaType}.");
                }

                await using var stream = file.OpenReadStream();
                var savedPath = await storage.SaveFileAsync(stream, file.FileName, subFolder, cancellationToken);
                if (!string.IsNullOrWhiteSpace(existingPath) && !string.Equals(existingPath, savedPath, StringComparison.OrdinalIgnoreCase))
                {
                    storage.DeleteFile(existingPath);
                }

                return (true, savedPath, null);
            }

            if (removeMedia)
            {
                if (!string.IsNullOrWhiteSpace(existingPath))
                {
                    storage.DeleteFile(existingPath);
                }

                return (true, null, null);
            }

            return (true, existingPath, null);
        }
    }
}
