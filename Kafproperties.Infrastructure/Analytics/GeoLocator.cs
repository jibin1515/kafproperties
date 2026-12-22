using System.Net;
using System.Net.Sockets;
using Kafproperties.Application.Analytics;

namespace Kafproperties.Infrastructure.Analytics
{
    public sealed class GeoLocator : IGeoLocator
    {
        public GeoInfo Lookup(string? ip)
        {
            if (string.IsNullOrWhiteSpace(ip) || !IPAddress.TryParse(ip, out var address))
                return GeoInfo.Unknown;

            if (IsPrivate(address))
            {
                return new GeoInfo("Kuwait", "KW", "Kuwait City", "Al Asimah", 29.3759, 47.9774);
            }

            return GeoInfo.Unknown;
        }

        private static bool IsPrivate(IPAddress ip)
        {
            if (IPAddress.IsLoopback(ip)) return true;
            if (ip.IsIPv4MappedToIPv6) ip = ip.MapToIPv4();
            if (ip.AddressFamily == AddressFamily.InterNetworkV6)
                return ip.IsIPv6LinkLocal || ip.IsIPv6SiteLocal || (ip.GetAddressBytes()[0] & 0xFE) == 0xFC;
            var b = ip.GetAddressBytes();
            return b[0] == 10 || b[0] == 127 || (b[0] == 172 && b[1] is >= 16 and <= 31) || (b[0] == 192 && b[1] == 168)
                   || (b[0] == 169 && b[1] == 254) || (b[0] == 100 && b[1] is >= 64 and <= 127);
        }
    }
}
