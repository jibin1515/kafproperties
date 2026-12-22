using Kafproperties.Application.Helpers;
using Kafproperties.Domain.Entities;
using Kafproperties.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Kafproperties.Web.Helpers
{
    public sealed class SeoSnapshot
    {
        public static readonly SeoSnapshot Empty = new();

        public Dictionary<string, string> Settings { get; init; } = new(StringComparer.OrdinalIgnoreCase);
        public Dictionary<string, SeoPageRule> Rules { get; init; } = new(StringComparer.OrdinalIgnoreCase);
        public Dictionary<string, SeoRedirect> Redirects { get; init; } = new(StringComparer.OrdinalIgnoreCase);

        public string Setting(string key) => Settings.TryGetValue(key, out var v) ? v : string.Empty;
        public SeoPageRule? Rule(string pagePath) => Rules.TryGetValue(SeoSettingsService.Normalize(pagePath), out var r) ? r : null;
    }

    public sealed class SeoSettingsService
    {
        public const string DefaultRobots =
            "User-agent: *\nAllow: /\nDisallow: /admin\nDisallow: /account\n\n" +
            "User-agent: Googlebot\nAllow: /\nDisallow: /admin\nDisallow: /account\n\n" +
            "User-agent: Bingbot\nAllow: /\nDisallow: /admin\nDisallow: /account\n\n" +
            "User-agent: GPTBot\nAllow: /\nDisallow: /admin\nDisallow: /account\n\n" +
            "User-agent: OAI-SearchBot\nAllow: /\nDisallow: /admin\nDisallow: /account\n\n" +
            "User-agent: ClaudeBot\nAllow: /\nDisallow: /admin\nDisallow: /account\n\n" +
            "User-agent: PerplexityBot\nAllow: /\nDisallow: /admin\nDisallow: /account\n\n" +
            "Sitemap: https://" + SeoDefaults.Host + "/sitemap.xml\n";

        private readonly IServiceScopeFactory _scopes;
        private readonly ILogger<SeoSettingsService> _log;
        private readonly SemaphoreSlim _gate = new(1, 1);
        private SeoSnapshot? _snapshot;
        private DateTime _expires;

        public SeoSettingsService(IServiceScopeFactory scopes, ILogger<SeoSettingsService> log)
        {
            _scopes = scopes;
            _log = log;
        }

        public void Invalidate() => _snapshot = null;

        public async Task<SeoSnapshot> GetAsync()
        {
            var current = _snapshot;
            if (current != null && DateTime.UtcNow < _expires) return current;

            await _gate.WaitAsync();
            try
            {
                if (_snapshot != null && DateTime.UtcNow < _expires) return _snapshot;
                try
                {
                    using var scope = _scopes.CreateScope();
                    var db = scope.ServiceProvider.GetRequiredService<KafpropertiesDbContext>();
                    _snapshot = await Load(db);
                    _expires = DateTime.UtcNow.AddSeconds(30);
                }
                catch (Exception ex)
                {
                    _log.LogWarning(ex, "SEO settings could not be read; using defaults.");
                    _snapshot = SeoSnapshot.Empty;
                    _expires = DateTime.UtcNow.AddMinutes(1);
                }
                return _snapshot;
            }
            finally
            {
                _gate.Release();
            }
        }

        private async Task<SeoSnapshot> Load(KafpropertiesDbContext db)
        {
            var snapshot = new SeoSnapshot();
            await Try(async () =>
            {
                var settings = await db.SeoSettings.AsNoTracking().ToListAsync();
                foreach (var s in settings)
                    if (!string.IsNullOrWhiteSpace(s.SettingValue)) snapshot.Settings[s.SettingKey] = s.SettingValue!;
            });
            await Try(async () =>
            {
                var rules = await db.SeoPageRules.AsNoTracking().ToListAsync();
                foreach (var r in rules)
                    snapshot.Rules[Normalize(r.Path)] = r;
            });
            await Try(async () =>
            {
                var redirects = await db.SeoRedirects.AsNoTracking().Where(x => x.IsActive).ToListAsync();
                foreach (var r in redirects)
                    snapshot.Redirects[Normalize(r.FromPath)] = r;
            });
            return snapshot;
        }

        private async Task Try(Func<Task> read)
        {
            try { await read(); }
            catch (Exception ex) { _log.LogWarning(ex, "A SEO table could not be read; using defaults for it."); }
        }

        public static string Normalize(string? path)
        {
            path = (path ?? string.Empty).Trim().ToLowerInvariant();
            var q = path.IndexOfAny(['?', '#']);
            if (q >= 0) path = path[..q];
            path = "/" + path.Trim('/');
            return path;
        }
    }
}
