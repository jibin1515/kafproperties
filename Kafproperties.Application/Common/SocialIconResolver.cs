namespace Kafproperties.Application.Common
{
    public static class SocialIconResolver
    {
        public static readonly IReadOnlyList<(string[] Keywords, string AdminIcon, string PublicIcon, string CssClass)> Mappings =
        [
            (["instagram", "insta"], "ri-instagram-line", "fab fa-instagram", "instagram"),
            (["facebook", "fb"], "ri-facebook-fill", "fab fa-facebook-f", "facebook"),
            (["linkedin"], "ri-linkedin-fill", "fab fa-linkedin-in", "linkedin"),
            (["twitter"], "ri-twitter-fill", "fab fa-twitter", "twitter"),
            (["youtube", "yt"], "ri-youtube-fill", "fab fa-youtube", "youtube"),
            (["tiktok", "tik tok"], "ri-tiktok-fill", "fab fa-tiktok", "tiktok"),
            (["whatsapp", "wa"], "ri-whatsapp-fill", "fab fa-whatsapp", "whatsapp"),
            (["snapchat", "snap"], "ri-snapchat-fill", "fab fa-snapchat-ghost", "snapchat"),
            (["threads"], "ri-threads-fill", "fas fa-at", "threads"),
            (["telegram"], "ri-telegram-fill", "fab fa-telegram-plane", "telegram"),
            (["pinterest"], "ri-pinterest-fill", "fab fa-pinterest-p", "pinterest"),
            (["x"], "ri-twitter-x-fill", "fab fa-twitter", "twitter")
        ];

        public static string ResolveIconClass(string? platformName)
        {
            var match = FindMapping(platformName);
            return match?.AdminIcon ?? "ri-global-line";
        }

        public static string ResolvePublicIconClass(string? platformName)
        {
            var match = FindMapping(platformName);
            return match?.PublicIcon ?? "fas fa-globe";
        }

        public static string ResolvePublicWrapperClass(string? platformName)
        {
            var match = FindMapping(platformName);
            return match?.CssClass ?? "social";
        }

        private static (string[] Keywords, string AdminIcon, string PublicIcon, string CssClass)? FindMapping(string? platformName)
        {
            if (string.IsNullOrWhiteSpace(platformName))
            {
                return null;
            }

            var normalized = platformName.Trim().ToLowerInvariant();
            if (normalized is "x" or "x.com" or "x / twitter" or "twitter / x")
            {
                return Mappings[^1];
            }

            foreach (var item in Mappings)
            {
                foreach (var keyword in item.Keywords)
                {
                    if (keyword.Length <= 2)
                    {
                        if (string.Equals(normalized, keyword, StringComparison.OrdinalIgnoreCase))
                        {
                            return item;
                        }
                    }
                    else if (normalized.Contains(keyword, StringComparison.OrdinalIgnoreCase))
                    {
                        return item;
                    }
                }
            }

            return null;
        }
    }
}
