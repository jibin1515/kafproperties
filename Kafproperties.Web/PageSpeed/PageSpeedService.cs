using Kafproperties.Application.PageSpeed;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;

namespace Kafproperties.Web.PageSpeed
{
    public sealed class PageSpeedService(IPageSpeedClient client, IMemoryCache cache, IOptions<PageSpeedOptions> options)
    {
        public bool HasApiKey => client.HasApiKey;
        public string SiteUrl => options.Value.SiteUrl;

        public bool TryResolveUrl(string? input, out string url, out string? error) =>
            PageSpeedUrl.TryResolve(options.Value.SiteUrl, input, out url, out error);

        public async Task<PageSpeedRun> RunAsync(string url, string strategy, bool refresh, CancellationToken ct)
        {
            var key = $"pagespeed:{strategy}:{url}";
            if (!refresh && cache.TryGetValue(key, out PageSpeedRun? saved) && saved is not null)
                return saved with { Cached = true };

            var report = await client.RunAsync(url, strategy, ct);
            var run = new PageSpeedRun(report, DateTime.UtcNow, false);

            var minutes = options.Value.CacheMinutes;
            if (minutes > 0) cache.Set(key, run, TimeSpan.FromMinutes(minutes));
            return run;
        }
    }

    public sealed record PageSpeedRun(PageSpeedReport Report, DateTime RanAtUtc, bool Cached);
}
