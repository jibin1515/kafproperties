using System.Text.RegularExpressions;

namespace Kafproperties.Application.Common
{
    public static class SlugHelper
    {
        public static string Normalize(string? input)
        {
            if (string.IsNullOrWhiteSpace(input))
            {
                return string.Empty;
            }

            var value = input.Trim().Trim('/').ToLowerInvariant();
            value = Regex.Replace(value, @"[^a-z0-9\s-]", string.Empty);
            value = Regex.Replace(value, @"[\s_-]+", "-");
            return value.Trim('-');
        }
    }
}
