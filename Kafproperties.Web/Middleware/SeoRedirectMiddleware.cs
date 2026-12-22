using Kafproperties.Web.Helpers;

namespace Kafproperties.Web.Middleware
{
    public sealed class SeoRedirectMiddleware
    {
        private static readonly PathString[] Skipped =
        [
            new PathString("/admin"),
            new PathString("/account"),
            new PathString("/en/assets"),
            new PathString("/ar/assests"),
            new PathString("/ar/assets"),
            new PathString("/css"),
            new PathString("/js"),
            new PathString("/uploads"),
            new PathString("/images"),
            new PathString("/fonts")
        ];

        private readonly RequestDelegate _next;

        public SeoRedirectMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context, SeoSettingsService seo)
        {
            var request = context.Request;
            var pathVal = request.Path.Value ?? "/";
            var isAdminOrStatic = Skipped.Any(s =>
                s.Value == "/en/assets"
                    ? pathVal.StartsWith("/en/assets/", StringComparison.OrdinalIgnoreCase)
                    : request.Path.StartsWithSegments(s));

            if ((HttpMethods.IsGet(request.Method) || HttpMethods.IsHead(request.Method)) && !isAdminOrStatic)
            {
                var snapshot = await seo.GetAsync();
                if (snapshot.Redirects.Count > 0)
                {
                    var normalizedPath = SeoSettingsService.Normalize(request.Path.Value);
                    if (snapshot.Redirects.TryGetValue(normalizedPath, out var hit))
                    {
                        var target = hit.ToUrl.Trim();
                        if (!string.Equals(target.TrimEnd('/'), request.Path.Value?.TrimEnd('/'), StringComparison.OrdinalIgnoreCase))
                        {
                            context.Response.Redirect(target + request.QueryString, hit.Permanent);
                            return;
                        }
                    }
                }
            }

            await _next(context);
        }
    }
}
