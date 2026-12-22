using Kafproperties.Web.Helpers;
using Kafproperties.Web.PageSpeed;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Kafproperties.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize]
    public sealed class PageSpeedController : Controller
    {
        private readonly PageSpeedService _service;
        private readonly PublicPageCatalog _catalog;

        public PageSpeedController(PageSpeedService service, PublicPageCatalog catalog)
        {
            _service = service;
            _catalog = catalog;
        }

        [HttpGet("/admin/pagespeed")]
        public async Task<IActionResult> Index()
        {
            var listed = await _catalog.GetListedAsync();
            ViewBag.SiteUrl = _service.SiteUrl;
            ViewBag.HasApiKey = _service.HasApiKey;
            ViewBag.Pages = listed.Select(p => (p.Path, p.Title)).ToList();
            return View();
        }

        [HttpGet("/admin/pagespeed/run")]
        public async Task<IActionResult> Run(string? url, string? strategy = "mobile", bool refresh = false, CancellationToken ct = default)
        {
            if (!_service.TryResolveUrl(url, out var resolvedUrl, out var error))
            {
                return BadRequest(new { error });
            }

            var normalizedStrategy = string.Equals(strategy, "desktop", StringComparison.OrdinalIgnoreCase)
                ? "desktop"
                : "mobile";

            try
            {
                var run = await _service.RunAsync(resolvedUrl, normalizedStrategy, refresh, ct);
                return Json(new
                {
                    report = run.Report,
                    ranAt = run.RanAtUtc,
                    cached = run.Cached
                });
            }
            catch (Exception ex)
            {
                return StatusCode(502, new { error = ex.Message });
            }
        }
    }
}
