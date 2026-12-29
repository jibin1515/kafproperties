using Kafproperties.Application.Common;
using Kafproperties.Web.Helpers;

namespace Kafproperties.Web.Middleware
{
    public sealed class DynamicPageRouteMiddleware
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
            new PathString("/lib"),
            new PathString("/uploads"),
            new PathString("/images"),
            new PathString("/fonts"),
            new PathString("/home"),
            new PathString("/api")
        ];

        private readonly RequestDelegate _next;

        public DynamicPageRouteMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context, PageRouteResolver resolver)
        {
            var request = context.Request;
            if (!HttpMethods.IsGet(request.Method) && !HttpMethods.IsHead(request.Method))
            {
                await _next(context);
                return;
            }

            var pathVal = request.Path.Value ?? "/";
            if (pathVal == "/" || pathVal.Equals("/ar", StringComparison.OrdinalIgnoreCase) || pathVal.Equals("/ar/", StringComparison.OrdinalIgnoreCase))
            {
                await _next(context);
                return;
            }

            var isSkipped = Skipped.Any(s =>
                s.Value == "/en/assets"
                    ? pathVal.StartsWith("/en/assets/", StringComparison.OrdinalIgnoreCase)
                    : request.Path.StartsWithSegments(s));
            if (isSkipped)
            {
                await _next(context);
                return;
            }

            // Split into optional /ar prefix + first segment + optional remainder (e.g. /{slug}/item-slug)
            var trimmed = pathVal.Trim('/');
            if (string.IsNullOrEmpty(trimmed) || trimmed.Contains('.'))
            {
                await _next(context);
                return;
            }

            var isArabic = false;
            var rest = trimmed;
            if (trimmed.StartsWith("ar/", StringComparison.OrdinalIgnoreCase))
            {
                isArabic = true;
                rest = trimmed[3..];
            }

            var slashIdx = rest.IndexOf('/');
            var firstSeg = slashIdx >= 0 ? rest[..slashIdx] : rest;
            var remainder = slashIdx >= 0 ? rest[slashIdx..] : string.Empty;
            var normalizedSeg = StandardPages.NormalizeSlug(firstSeg);

            if (string.IsNullOrEmpty(normalizedSeg) || string.Equals(normalizedSeg, StandardPages.HomeSlug, StringComparison.OrdinalIgnoreCase))
            {
                await _next(context);
                return;
            }

            var map = await resolver.GetMapAsync(context.RequestAborted);
            var prefix = isArabic ? "/ar" : string.Empty;

            // Case 1: Request uses the CURRENT Admin-configured custom slug
            if (map.SlugToCanonical.TryGetValue(normalizedSeg, out var canonical))
            {
                if (!map.IsPageActive(canonical))
                {
                    context.Response.StatusCode = StatusCodes.Status404NotFound;
                    return;
                }

                if (!string.Equals(canonical, normalizedSeg, StringComparison.OrdinalIgnoreCase))
                {
                    request.Path = new PathString($"{prefix}/{canonical}{remainder}");
                }

                await _next(context);
                return;
            }

            // Case 2: Request uses an OLD canonical slug that has been renamed in Admin
            if (map.CanonicalToSlug.TryGetValue(normalizedSeg, out var activeSlug))
            {
                if (!map.IsPageActive(normalizedSeg))
                {
                    context.Response.StatusCode = StatusCodes.Status404NotFound;
                    return;
                }

                if (!string.Equals(activeSlug, normalizedSeg, StringComparison.OrdinalIgnoreCase))
                {
                    context.Response.Redirect($"{prefix}/{activeSlug}{remainder}{request.QueryString}", permanent: true);
                    return;
                }
            }

            await _next(context);
        }
    }
}
