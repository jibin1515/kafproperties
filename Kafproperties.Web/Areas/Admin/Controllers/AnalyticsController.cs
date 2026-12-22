using Kafproperties.Application.Analytics;
using Kafproperties.Web.Analytics;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Kafproperties.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize]
    public sealed class AnalyticsController : Controller
    {
        private readonly AnalyticsReportService _reports;

        public AnalyticsController(AnalyticsReportService reports)
        {
            _reports = reports;
        }

        [HttpGet("/admin/visits")]
        public IActionResult Visits()
        {
            ViewBag.Configured = _reports.IsConfigured;
            ViewBag.TimeZone = _reports.TimeZoneId;
            return View();
        }

        [HttpGet("/admin/analytics/data")]
        public async Task<IActionResult> Data(
            string? range = "month",
            int hf = 0,
            int ht = 24,
            int rows = 0,
            int skip = 0,
            bool bots = false,
            bool fresh = false,
            CancellationToken ct = default)
        {
            var loaded = await _reports.LoadAsync(range, hf, ht, fresh, ct);
            var report = AnalyticsReportBuilder.Build(loaded.Data, loaded.Query);
            VisitPage? visitPage = rows > 0
                ? AnalyticsReportBuilder.Rows(loaded.Data, loaded.Query, bots, Math.Max(0, skip), Math.Clamp(rows, 1, 5000))
                : null;

            return Json(new
            {
                configured = _reports.IsConfigured,
                timeZone = _reports.TimeZoneId,
                stale = loaded.Stale,
                generatedAt = loaded.GeneratedAt,
                report,
                visits = visitPage
            });
        }

        [HttpGet("/admin/analytics/visits")]
        public async Task<IActionResult> VisitsData(
            string? range = "month",
            int hf = 0,
            int ht = 24,
            int skip = 0,
            int take = 20,
            bool bots = false,
            CancellationToken ct = default)
        {
            var loaded = await _reports.LoadAsync(range, hf, ht, false, ct);
            var visitPage = AnalyticsReportBuilder.Rows(loaded.Data, loaded.Query, bots, Math.Max(0, skip), Math.Clamp(take, 1, 5000));
            return Json(visitPage);
        }
    }
}
