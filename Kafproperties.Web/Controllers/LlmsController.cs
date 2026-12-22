using System.Text;
using Kafproperties.Web.Helpers;
using Microsoft.AspNetCore.Mvc;

namespace Kafproperties.Web.Controllers
{
    public class LlmsController : Controller
    {
        private readonly LlmsBuilder _llms;

        public LlmsController(LlmsBuilder llms)
        {
            _llms = llms;
        }

        [HttpGet("/llms.txt")]
        public async Task<IActionResult> Short() => Text(await _llms.ServeAsync(full: false));

        [HttpGet("/llms-full.txt")]
        public async Task<IActionResult> Full() => Text(await _llms.ServeAsync(full: true));

        private IActionResult Text(string body) => Content(body, "text/plain; charset=utf-8", new UTF8Encoding(false));
    }
}
