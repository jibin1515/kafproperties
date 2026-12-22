using Kafproperties.Application.DTOs.Seo;
using Kafproperties.Application.Interfaces;
using Kafproperties.Web.Areas.Admin.Services;
using Kafproperties.Web.Helpers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Kafproperties.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize]
    [Route("admin/seo")]
    public sealed class SeoController : AdminControllerBase
    {
        private readonly ISeoAdminService _seoAdmin;
        private readonly SeoToolsService _tools;
        private readonly SeoSettingsService _settings;
        private readonly PublicPageCatalog _catalog;
        private readonly LlmsBuilder _llms;
        private readonly SeoChecklistService _checklist;

        public SeoController(
            ISeoAdminService seoAdmin,
            SeoToolsService tools,
            SeoSettingsService settings,
            PublicPageCatalog catalog,
            LlmsBuilder llms,
            SeoChecklistService checklist)
        {
            _seoAdmin = seoAdmin;
            _tools = tools;
            _settings = settings;
            _catalog = catalog;
            _llms = llms;
            _checklist = checklist;
        }

        [HttpGet("")]
        public async Task<IActionResult> Index()
        {
            var groups = await _seoAdmin.LoadAllAsync();
            var settings = await _tools.SettingsAsync();
            var rules = await _tools.RulesAsync();
            var redirects = await _tools.RedirectsAsync();

            var hasTracking = settings.ContainsKey(SeoKeys.Ga4)
                || settings.ContainsKey(SeoKeys.Gtm)
                || settings.ContainsKey(SeoKeys.GoogleVerification);

            var checklist = new List<(string Label, bool Done, string Action)>
            {
                ("Review Titles & Meta Descriptions", true, "Titles"),
                ("Configure Sitemap & Indexing Rules", rules.Count >= 0, "Indexing"),
                ("Review robots.txt & AI LLMs Files", true, "Files"),
                ("Configure Analytics / Verification Tags", hasTracking, "Tracking"),
                ("Configure URL Redirects", redirects.Count >= 0, "Redirects"),
                ("Run Live Technical SEO Diagnostic", false, "Checklist")
            };

            ViewBag.Checklist = checklist;
            return View(groups);
        }

        [HttpGet("titles")]
        public async Task<IActionResult> Titles(string? type = null)
        {
            var groups = await _seoAdmin.LoadAllAsync();
            ViewBag.Type = string.IsNullOrWhiteSpace(type) ? (groups.FirstOrDefault()?.Type ?? "pages") : type;
            return View(groups);
        }

        [HttpPost("save")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Save([FromBody] SeoSaveRequest request)
        {
            var row = await _seoAdmin.SaveAsync(request);
            if (row == null)
            {
                return NotFound(new { error = "Record was not found." });
            }

            return Json(new
            {
                issues = row.Issues(),
                status = row.Status()
            });
        }

        [HttpGet("indexing")]
        public async Task<IActionResult> Indexing()
        {
            var pages = await _catalog.GetAsync();
            var settings = await _tools.SettingsAsync();
            ViewBag.Rules = await _tools.RulesAsync();
            ViewBag.Extra = settings.TryGetValue(SeoKeys.SitemapExtra, out var extra) ? extra : string.Empty;
            return View(pages);
        }

        [HttpPost("sitemap-extra")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SitemapExtra(string? extra)
        {
            var error = await _tools.SaveSitemapExtraAsync(extra);
            if (!string.IsNullOrWhiteSpace(error)) SetError(error);
            else SetSuccess("Extra sitemap paths updated.");
            return RedirectToAction(nameof(Indexing));
        }

        public sealed class SeoRulePayload
        {
            public string? Path { get; set; }
            public bool NoIndex { get; set; }
            public bool ExcludeFromSitemap { get; set; }
            public string? Canonical { get; set; }
        }

        [HttpPost("rule")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Rule([FromBody] SeoRulePayload payload)
        {
            var error = await _tools.SaveRuleAsync(payload.Path, payload.NoIndex, payload.ExcludeFromSitemap, payload.Canonical);
            if (!string.IsNullOrWhiteSpace(error))
            {
                return BadRequest(new { error });
            }

            return Json(new { ok = true });
        }

        [HttpGet("redirects")]
        public async Task<IActionResult> Redirects()
        {
            var list = await _tools.RedirectsAsync();
            return View(list);
        }

        [HttpPost("redirect")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RedirectAdd(string? from, string? to, bool permanent = true)
        {
            var error = await _tools.AddRedirectAsync(from, to, permanent);
            if (!string.IsNullOrWhiteSpace(error))
            {
                SetError(error);
            }
            else
            {
                SetSuccess("Redirect rule added.");
            }

            return RedirectToAction(nameof(Redirects));
        }

        [HttpPost("redirect/toggle")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RedirectToggle(int id)
        {
            await _tools.ToggleRedirectAsync(id);
            return RedirectToAction(nameof(Redirects));
        }

        [HttpPost("redirect/delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RedirectDelete(int id)
        {
            await _tools.DeleteRedirectAsync(id);
            SetSuccess("Redirect rule removed.");
            return RedirectToAction(nameof(Redirects));
        }

        [HttpGet("files")]
        public async Task<IActionResult> Files()
        {
            var snap = await _settings.GetAsync();
            var customRobots = snap.Setting(SeoKeys.RobotsTxt);
            var customShort = snap.Setting(SeoKeys.LlmsText);
            var customFull = snap.Setting(SeoKeys.LlmsFullText);

            ViewBag.RobotsIsDefault = string.IsNullOrWhiteSpace(customRobots);
            ViewBag.Robots = string.IsNullOrWhiteSpace(customRobots) ? SeoSettingsService.DefaultRobots : customRobots;

            ViewBag.LlmsShortIsAuto = string.IsNullOrWhiteSpace(customShort);
            ViewBag.LlmsShort = string.IsNullOrWhiteSpace(customShort) ? await _llms.GenerateAsync(false) : customShort;

            ViewBag.LlmsFullIsAuto = string.IsNullOrWhiteSpace(customFull);
            ViewBag.LlmsFull = string.IsNullOrWhiteSpace(customFull) ? await _llms.GenerateAsync(true) : customFull;

            return View();
        }

        [HttpPost("robots")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Robots(string? robots, bool reset = false)
        {
            var error = await _tools.SaveRobotsAsync(reset ? string.Empty : robots);
            if (!string.IsNullOrWhiteSpace(error))
            {
                SetError(error);
            }
            else
            {
                SetSuccess(reset ? "robots.txt reset to automatic default." : "robots.txt updated.");
            }

            return RedirectToAction(nameof(Files));
        }

        [HttpPost("llms")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Llms(string which, string? text, bool reset = false)
        {
            var key = string.Equals(which, "full", StringComparison.OrdinalIgnoreCase)
                ? SeoKeys.LlmsFullText
                : SeoKeys.LlmsText;

            await _tools.SetManyAsync(new Dictionary<string, string?>
            {
                [key] = reset ? string.Empty : (text ?? string.Empty).Replace("\r\n", "\n").Trim()
            });

            SetSuccess(reset ? "LLMs file reset to automatic generation." : "LLMs file updated.");
            return RedirectToAction(nameof(Files));
        }

        [HttpGet("tracking")]
        public async Task<IActionResult> Tracking()
        {
            var map = await _tools.SettingsAsync();
            return View(map);
        }

        [HttpPost("tracking")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Tracking(string? ga4, string? gtm, string? ads, string? pixel, string? google, string? bing)
        {
            var error = await _tools.SaveTrackingAsync(ga4, gtm, ads, pixel, google, bing);
            if (!string.IsNullOrWhiteSpace(error))
            {
                SetError(error);
            }
            else
            {
                SetSuccess("Tracking & verification settings saved.");
            }

            return RedirectToAction(nameof(Tracking));
        }

        [HttpGet("checklist")]
        public IActionResult Checklist()
        {
            return View(null);
        }

        [HttpPost("checklist")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChecklistRun()
        {
            var host = $"{Request.Scheme}://{Request.Host.Value}";
            var result = await _checklist.RunAsync(host, Request.IsHttps);
            return View("Checklist", result);
        }
    }
}
