using Kafproperties.Application.Analytics;

namespace Kafproperties.Web.Analytics
{
    public sealed class CrawlerHitMiddleware
    {
        private readonly RequestDelegate _next;

        public CrawlerHitMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext ctx, AnalyticsIngestService ingest)
        {
            if (ingest.Enabled && HttpMethods.IsGet(ctx.Request.Method) && IsPageRequest(ctx.Request))
            {
                var verdict = BotDetector.ClassifyUserAgent(ctx.Request.Headers.UserAgent.ToString());
                if (verdict != null && AnalyticsIngestService.CleanPath(ctx.Request.Path.Value) is { } path)
                    ingest.RecordCrawlerHit(verdict, path);
            }

            await _next(ctx);
        }

        private static bool IsPageRequest(HttpRequest req)
        {
            var path = req.Path.Value ?? "/";
            if (Path.HasExtension(path)) return false;
            var accept = req.Headers.Accept.ToString();
            return accept.Length == 0 || accept.Contains("text/html", StringComparison.OrdinalIgnoreCase) || accept.Contains("*/*");
        }
    }
}
