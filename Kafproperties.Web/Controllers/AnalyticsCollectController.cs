using System.Text.Json;
using Kafproperties.Web.Analytics;
using Microsoft.AspNetCore.Mvc;

namespace Kafproperties.Web.Controllers
{
    public sealed class AnalyticsCollectController : Controller
    {
        private const int MaxBody = 4096;
        private readonly AnalyticsIngestService _ingest;

        public AnalyticsCollectController(AnalyticsIngestService ingest)
        {
            _ingest = ingest;
        }

        [HttpPost("/t")]
        [IgnoreAntiforgeryToken]
        [RequestSizeLimit(MaxBody)]
        public async Task<IActionResult> Collect(CancellationToken ct)
        {
            try
            {
                if (!_ingest.Enabled || !SameSite(Request)) return NoContent();
                if (Request.ContentLength is null or 0 or > MaxBody) return NoContent();

                var payload = await JsonSerializer.DeserializeAsync<CollectPayload>(Request.Body, cancellationToken: ct);
                if (payload != null) _ingest.Handle(HttpContext, payload);
            }
            catch (Exception ex) when (ex is JsonException or OperationCanceledException or BadHttpRequestException) { }

            Response.Headers.CacheControl = "no-store";
            return NoContent();
        }

        private static bool SameSite(HttpRequest req)
        {
            var fetchSite = req.Headers["Sec-Fetch-Site"].ToString();
            if (fetchSite.Length > 0 && fetchSite is not ("same-origin" or "same-site")) return false;

            var origin = req.Headers.Origin.ToString();
            if (origin.Length == 0) return true;
            return Uri.TryCreate(origin, UriKind.Absolute, out var o) && Strip(o.Host) == Strip(req.Host.Host);
        }

        private static string Strip(string host) => host.StartsWith("www.", StringComparison.OrdinalIgnoreCase) ? host[4..] : host;
    }
}
