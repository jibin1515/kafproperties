using System.Text;
using Kafproperties.Application.DTOs.Seo;
using Kafproperties.Web.Helpers;
using Microsoft.AspNetCore.Mvc;

namespace Kafproperties.Web.Controllers
{
    public class RobotsController : Controller
    {
        private readonly SeoSettingsService _seo;

        public RobotsController(SeoSettingsService seo)
        {
            _seo = seo;
        }

        [HttpGet("/robots.txt")]
        public async Task<IActionResult> Index()
        {
            var saved = (await _seo.GetAsync()).Setting(SeoKeys.RobotsTxt);
            var text = string.IsNullOrWhiteSpace(saved) ? SeoSettingsService.DefaultRobots : saved.Replace("\r\n", "\n");
            return Content(text, "text/plain; charset=utf-8", new UTF8Encoding(false));
        }
    }
}
