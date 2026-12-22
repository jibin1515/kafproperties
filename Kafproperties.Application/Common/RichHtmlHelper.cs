using System.Text.RegularExpressions;

namespace Kafproperties.Application.Common
{
    public static class RichHtmlHelper
    {
        public static string Normalize(string? raw)
        {
            if (string.IsNullOrWhiteSpace(raw))
            {
                return string.Empty;
            }

            var html = Regex.Replace(raw, "<span class=\"ql-(?:ui|cursor)\"[^>]*>.*?</span>", string.Empty, RegexOptions.IgnoreCase | RegexOptions.Singleline);
            html = Regex.Replace(html, "<ol>(\\s*<li[^>]*data-list=\"bullet\"[^>]*>.*?)</ol>", "<ul>$1</ul>", RegexOptions.IgnoreCase | RegexOptions.Singleline);
            html = Regex.Replace(html, "\\sdata-list=\"(?:bullet|ordered)\"", string.Empty, RegexOptions.IgnoreCase);
            html = Regex.Replace(html, "&nbsp;|&#160;|&#xA0;|\u00A0", " ", RegexOptions.IgnoreCase);
            return html;
        }
    }
}
