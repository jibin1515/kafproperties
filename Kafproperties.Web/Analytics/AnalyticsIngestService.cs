using System.Collections.Concurrent;
using System.Globalization;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Channels;
using Kafproperties.Application.Analytics;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Extensions.Options;

namespace Kafproperties.Web.Analytics
{
    public sealed class AnalyticsIngestService
    {
        public const string VisitorCookie = "kafp_vid";
        public const string SessionCookie = "kafp_sid";
        private static readonly TimeSpan SessionLength = TimeSpan.FromMinutes(30);

        private readonly IAnalyticsStore _store;
        private readonly IGeoLocator _geo;
        private readonly AnalyticsOptions _options;
        private readonly ILogger<AnalyticsIngestService> _log;
        private readonly byte[] _ipKey;

        private readonly Channel<Func<IAnalyticsStore, CancellationToken, Task>> _queue =
            Channel.CreateBounded<Func<IAnalyticsStore, CancellationToken, Task>>(
                new BoundedChannelOptions(5000) { FullMode = BoundedChannelFullMode.DropWrite, SingleReader = true });

        private readonly ConcurrentDictionary<string, RateWindow> _rates = new();
        private readonly ConcurrentDictionary<string, DateTime> _botSessions = new();
        private readonly ConcurrentDictionary<string, BotAggregate> _crawlerHits = new();
        private DateTime _lastPrune = DateTime.UtcNow;

        public AnalyticsIngestService(IAnalyticsStore store, IGeoLocator geo, IOptions<AnalyticsOptions> options,
            ILogger<AnalyticsIngestService> log)
        {
            _store = store;
            _geo = geo;
            _options = options.Value;
            _log = log;

            if (string.IsNullOrWhiteSpace(_options.IpHashSalt))
            {
                _log.LogWarning("Analytics:IpHashSalt is not set - using a temporary salt.");
                _ipKey = RandomNumberGenerator.GetBytes(32);
            }
            else
            {
                _ipKey = Encoding.UTF8.GetBytes(_options.IpHashSalt);
            }
        }

        public bool Enabled => _options.Enabled && _store.IsConfigured;
        public ChannelReader<Func<IAnalyticsStore, CancellationToken, Task>> Reader => _queue.Reader;
        public IAnalyticsStore Store => _store;

        public void Handle(HttpContext ctx, CollectPayload p)
        {
            if (!Enabled) return;

            var type = p.Type;
            if (type is not ("pv" or "ping" or "ev")) return;

            var ip = ClientIp(ctx);
            var ipHash = Hash(ip);
            var now = DateTime.UtcNow;
            var rate = Bump(ipHash, now, type == "pv");
            if (rate.Requests > 120) return;

            switch (type)
            {
                case "pv": PageView(ctx, p, ip, ipHash, now, rate.PageViews); break;
                case "ping": Ping(ctx, p, now); break;
                case "ev": Event(ctx, p, now); break;
            }
        }

        private void PageView(HttpContext ctx, CollectPayload p, string ip, string ipHash, DateTime now, int recentPageViews)
        {
            var path = CleanPath(p.Path);
            if (path == null) return;

            var req = ctx.Request;
            var ua = req.Headers.UserAgent.ToString();

            if (BotDetector.ClassifyUserAgent(ua) != null) return;

            var signals = new ClientSignals(p.Webdriver, p.Plugins, p.Languages, p.ScreenWidth, p.ScreenHeight);
            var verdict = BotDetector.Evaluate(ua, req.Headers.AcceptLanguage.ToString(), signals, recentPageViews);

            var pvId = ValidId(p.PageViewId) ?? Guid.NewGuid().ToString("N");
            string visitorId, sessionId;
            bool isNewVisitor, isNewSession;

            if (verdict.IsBot)
            {
                visitorId = "bot_" + ipHash[..Math.Min(12, ipHash.Length)];
                sessionId = "bot_" + Hash(ipHash + ua + now.ToString("yyyyMMddHH", CultureInfo.InvariantCulture))[..24];
                isNewVisitor = false;
                isNewSession = !_botSessions.TryGetValue(sessionId, out var seen) || now - seen > SessionLength;
                _botSessions[sessionId] = now;
            }
            else
            {
                (visitorId, isNewVisitor) = ResolveVisitor(ctx, p.LegacyVisitorId);
                (sessionId, isNewSession) = ResolveSession(ctx);
            }

            var pv = new PageViewRecord
            {
                Id = pvId,
                SessionId = sessionId,
                VisitorId = visitorId,
                At = now,
                Path = path,
                Title = Clip(p.Title, 160)
            };

            if (!isNewSession)
            {
                Enqueue((s, ct) => s.AppendPageViewAsync(sessionId, pv, ct));
                return;
            }

            var parsed = UserAgentParser.Parse(ua, p.TouchPoints);
            var source = TrafficSourceClassifier.Classify(Clip(p.Referrer, 300), req.Host.Host, ParseUtm(p.Query));
            var geo = _geo.Lookup(ip);

            var session = new SessionRecord
            {
                Id = sessionId,
                VisitorId = visitorId,
                IsNew = isNewVisitor,
                StartedAt = now,
                LastSeenAt = now,
                PageCount = 1,
                LandingPage = path,
                ExitPage = path,
                Source = source.Source,
                Medium = source.Medium,
                Campaign = Clip(source.Campaign, 80) is { Length: > 0 } c ? c : null,
                ReferrerHost = source.ReferrerHost,
                Referrer = Clip(p.Referrer, 300),
                Device = parsed.Device,
                DeviceType = parsed.DeviceType,
                Os = parsed.Os,
                Browser = parsed.Browser,
                Language = Clip(p.Language, 20),
                SiteLanguage = p.SiteLanguage is "ar" or "en" ? p.SiteLanguage : string.Empty,
                ScreenWidth = Math.Clamp(p.ScreenWidth ?? 0, 0, 20000),
                Country = geo.Country,
                CountryCode = geo.CountryCode,
                City = geo.City,
                Region = geo.Region,
                Lat = geo.Lat,
                Lng = geo.Lng,
                IpHash = ipHash,
                IsBot = verdict.IsBot,
                BotType = verdict.Type,
                BotName = verdict.Name,
                BotScore = verdict.Score
            };
            Enqueue((s, ct) => s.CreateSessionAsync(session, pv, ct));
        }

        private void Ping(HttpContext ctx, CollectPayload p, DateTime now)
        {
            if (!ctx.Request.Cookies.TryGetValue(SessionCookie, out var sid) || ValidId(sid) == null) return;
            var pv = ValidId(p.PageViewId);
            if (pv == null) return;

            var delta = Math.Clamp(p.EngagedSeconds ?? 0, 0, 600);
            var scroll = Math.Clamp(p.ScrollPercent ?? 0, 0, 100);
            if (delta == 0 && scroll == 0) return;
            Enqueue((s, ct) => s.AddEngagementAsync(sid!, pv, delta, scroll, now, ct));
        }

        private void Event(HttpContext ctx, CollectPayload p, DateTime now)
        {
            if (!ctx.Request.Cookies.TryGetValue(SessionCookie, out var sid) || ValidId(sid) == null) return;
            if (p.EventType == null || !EventTypes.All.Contains(p.EventType)) return;

            var ev = new EventRecord
            {
                Id = Guid.NewGuid().ToString("N"),
                SessionId = sid!,
                VisitorId = ctx.Request.Cookies.TryGetValue(VisitorCookie, out var vid) ? vid : string.Empty,
                At = now,
                Type = p.EventType,
                Label = Clip(p.Label, 120),
                Page = CleanPath(p.Path) ?? "/"
            };
            Enqueue((s, ct) => s.AddEventAsync(ev, ct));
        }

        public void TrackLead(HttpContext ctx, string type, long enquiryId)
        {
            try
            {
                if (!Enabled) return;
                var req = ctx.Request;
                var sid = req.Cookies.TryGetValue(SessionCookie, out var s) ? ValidId(s) : null;
                var vid = req.Cookies.TryGetValue(VisitorCookie, out var v) ? ValidId(v) ?? string.Empty : string.Empty;
                var geo = _geo.Lookup(ClientIp(ctx));

                var page = "/";
                if (Uri.TryCreate(req.Headers.Referer.ToString(), UriKind.Absolute, out var referer))
                    page = CleanPath(referer.AbsolutePath) ?? "/";

                var lead = new LeadRecord
                {
                    Id = Guid.NewGuid().ToString("N"),
                    SessionId = sid,
                    VisitorId = vid,
                    At = DateTime.UtcNow,
                    Type = type,
                    EnquiryId = enquiryId,
                    Page = page,
                    Country = geo.Country,
                    CountryCode = geo.CountryCode,
                    City = geo.City,
                    Lat = geo.Lat,
                    Lng = geo.Lng
                };
                Enqueue((st, ct) => st.AddLeadAsync(lead, ct));
            }
            catch (Exception ex)
            {
                _log.LogWarning(ex, "Could not record a form submission in analytics.");
            }
        }

        public void RecordCrawlerHit(BotVerdict verdict, string path)
        {
            if (!Enabled) return;
            var name = verdict.Name ?? "Unidentified bot";
            var day = DateTime.UtcNow.Date;
            var agg = _crawlerHits.GetOrAdd($"{day.ToString("yyyyMMdd", CultureInfo.InvariantCulture)}|{name}", _ => new BotAggregate(day, name, verdict.Type ?? BotTypes.Unknown));
            agg.Add(path);
        }

        public async Task FlushCrawlerHitsAsync(CancellationToken ct)
        {
            var batch = new List<BotHitRecord>();
            foreach (var key in _crawlerHits.Keys)
                if (_crawlerHits.TryRemove(key, out var agg) && agg.Take() is { } rec)
                    batch.Add(rec);

            if (batch.Count == 0) return;
            try { await _store.AddBotHitsAsync(batch, ct); }
            catch (Exception ex) { _log.LogWarning(ex, "Could not save crawler hits."); }
            Prune();
        }

        private (string Id, bool IsNew) ResolveVisitor(HttpContext ctx, string? legacyId)
        {
            var existing = ctx.Request.Cookies.TryGetValue(VisitorCookie, out var v) ? ValidId(v) : null;
            var id = existing ?? ValidId(legacyId) ?? Guid.NewGuid().ToString("N");
            var isNew = existing == null && ValidId(legacyId) == null;
            SetCookie(ctx, VisitorCookie, id, DateTimeOffset.UtcNow.AddYears(2));
            return (id, isNew);
        }

        private (string Id, bool IsNew) ResolveSession(HttpContext ctx)
        {
            var existing = ctx.Request.Cookies.TryGetValue(SessionCookie, out var s) ? ValidId(s) : null;
            var id = existing ?? Guid.NewGuid().ToString("N");
            SetCookie(ctx, SessionCookie, id, DateTimeOffset.UtcNow.Add(SessionLength));
            return (id, existing == null);
        }

        private static void SetCookie(HttpContext ctx, string name, string value, DateTimeOffset expires) =>
            ctx.Response.Cookies.Append(name, value, new CookieOptions
            {
                HttpOnly = true,
                Secure = ctx.Request.IsHttps,
                SameSite = SameSiteMode.Lax,
                Expires = expires,
                IsEssential = true,
                Path = "/"
            });

        private string ClientIp(HttpContext ctx)
        {
            if (_options.TrustProxyHeaders)
            {
                var cf = ctx.Request.Headers["CF-Connecting-IP"].ToString();
                if (IPAddress.TryParse(cf, out var cfIp)) return cfIp.ToString();
                var xff = ctx.Request.Headers["X-Forwarded-For"].ToString().Split(',')[0].Trim();
                if (IPAddress.TryParse(xff, out var xffIp)) return xffIp.ToString();
            }
            var remote = ctx.Connection.RemoteIpAddress;
            if (remote == null) return string.Empty;
            return (remote.IsIPv4MappedToIPv6 ? remote.MapToIPv4() : remote).ToString();
        }

        private string Hash(string value)
        {
            using var h = new HMACSHA256(_ipKey);
            return Convert.ToHexString(h.ComputeHash(Encoding.UTF8.GetBytes(value))).ToLowerInvariant()[..32];
        }

        private static readonly Regex IdRegex = new("^[0-9a-fA-F-]{8,40}$", RegexOptions.Compiled);
        private static string? ValidId(string? id) => id != null && IdRegex.IsMatch(id) ? id : null;

        private static string Clip(string? s, int max)
        {
            if (string.IsNullOrWhiteSpace(s)) return string.Empty;
            s = s.Trim();
            var clipped = s.Length > max ? s[..max] : s;
            return new string(clipped.Where(c => !char.IsControl(c)).ToArray());
        }

        public static string? CleanPath(string? path)
        {
            path = Clip(path, 200);
            if (path.Length == 0 || path[0] != '/') return null;
            var q = path.IndexOfAny(['?', '#']);
            if (q >= 0) path = path[..q];
            path = path.ToLowerInvariant();
            if (path.Length > 1) path = path.TrimEnd('/');
            if (path.Length == 0) path = "/";

            string[] blocked = ["/admin", "/account", "/t", "/handle-error", "/error"];
            foreach (var b in blocked)
                if (path == b || path.StartsWith(b + "/")) return null;
            return path;
        }

        private static UtmInfo ParseUtm(string? query)
        {
            if (string.IsNullOrWhiteSpace(query)) return new UtmInfo(null, null, null, false, false);
            var q = QueryHelpers.ParseQuery(query.TrimStart('?'));
            string? Get(string k) => q.TryGetValue(k, out var v) && v.Count > 0 ? Clip(v[0], 80) is { Length: > 0 } s ? s : null : null;
            return new UtmInfo(Get("utm_source"), Get("utm_medium"), Get("utm_campaign"), q.ContainsKey("gclid"), q.ContainsKey("fbclid"));
        }

        private void Enqueue(Func<IAnalyticsStore, CancellationToken, Task> work)
        {
            if (!_queue.Writer.TryWrite(work))
                _log.LogWarning("Analytics queue is full; dropping an event.");
        }

        private RateWindow.Snapshot Bump(string key, DateTime now, bool pageView)
        {
            var w = _rates.GetOrAdd(key, _ => new RateWindow());
            var snap = w.Add(now, pageView);
            if (now - _lastPrune > TimeSpan.FromMinutes(5)) Prune();
            return snap;
        }

        private void Prune()
        {
            _lastPrune = DateTime.UtcNow;
            var cutoff = _lastPrune.AddMinutes(-2);
            foreach (var (k, w) in _rates) if (w.Started < cutoff) _rates.TryRemove(k, out _);
            foreach (var (k, t) in _botSessions) if (t < _lastPrune - SessionLength) _botSessions.TryRemove(k, out _);
        }

        private sealed class RateWindow
        {
            public readonly record struct Snapshot(int Requests, int PageViews);
            public DateTime Started = DateTime.UtcNow;
            private int _requests, _pageViews;

            public Snapshot Add(DateTime now, bool pv)
            {
                if (now - Started > TimeSpan.FromMinutes(1))
                {
                    Started = now;
                    _requests = 0;
                    _pageViews = 0;
                }
                return new Snapshot(Interlocked.Increment(ref _requests), pv ? Interlocked.Increment(ref _pageViews) : _pageViews);
            }
        }

        private sealed class BotAggregate
        {
            private readonly DateTime _day;
            private readonly string _name, _type;
            private int _hits;
            private string _lastPath = "/";
            private DateTime _lastSeen;
            private readonly object _gate = new();

            public BotAggregate(DateTime day, string name, string type)
            {
                _day = day;
                _name = name;
                _type = type;
                _lastSeen = DateTime.UtcNow;
            }

            public void Add(string path)
            {
                lock (_gate)
                {
                    _hits++;
                    _lastPath = path;
                    _lastSeen = DateTime.UtcNow;
                }
            }

            public BotHitRecord? Take()
            {
                lock (_gate)
                {
                    if (_hits == 0) return null;
                    var hits = _hits;
                    _hits = 0;
                    return new BotHitRecord { Day = _day, Name = _name, Type = _type, Hits = hits, LastPath = _lastPath, LastSeen = _lastSeen };
                }
            }
        }
    }
}
