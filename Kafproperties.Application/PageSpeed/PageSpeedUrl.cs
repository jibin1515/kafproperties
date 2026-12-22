namespace Kafproperties.Application.PageSpeed
{
    public static class PageSpeedUrl
    {
        public static bool TryResolve(string siteUrl, string? input, out string url, out string? error)
        {
            url = string.Empty;

            if (!Uri.TryCreate(siteUrl?.Trim(), UriKind.Absolute, out var site) || !IsWeb(site))
            {
                error = "The PageSpeed:SiteUrl setting is not a valid web address (use something like https://kafproperties.com).";
                return false;
            }

            input = input?.Trim();
            Uri? target;
            if (string.IsNullOrEmpty(input))
            {
                target = new Uri(site, "/");
            }
            else if (input.StartsWith('/') && !input.StartsWith("//") && !input.StartsWith("/\\"))
            {
                target = Uri.TryCreate(site.GetLeftPart(UriPartial.Authority) + input, UriKind.Absolute, out var p) ? p : null;
            }
            else
            {
                if (!input.Contains("://")) input = "https://" + input;
                target = Uri.TryCreate(input, UriKind.Absolute, out var a) ? a : null;
            }

            if (target is null || !IsWeb(target))
            {
                error = "That is not a valid page address.";
                return false;
            }

            if (!string.IsNullOrEmpty(target.UserInfo) || !target.IsDefaultPort || !SameSite(site, target))
            {
                error = $"Only pages of {site.Host} can be tested.";
                return false;
            }

            url = new UriBuilder(target) { Fragment = string.Empty }.Uri.AbsoluteUri;
            error = null;
            return true;
        }

        public static string? NormalizeStrategy(string? strategy) => strategy?.Trim().ToLowerInvariant() switch
        {
            "mobile" => "mobile",
            "desktop" => "desktop",
            _ => null
        };

        private static bool IsWeb(Uri u) => u.Scheme == Uri.UriSchemeHttp || u.Scheme == Uri.UriSchemeHttps;

        private static bool SameSite(Uri a, Uri b) =>
            string.Equals(StripWww(a.Host), StripWww(b.Host), StringComparison.OrdinalIgnoreCase);

        private static string StripWww(string host) => host.StartsWith("www.", StringComparison.OrdinalIgnoreCase) ? host[4..] : host;
    }
}
