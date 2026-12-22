using Kafproperties.Application.DTOs.Social;
using Kafproperties.Application.Interfaces;
using Kafproperties.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Kafproperties.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize]
    [Route("admin/social")]
    public sealed class SocialController : AdminControllerBase
    {
        private readonly ISocialService _social;

        public SocialController(ISocialService social)
        {
            _social = social;
        }

        [HttpGet("")]
        public async Task<IActionResult> Index(string? section = null)
        {
            var sections = await _social.GetSectionsSummaryAsync();
            var selectedSection = !string.IsNullOrWhiteSpace(section)
                ? section
                : sections.FirstOrDefault().Name;

            var pages = await _social.GetPagesAsync(selectedSection);
            var settings = await _social.GetSettingsAsync();

            ViewBag.Sections = sections;
            ViewBag.Section = selectedSection;
            ViewBag.FacebookReady = await _social.IsFacebookConfiguredAsync();
            ViewBag.DefaultImage = settings.TryGetValue(SocialSetting.OgDefaultImage, out var img) ? img : string.Empty;
            return View(pages);
        }

        [HttpGet("settings")]
        public async Task<IActionResult> Settings()
        {
            var settings = await _social.GetSettingsAsync();
            ViewBag.HasSecret = settings.TryGetValue(SocialSetting.FacebookAppSecret, out var secret) && !string.IsNullOrWhiteSpace(secret);
            return View(settings);
        }

        [HttpPost("settings")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Settings(string? siteName, string? twitter, string? appId, string? appSecret)
        {
            var error = await _social.SaveSettingsAsync(siteName, twitter, appId, appSecret);
            if (!string.IsNullOrWhiteSpace(error))
            {
                SetError(error);
            }
            else
            {
                SetSuccess("Social defaults and identity settings saved.");
            }

            return RedirectToAction(nameof(Settings));
        }

        [HttpPost("save")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Save([FromBody] SocialSaveRequest request)
        {
            var error = await _social.SaveAsync(request);
            if (!string.IsNullOrWhiteSpace(error))
            {
                return BadRequest(new { error });
            }

            return Json(new { ok = true });
        }

        [HttpPost("image")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UploadImage(string? path, IFormFile? file)
        {
            if (file == null || file.Length == 0)
            {
                return BadRequest(new { error = "Select an image file first." });
            }

            try
            {
                await using var stream = file.OpenReadStream();
                var result = await _social.SaveImageAsync(path ?? string.Empty, stream, file.Length, file.FileName);
                return Json(new { url = result.Url, width = result.Width, height = result.Height, warnings = result.Warnings });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        [HttpPost("image/remove")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RemoveImage([FromBody] SocialPathRequest request)
        {
            await _social.RemoveImageAsync(request.Path ?? string.Empty);
            return Json(new { ok = true });
        }

        [HttpPost("reset")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Reset([FromBody] SocialPathRequest request)
        {
            await _social.ResetAsync(request.Path ?? string.Empty);
            return Json(new { ok = true });
        }

        [HttpPost("refresh")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Refresh([FromBody] SocialPathRequest request)
        {
            var baseUrl = $"{Request.Scheme}://{Request.Host.Value}";
            var message = await _social.RefreshFacebookAsync(request.Path ?? string.Empty, baseUrl);
            return Json(new { message });
        }
    }
}
