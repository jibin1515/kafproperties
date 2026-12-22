using System.Text.RegularExpressions;
using Kafproperties.Application.Common;

namespace Kafproperties.Application.Helpers
{
    public static class SeoDefaults
    {
        public const string Brand = "KAF Properties";
        public const string ShortBrand = "KAF";
        public const string Host = "kafproperties.com";
        public const string DefaultDescription =
            "KAF Properties specializes in the development and management of diverse residential, commercial, and investment property portfolios.";

        public sealed record DefaultPair(string Title, string Description);
        public sealed record SeoPreset(string Slug, string PageTitle, string SeoTitle, string SeoDescription);

        private static readonly Dictionary<string, DefaultPair> BuiltIn = BuildDefaults();

        private static Dictionary<string, DefaultPair> BuildDefaults()
        {
            var dict = new Dictionary<string, DefaultPair>(StringComparer.OrdinalIgnoreCase);

            foreach (var def in StandardPages.Definitions)
            {
                var pair = new DefaultPair(def.DefaultSeoTitle, def.DefaultSeoDescription);
                dict[def.Slug] = pair;
                if (def.Slug == StandardPages.HomeSlug)
                {
                    dict["home"] = pair;
                    dict[""] = pair;
                }
            }

            dict["contacts"] = dict["contact"];
            dict["contact-us"] = dict["contact"];
            dict["privacy"] = new DefaultPair(
                "Privacy Policy | KAF Properties",
                "Read the official privacy policy, data protection practices, and corporate governance standards of KAF Properties.");

            return dict;
        }

        public static IReadOnlyList<SeoPreset> StandardPagePresets { get; } = StandardPages.Definitions
            .Select(d => new SeoPreset(d.Slug, d.Name, d.DefaultSeoTitle, d.DefaultSeoDescription))
            .ToList();

        public static string NormalizeSlug(string? slug)
        {
            if (string.IsNullOrWhiteSpace(slug)) return StandardPages.HomeSlug;
            var s = slug.Trim().Trim('/').ToLowerInvariant();
            if (s.EndsWith(".html", StringComparison.OrdinalIgnoreCase))
            {
                s = s[..^5];
            }
            return string.IsNullOrEmpty(s) ? StandardPages.HomeSlug : s;
        }

        public static bool TryGetPair(string? pageName, out DefaultPair pair)
        {
            pair = new DefaultPair(Brand, DefaultDescription);
            if (string.IsNullOrWhiteSpace(pageName))
            {
                pageName = StandardPages.HomeSlug;
            }

            var norm = NormalizeSlug(pageName);
            if (BuiltIn.TryGetValue(norm, out var p))
            {
                pair = p;
                return true;
            }

            if (norm.Contains('/'))
            {
                var last = norm[(norm.LastIndexOf('/') + 1)..];
                if (BuiltIn.TryGetValue(last, out p))
                {
                    pair = p;
                    return true;
                }
            }

            return false;
        }

        public static string TitleForPage(string? pageName, string? currentTitle = null)
        {
            if (!string.IsNullOrWhiteSpace(pageName) && TryGetPair(pageName, out var p) && !string.IsNullOrWhiteSpace(p.Title))
            {
                return p.Title;
            }

            return !string.IsNullOrWhiteSpace(currentTitle) ? WithBrand(currentTitle) : Brand;
        }

        public static string DescriptionForPage(string? pageName, string? fallbackBody = null)
        {
            if (!string.IsNullOrWhiteSpace(pageName) && TryGetPair(pageName, out var p) && !string.IsNullOrWhiteSpace(p.Description))
            {
                return p.Description;
            }

            var snippet = Snippet(fallbackBody);
            return !string.IsNullOrWhiteSpace(snippet) ? snippet : DefaultDescription;
        }

        public static string WithBrand(string? text)
        {
            var clean = (text ?? string.Empty).Trim();
            if (string.IsNullOrEmpty(clean)) return Brand;

            if (clean.Contains(Brand, StringComparison.OrdinalIgnoreCase))
            {
                return clean.Replace(" - " + Brand, " | " + Brand, StringComparison.OrdinalIgnoreCase);
            }

            clean = clean.TrimEnd('-', '|', ' ');
            return $"{clean} | {Brand}";
        }

        public static string Snippet(string? html, int max = 155)
        {
            if (string.IsNullOrWhiteSpace(html)) return string.Empty;
            var plain = Regex.Replace(html, "<.*?>", " ");
            plain = Regex.Replace(plain, @"\s+", " ").Trim();
            if (plain.Length <= max) return plain;
            var cut = plain[..max];
            var space = cut.LastIndexOf(' ');
            return (space > 80 ? cut[..space] : cut).TrimEnd('.', ',', ' ') + "...";
        }

        public static string CanonicalUrl(string? path, string? baseUrl = null)
        {
            var clean = (path ?? string.Empty).Trim().Trim('/');
            if (clean.EndsWith(".html", StringComparison.OrdinalIgnoreCase))
            {
                clean = clean[..^5];
            }

            var origin = string.IsNullOrWhiteSpace(baseUrl)
                ? $"https://{Host}"
                : baseUrl.Trim().TrimEnd('/');

            if (string.IsNullOrWhiteSpace(clean) ||
                clean.Equals("index", StringComparison.OrdinalIgnoreCase) ||
                clean.Equals("home", StringComparison.OrdinalIgnoreCase))
            {
                return $"{origin}/";
            }

            return $"{origin}/{clean}";
        }
    }
}
