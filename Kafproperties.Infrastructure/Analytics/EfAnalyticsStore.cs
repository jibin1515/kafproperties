using Kafproperties.Application.Analytics;
using Kafproperties.Domain.Entities;
using Kafproperties.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Kafproperties.Infrastructure.Analytics
{
    public sealed class EfAnalyticsStore : IAnalyticsStore
    {
        private readonly IServiceScopeFactory _scopeFactory;

        public EfAnalyticsStore(IServiceScopeFactory scopeFactory)
        {
            _scopeFactory = scopeFactory;
        }

        public bool IsConfigured => true;

        public async Task WarmUpAsync(CancellationToken ct = default)
        {
            using var scope = _scopeFactory.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<KafpropertiesDbContext>();
            await db.AnalyticsSessions.Take(1).ToListAsync(ct);
        }

        public async Task CreateSessionAsync(SessionRecord s, PageViewRecord firstPage, CancellationToken ct = default)
        {
            using var scope = _scopeFactory.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<KafpropertiesDbContext>();

            db.AnalyticsSessions.Add(new AnalyticsSession
            {
                Id = s.Id,
                VisitorId = s.VisitorId,
                IsNew = s.IsNew,
                StartedAt = s.StartedAt,
                LastSeenAt = s.LastSeenAt,
                PageCount = s.PageCount,
                EngagedSec = s.EngagedSec,
                EventCount = s.EventCount,
                LeadCount = s.LeadCount,
                LandingPage = s.LandingPage,
                ExitPage = s.ExitPage,
                Source = s.Source,
                Medium = s.Medium,
                Campaign = s.Campaign,
                ReferrerHost = s.ReferrerHost,
                Referrer = s.Referrer,
                Device = s.Device,
                DeviceType = s.DeviceType,
                Os = s.Os,
                Browser = s.Browser,
                Language = s.Language,
                SiteLanguage = s.SiteLanguage,
                ScreenWidth = s.ScreenWidth,
                Country = s.Country,
                CountryCode = s.CountryCode,
                City = s.City,
                Region = s.Region,
                Lat = s.Lat,
                Lng = s.Lng,
                ExactLocation = s.ExactLocation,
                IpHash = s.IpHash,
                IsBot = s.IsBot,
                BotType = s.BotType,
                BotName = s.BotName,
                BotScore = s.BotScore,
                Legacy = s.Legacy
            });

            db.AnalyticsPageviews.Add(new AnalyticsPageview
            {
                Id = firstPage.Id,
                SessionId = firstPage.SessionId,
                VisitorId = firstPage.VisitorId,
                At = firstPage.At,
                Path = firstPage.Path,
                Title = firstPage.Title,
                EngagedSec = firstPage.EngagedSec,
                ScrollPct = firstPage.ScrollPct
            });

            await db.SaveChangesAsync(ct);
        }

        public async Task AppendPageViewAsync(string sessionId, PageViewRecord page, CancellationToken ct = default)
        {
            using var scope = _scopeFactory.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<KafpropertiesDbContext>();

            var session = await db.AnalyticsSessions.FindAsync([sessionId], ct);
            if (session != null)
            {
                session.PageCount++;
                session.LastSeenAt = page.At;
                session.ExitPage = page.Path;
            }

            db.AnalyticsPageviews.Add(new AnalyticsPageview
            {
                Id = page.Id,
                SessionId = page.SessionId,
                VisitorId = page.VisitorId,
                At = page.At,
                Path = page.Path,
                Title = page.Title,
                EngagedSec = page.EngagedSec,
                ScrollPct = page.ScrollPct
            });

            await db.SaveChangesAsync(ct);
        }

        public async Task AddEngagementAsync(string sessionId, string pageViewId, int deltaSec, int scrollPct, DateTime at, CancellationToken ct = default)
        {
            using var scope = _scopeFactory.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<KafpropertiesDbContext>();

            var session = await db.AnalyticsSessions.FindAsync([sessionId], ct);
            if (session != null)
            {
                session.EngagedSec += deltaSec;
                session.LastSeenAt = at;
            }

            var pv = await db.AnalyticsPageviews.FindAsync([pageViewId], ct);
            if (pv != null)
            {
                pv.EngagedSec += deltaSec;
                if (scrollPct > pv.ScrollPct) pv.ScrollPct = scrollPct;
            }

            await db.SaveChangesAsync(ct);
        }

        public async Task AddEventAsync(EventRecord ev, CancellationToken ct = default)
        {
            using var scope = _scopeFactory.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<KafpropertiesDbContext>();

            var session = await db.AnalyticsSessions.FindAsync([ev.SessionId], ct);
            if (session != null)
            {
                session.EventCount++;
                session.LastSeenAt = ev.At;
            }

            db.AnalyticsEvents.Add(new AnalyticsEvent
            {
                Id = ev.Id,
                SessionId = ev.SessionId,
                VisitorId = ev.VisitorId,
                At = ev.At,
                Type = ev.Type,
                Label = ev.Label,
                Page = ev.Page
            });

            await db.SaveChangesAsync(ct);
        }

        public async Task AddLeadAsync(LeadRecord lead, CancellationToken ct = default)
        {
            using var scope = _scopeFactory.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<KafpropertiesDbContext>();

            if (!string.IsNullOrEmpty(lead.SessionId))
            {
                var session = await db.AnalyticsSessions.FindAsync([lead.SessionId], ct);
                if (session != null) session.LeadCount++;
            }

            db.AnalyticsLeads.Add(new AnalyticsLead
            {
                Id = lead.Id,
                SessionId = lead.SessionId,
                VisitorId = lead.VisitorId,
                At = lead.At,
                Type = lead.Type,
                EnquiryId = lead.EnquiryId,
                Page = lead.Page,
                Country = lead.Country,
                CountryCode = lead.CountryCode,
                City = lead.City,
                Lat = lead.Lat,
                Lng = lead.Lng
            });

            await db.SaveChangesAsync(ct);
        }

        public async Task AddBotHitsAsync(IReadOnlyCollection<BotHitRecord> hits, CancellationToken ct = default)
        {
            if (hits == null || hits.Count == 0) return;

            using var scope = _scopeFactory.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<KafpropertiesDbContext>();

            foreach (var h in hits)
            {
                var existing = await db.AnalyticsBotHits.FirstOrDefaultAsync(b => b.Day == h.Day && b.Name == h.Name, ct);
                if (existing != null)
                {
                    existing.Hits += h.Hits;
                    existing.LastSeen = h.LastSeen;
                    existing.LastPath = h.LastPath;
                }
                else
                {
                    db.AnalyticsBotHits.Add(new AnalyticsBotHit
                    {
                        Day = h.Day,
                        Name = h.Name,
                        Type = h.Type,
                        Hits = h.Hits,
                        LastPath = h.LastPath,
                        LastSeen = h.LastSeen
                    });
                }
            }

            await db.SaveChangesAsync(ct);
        }

        public async Task<IReadOnlyList<SessionRecord>> GetSessionsAsync(DateTime fromUtc, DateTime toUtc, int limit, CancellationToken ct = default)
        {
            using var scope = _scopeFactory.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<KafpropertiesDbContext>();
            var list = await db.AnalyticsSessions.AsNoTracking()
                .Where(s => s.StartedAt >= fromUtc && s.StartedAt < toUtc)
                .OrderByDescending(s => s.StartedAt).Take(limit).ToListAsync(ct);
            return list.Select(MapSession).ToList();
        }

        public async Task<IReadOnlyList<PageViewRecord>> GetPageViewsAsync(DateTime fromUtc, DateTime toUtc, int limit, CancellationToken ct = default)
        {
            using var scope = _scopeFactory.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<KafpropertiesDbContext>();
            var list = await db.AnalyticsPageviews.AsNoTracking()
                .Where(p => p.At >= fromUtc && p.At < toUtc)
                .OrderByDescending(p => p.At).Take(limit).ToListAsync(ct);
            return list.Select(MapPageView).ToList();
        }

        public async Task<IReadOnlyList<EventRecord>> GetEventsAsync(DateTime fromUtc, DateTime toUtc, int limit, CancellationToken ct = default)
        {
            using var scope = _scopeFactory.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<KafpropertiesDbContext>();
            var list = await db.AnalyticsEvents.AsNoTracking()
                .Where(e => e.At >= fromUtc && e.At < toUtc)
                .OrderByDescending(e => e.At).Take(limit).ToListAsync(ct);
            return list.Select(MapEvent).ToList();
        }

        public async Task<IReadOnlyList<LeadRecord>> GetLeadsAsync(DateTime fromUtc, DateTime toUtc, int limit, CancellationToken ct = default)
        {
            using var scope = _scopeFactory.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<KafpropertiesDbContext>();
            var list = await db.AnalyticsLeads.AsNoTracking()
                .Where(l => l.At >= fromUtc && l.At < toUtc)
                .OrderByDescending(l => l.At).Take(limit).ToListAsync(ct);
            return list.Select(MapLead).ToList();
        }

        public async Task<IReadOnlyList<BotHitRecord>> GetBotHitsAsync(DateTime fromUtc, DateTime toUtc, int limit, CancellationToken ct = default)
        {
            using var scope = _scopeFactory.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<KafpropertiesDbContext>();
            var list = await db.AnalyticsBotHits.AsNoTracking()
                .Where(b => b.LastSeen >= fromUtc && b.LastSeen < toUtc)
                .OrderByDescending(b => b.LastSeen).Take(limit).ToListAsync(ct);
            return list.Select(MapBotHit).ToList();
        }

        public async Task<AnalyticsChanges> GetChangesSinceAsync(DateTime sinceUtc, int limit, CancellationToken ct = default)
        {
            using var scope = _scopeFactory.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<KafpropertiesDbContext>();

            var sessions = await db.AnalyticsSessions.AsNoTracking().Where(s => s.LastSeenAt >= sinceUtc).Take(limit).ToListAsync(ct);
            var pageViews = await db.AnalyticsPageviews.AsNoTracking().Where(p => p.At >= sinceUtc).Take(limit).ToListAsync(ct);
            var events = await db.AnalyticsEvents.AsNoTracking().Where(e => e.At >= sinceUtc).Take(limit).ToListAsync(ct);
            var leads = await db.AnalyticsLeads.AsNoTracking().Where(l => l.At >= sinceUtc).Take(limit).ToListAsync(ct);
            var botHits = await db.AnalyticsBotHits.AsNoTracking().Where(b => b.LastSeen >= sinceUtc).Take(limit).ToListAsync(ct);

            return new AnalyticsChanges(
                sessions.Select(MapSession).ToList(),
                pageViews.Select(MapPageView).ToList(),
                events.Select(MapEvent).ToList(),
                leads.Select(MapLead).ToList(),
                botHits.Select(MapBotHit).ToList());
        }

        private static SessionRecord MapSession(AnalyticsSession s) => new()
        {
            Id = s.Id, VisitorId = s.VisitorId, IsNew = s.IsNew, StartedAt = s.StartedAt, LastSeenAt = s.LastSeenAt,
            PageCount = s.PageCount, EngagedSec = s.EngagedSec, EventCount = s.EventCount, LeadCount = s.LeadCount,
            LandingPage = s.LandingPage, ExitPage = s.ExitPage, Source = s.Source, Medium = s.Medium, Campaign = s.Campaign,
            ReferrerHost = s.ReferrerHost, Referrer = s.Referrer, Device = s.Device, DeviceType = s.DeviceType,
            Os = s.Os, Browser = s.Browser, Language = s.Language, SiteLanguage = s.SiteLanguage, ScreenWidth = s.ScreenWidth,
            Country = s.Country, CountryCode = s.CountryCode, City = s.City, Region = s.Region, Lat = s.Lat, Lng = s.Lng,
            ExactLocation = s.ExactLocation, IpHash = s.IpHash, IsBot = s.IsBot, BotType = s.BotType, BotName = s.BotName,
            BotScore = s.BotScore, Legacy = s.Legacy
        };

        private static PageViewRecord MapPageView(AnalyticsPageview p) => new()
        {
            Id = p.Id, SessionId = p.SessionId, VisitorId = p.VisitorId, At = p.At, Path = p.Path,
            Title = p.Title, EngagedSec = p.EngagedSec, ScrollPct = p.ScrollPct
        };

        private static EventRecord MapEvent(AnalyticsEvent e) => new()
        {
            Id = e.Id, SessionId = e.SessionId, VisitorId = e.VisitorId, At = e.At, Type = e.Type, Label = e.Label, Page = e.Page
        };

        private static LeadRecord MapLead(AnalyticsLead l) => new()
        {
            Id = l.Id, SessionId = l.SessionId, VisitorId = l.VisitorId, At = l.At, Type = l.Type,
            EnquiryId = l.EnquiryId, Page = l.Page, Country = l.Country, CountryCode = l.CountryCode,
            City = l.City, Lat = l.Lat, Lng = l.Lng
        };

        private static BotHitRecord MapBotHit(AnalyticsBotHit b) => new()
        {
            Day = b.Day, Name = b.Name, Type = b.Type, Hits = b.Hits, LastPath = b.LastPath, LastSeen = b.LastSeen
        };
    }
}
