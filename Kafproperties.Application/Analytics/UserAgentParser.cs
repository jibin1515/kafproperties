using System.Text.RegularExpressions;

namespace Kafproperties.Application.Analytics
{
    public sealed record ParsedUserAgent(string Device, string DeviceType, string Os, string Browser, int BrowserMajor);

    public static class UserAgentParser
    {
        private static readonly Regex Version = new(@"(?:Edg|EdgA|OPR|Firefox|FxiOS|CriOS|Chrome|Version|SamsungBrowser)/(\d+)",
            RegexOptions.Compiled | RegexOptions.CultureInvariant, TimeSpan.FromMilliseconds(50));

        public static ParsedUserAgent Parse(string? ua, int? maxTouchPoints)
        {
            ua ??= string.Empty;
            string device, deviceType, os;

            if (ua.Contains("iPhone") || ua.Contains("iPod")) { device = "iPhone"; deviceType = "mobile"; os = "iOS"; }
            else if (ua.Contains("iPad") || ((ua.Contains("Macintosh") || ua.Contains("Mac OS X")) && maxTouchPoints > 1))
            { device = "iPad"; deviceType = "tablet"; os = "iPadOS"; }
            else if (ua.Contains("Android"))
            {
                var mobile = ua.Contains("Mobile");
                device = mobile ? "Android Phone" : "Android Tablet";
                deviceType = mobile ? "mobile" : "tablet";
                os = "Android";
            }
            else if (ua.Contains("Windows")) { device = "Windows PC"; deviceType = "desktop"; os = "Windows"; }
            else if (ua.Contains("Macintosh") || ua.Contains("Mac OS X")) { device = "Mac"; deviceType = "desktop"; os = "macOS"; }
            else if (ua.Contains("CrOS")) { device = "Chromebook"; deviceType = "desktop"; os = "ChromeOS"; }
            else if (ua.Contains("Linux") || ua.Contains("X11")) { device = "Linux PC"; deviceType = "desktop"; os = "Linux"; }
            else { device = "Other"; deviceType = "desktop"; os = "Other"; }

            string browser;
            if (ua.Contains("Edg/") || ua.Contains("EdgA/") || ua.Contains("EdgiOS/")) browser = "Edge";
            else if (ua.Contains("OPR/") || ua.Contains("Opera")) browser = "Opera";
            else if (ua.Contains("SamsungBrowser")) browser = "Samsung Internet";
            else if (ua.Contains("Firefox/") || ua.Contains("FxiOS")) browser = "Firefox";
            else if (ua.Contains("Chrome/") || ua.Contains("CriOS")) browser = "Chrome";
            else if (ua.Contains("Safari/")) browser = "Safari";
            else browser = "Other";

            var major = 0;
            try
            {
                var m = Version.Match(ua);
                if (m.Success) int.TryParse(m.Groups[1].Value, out major);
            }
            catch (RegexMatchTimeoutException) { }

            return new ParsedUserAgent(device, deviceType, os, browser, major);
        }
    }
}
