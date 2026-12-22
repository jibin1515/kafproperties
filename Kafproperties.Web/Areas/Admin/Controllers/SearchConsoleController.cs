using Kafproperties.Web.SearchConsole;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Kafproperties.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize]
    public sealed class SearchConsoleController : Controller
    {
        [HttpGet("/admin/search-console")]
        public IActionResult Index() => View();

        [HttpGet("/admin/search-console/data")]
        public IActionResult Data(string? range = "28d", string? country = "ALL", string? device = "ALL")
        {
            var report = SearchConsoleDemo.Build(range, country, device, DateOnly.FromDateTime(DateTime.UtcNow));
            return Json(report);
        }
    }
}
