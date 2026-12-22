using Kafproperties.Domain.Entities;
using Kafproperties.Domain.Entities.Common;
using Microsoft.EntityFrameworkCore;

namespace Kafproperties.Infrastructure.Persistence
{
    public class KafpropertiesDbContext : DbContext
    {
        public KafpropertiesDbContext(DbContextOptions<KafpropertiesDbContext> options) : base(options)
        {
        }

        // Homepage Module
        public DbSet<HomeSectionSetting> HomeSectionSettings => Set<HomeSectionSetting>();
        public DbSet<HomeHeroSetting> HomeHeroSettings => Set<HomeHeroSetting>();
        public DbSet<HomeBanner> HomeBanners => Set<HomeBanner>();
        public DbSet<HomeIntro> HomeIntros => Set<HomeIntro>();
        public DbSet<HomeService> HomeServices => Set<HomeService>();
        public DbSet<HomeProperty> HomeProperties => Set<HomeProperty>();
        public DbSet<HomeNews> HomeNews => Set<HomeNews>();

        // Origin Modules & Pages
        public DbSet<Service> Services => Set<Service>();
        public DbSet<ServiceFeature> ServiceFeatures => Set<ServiceFeature>();
        public DbSet<PropertyCategory> PropertyCategories => Set<PropertyCategory>();
        public DbSet<Property> Properties => Set<Property>();
        public DbSet<PropertyGalleryImage> PropertyGalleryImages => Set<PropertyGalleryImage>();
        public DbSet<NewsArticle> NewsArticles => Set<NewsArticle>();
        public DbSet<NewsGalleryImage> NewsGalleryImages => Set<NewsGalleryImage>();
        public DbSet<PageSetting> Pages => Set<PageSetting>();

        // About Module
        public DbSet<AboutOverview> AboutOverviews => Set<AboutOverview>();
        public DbSet<AboutPresenceItem> AboutPresenceItems => Set<AboutPresenceItem>();
        public DbSet<VisionMissionSetting> VisionMissionSettings => Set<VisionMissionSetting>();
        public DbSet<CoreValueItem> CoreValueItems => Set<CoreValueItem>();
        public DbSet<BoardMember> BoardMembers => Set<BoardMember>();

        // Contact, Social, Auth & SMTP
        public DbSet<ContactSetting> ContactSettings => Set<ContactSetting>();
        public DbSet<ContactInquiry> ContactInquiries => Set<ContactInquiry>();
        public DbSet<ContactSubject> ContactSubjects => Set<ContactSubject>();
        public DbSet<SocialMediaLink> SocialMediaLinks => Set<SocialMediaLink>();
        public DbSet<SmtpSetting> SmtpSettings => Set<SmtpSetting>();
        public DbSet<AdminAccount> AdminAccounts => Set<AdminAccount>();

        // Analytics Module
        public DbSet<AnalyticsSession> AnalyticsSessions => Set<AnalyticsSession>();
        public DbSet<AnalyticsPageview> AnalyticsPageviews => Set<AnalyticsPageview>();
        public DbSet<AnalyticsEvent> AnalyticsEvents => Set<AnalyticsEvent>();
        public DbSet<AnalyticsLead> AnalyticsLeads => Set<AnalyticsLead>();
        public DbSet<AnalyticsBotHit> AnalyticsBotHits => Set<AnalyticsBotHit>();

        // SEO & Social Preview Modules
        public DbSet<SeoSocial> SeoSocials => Set<SeoSocial>();
        public DbSet<SocialSetting> SocialSettings => Set<SocialSetting>();
        public DbSet<SeoSetting> SeoSettings => Set<SeoSetting>();
        public DbSet<SeoPageRule> SeoPageRules => Set<SeoPageRule>();
        public DbSet<SeoRedirect> SeoRedirects => Set<SeoRedirect>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<HomeSectionSetting>(entity =>
            {
                entity.ToTable("HomeSectionSettings");
                entity.Property(e => e.SectionKey).HasMaxLength(64).IsRequired();
                entity.Property(e => e.SectionName).HasMaxLength(150).IsRequired();
                entity.HasIndex(e => e.SectionKey).IsUnique();
            });

            modelBuilder.Entity<HomeHeroSetting>(entity =>
            {
                entity.ToTable("HomeHeroSettings");
                entity.Property(e => e.Tagline).HasMaxLength(300);
                entity.Property(e => e.TaglineAr).HasMaxLength(300);
                entity.Property(e => e.LogoPath).HasMaxLength(500);
                entity.Property(e => e.LogoAltText).HasMaxLength(300);
            });

            modelBuilder.Entity<HomeBanner>(entity =>
            {
                entity.ToTable("HomeBanners");
                entity.Property(e => e.Title).HasMaxLength(300);
                entity.Property(e => e.TitleAr).HasMaxLength(300);
                entity.Property(e => e.Description).HasMaxLength(500);
                entity.Property(e => e.DescriptionAr).HasMaxLength(500);
                entity.Property(e => e.ButtonText).HasMaxLength(100);
                entity.Property(e => e.ButtonTextAr).HasMaxLength(100);
                entity.Property(e => e.ButtonLink).HasMaxLength(500);
                entity.Property(e => e.MediaType).HasMaxLength(20).IsRequired();
                entity.Property(e => e.MediaPath).HasMaxLength(500).IsRequired();
                entity.Property(e => e.MediaAltText).HasMaxLength(300);
            });

            modelBuilder.Entity<HomeIntro>(entity =>
            {
                entity.ToTable("HomeIntros");
                entity.Property(e => e.Title).HasMaxLength(300);
                entity.Property(e => e.TitleAr).HasMaxLength(300);
            });

            modelBuilder.Entity<HomeService>(entity =>
            {
                entity.ToTable("HomeServices");
                entity.Property(e => e.SidePanelTitle).HasMaxLength(150);
                entity.Property(e => e.SidePanelTitleAr).HasMaxLength(150);
                entity.Property(e => e.Title).HasMaxLength(300);
                entity.Property(e => e.TitleAr).HasMaxLength(300);
                entity.Property(e => e.Image1Path).HasMaxLength(500);
                entity.Property(e => e.Image1AltText).HasMaxLength(300);
                entity.Property(e => e.Image2Path).HasMaxLength(500);
                entity.Property(e => e.Image2AltText).HasMaxLength(300);
                entity.Property(e => e.ButtonText).HasMaxLength(100);
                entity.Property(e => e.ButtonTextAr).HasMaxLength(100);
                entity.Property(e => e.ButtonLink).HasMaxLength(500);
            });

            modelBuilder.Entity<HomeProperty>(entity =>
            {
                entity.ToTable("HomeProperties");
                entity.Property(e => e.SidePanelTitle).HasMaxLength(150);
                entity.Property(e => e.SidePanelTitleAr).HasMaxLength(150);
                entity.Property(e => e.SidePanelLocations).HasMaxLength(500);
                entity.Property(e => e.SidePanelLocationsAr).HasMaxLength(500);
                entity.Property(e => e.Title).HasMaxLength(300);
                entity.Property(e => e.TitleAr).HasMaxLength(300);
            });

            modelBuilder.Entity<HomeNews>(entity =>
            {
                entity.ToTable("HomeNews");
                entity.Property(e => e.SidePanelTitle).HasMaxLength(150);
                entity.Property(e => e.SidePanelTitleAr).HasMaxLength(150);
                entity.Property(e => e.Title).HasMaxLength(300);
                entity.Property(e => e.TitleAr).HasMaxLength(300);
            });

            modelBuilder.Entity<Service>(entity =>
            {
                entity.ToTable("Services");
                entity.Property(e => e.Title).HasMaxLength(250).IsRequired();
                entity.Property(e => e.TitleAr).HasMaxLength(250);
                entity.Property(e => e.PageUrl).HasMaxLength(200).IsRequired();
                entity.Property(e => e.CardImagePath).HasMaxLength(500);
                entity.Property(e => e.CardImageAltText).HasMaxLength(300);
                entity.Property(e => e.DetailImagePath).HasMaxLength(500);
                entity.Property(e => e.DetailImageAltText).HasMaxLength(300);
                entity.Property(e => e.BannerImagePath).HasMaxLength(500);
                entity.Property(e => e.BannerImageAltText).HasMaxLength(300);
                entity.Property(e => e.ButtonText).HasMaxLength(100);
                entity.Property(e => e.ButtonTextAr).HasMaxLength(100);
                entity.Property(e => e.FeaturesSectionTitle).HasMaxLength(200);
                entity.Property(e => e.FeaturesSectionTitleAr).HasMaxLength(200);
                entity.Property(e => e.MetaTitle).HasMaxLength(300);
                entity.Property(e => e.MetaTitleAr).HasMaxLength(300);
                entity.HasIndex(e => e.PageUrl).IsUnique();
            });

            modelBuilder.Entity<ServiceFeature>(entity =>
            {
                entity.ToTable("ServiceFeatures");
                entity.Property(e => e.Title).HasMaxLength(250).IsRequired();
                entity.Property(e => e.TitleAr).HasMaxLength(250);
                entity.Property(e => e.ImagePath).HasMaxLength(500);
                entity.Property(e => e.ImageAltText).HasMaxLength(300);
                entity.HasOne(e => e.Service)
                      .WithMany(s => s.Features)
                      .HasForeignKey(e => e.ServiceId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<PropertyCategory>(entity =>
            {
                entity.ToTable("PropertyCategories");
                entity.Property(e => e.Name).HasMaxLength(200).IsRequired();
                entity.Property(e => e.NameAr).HasMaxLength(200);
                entity.Property(e => e.Slug).HasMaxLength(200).IsRequired();
                entity.HasIndex(e => e.Slug).IsUnique();
            });

            modelBuilder.Entity<Property>(entity =>
            {
                entity.ToTable("Properties");
                entity.Property(e => e.Title).HasMaxLength(250).IsRequired();
                entity.Property(e => e.TitleAr).HasMaxLength(250);
                entity.Property(e => e.PageUrl).HasMaxLength(200).IsRequired();
                entity.Property(e => e.CategoryLabel).HasMaxLength(150);
                entity.Property(e => e.CategoryLabelAr).HasMaxLength(150);
                entity.Property(e => e.ClientName).HasMaxLength(200);
                entity.Property(e => e.ClientNameAr).HasMaxLength(200);
                entity.Property(e => e.Industry).HasMaxLength(150);
                entity.Property(e => e.IndustryAr).HasMaxLength(150);
                entity.Property(e => e.ServicesSummary).HasMaxLength(250);
                entity.Property(e => e.ServicesSummaryAr).HasMaxLength(250);
                entity.Property(e => e.WebsiteUrl).HasMaxLength(500);
                entity.Property(e => e.Location).HasMaxLength(200);
                entity.Property(e => e.LocationAr).HasMaxLength(200);
                entity.Property(e => e.CardImagePath).HasMaxLength(500);
                entity.Property(e => e.CardImageAltText).HasMaxLength(300);
                entity.Property(e => e.DetailImagePath).HasMaxLength(500);
                entity.Property(e => e.DetailImageAltText).HasMaxLength(300);
                entity.Property(e => e.BannerImagePath).HasMaxLength(500);
                entity.Property(e => e.BannerImageAltText).HasMaxLength(300);
                entity.Property(e => e.ButtonText).HasMaxLength(100);
                entity.Property(e => e.ButtonTextAr).HasMaxLength(100);
                entity.Property(e => e.MetaTitle).HasMaxLength(300);
                entity.Property(e => e.MetaTitleAr).HasMaxLength(300);
                entity.HasIndex(e => e.PageUrl).IsUnique();
                entity.HasOne(e => e.PropertyCategory)
                      .WithMany(c => c.Properties)
                      .HasForeignKey(e => e.PropertyCategoryId)
                      .OnDelete(DeleteBehavior.SetNull);
            });

            modelBuilder.Entity<PropertyGalleryImage>(entity =>
            {
                entity.ToTable("PropertyGalleryImages");
                entity.Property(e => e.ImagePath).HasMaxLength(500).IsRequired();
                entity.Property(e => e.AltText).HasMaxLength(300);
                entity.HasOne(e => e.Property)
                      .WithMany(p => p.GalleryImages)
                      .HasForeignKey(e => e.PropertyId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<NewsArticle>(entity =>
            {
                entity.ToTable("NewsArticles");
                entity.Property(e => e.ArticleType).HasMaxLength(30).IsRequired();
                entity.Property(e => e.Title).HasMaxLength(300).IsRequired();
                entity.Property(e => e.TitleAr).HasMaxLength(300);
                entity.Property(e => e.PageUrl).HasMaxLength(200).IsRequired();
                entity.Property(e => e.Category).HasMaxLength(150);
                entity.Property(e => e.CategoryAr).HasMaxLength(150);
                entity.Property(e => e.CardImagePath).HasMaxLength(500);
                entity.Property(e => e.CardImageAltText).HasMaxLength(300);
                entity.Property(e => e.DetailImagePath).HasMaxLength(500);
                entity.Property(e => e.DetailImageAltText).HasMaxLength(300);
                entity.Property(e => e.BannerImagePath).HasMaxLength(500);
                entity.Property(e => e.BannerImageAltText).HasMaxLength(300);
                entity.Property(e => e.ButtonText).HasMaxLength(100);
                entity.Property(e => e.ButtonTextAr).HasMaxLength(100);
                entity.Property(e => e.MetaTitle).HasMaxLength(300);
                entity.Property(e => e.MetaTitleAr).HasMaxLength(300);
                entity.HasIndex(e => e.PageUrl).IsUnique();
            });

            modelBuilder.Entity<NewsGalleryImage>(entity =>
            {
                entity.ToTable("NewsGalleryImages");
                entity.Property(e => e.ImagePath).HasMaxLength(500).IsRequired();
                entity.Property(e => e.AltText).HasMaxLength(300);
                entity.HasOne(e => e.NewsArticle)
                      .WithMany(n => n.GalleryImages)
                      .HasForeignKey(e => e.NewsArticleId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<PageSetting>(entity =>
            {
                entity.ToTable("Pages");
                entity.Property(e => e.DisplayOrder).HasDefaultValue(0);
                entity.Property(e => e.IsPermanent).HasDefaultValue(false);
                entity.Property(e => e.PageSlug).HasMaxLength(200).IsRequired();
                entity.Property(e => e.PageName).HasMaxLength(200).IsRequired();
                entity.Property(e => e.PageNameAr).HasMaxLength(200);
                entity.Property(e => e.ShowOnFooter).HasDefaultValue(false);
                entity.Property(e => e.BannerTitle).HasMaxLength(300);
                entity.Property(e => e.BannerTitleAr).HasMaxLength(300);
                entity.Property(e => e.BannerImagePath).HasMaxLength(500);
                entity.Property(e => e.BannerAltText).HasMaxLength(300);
                entity.Property(e => e.BreadcrumbLabel).HasMaxLength(200);
                entity.Property(e => e.BreadcrumbLabelAr).HasMaxLength(200);
                entity.Property(e => e.MetaTitle).HasMaxLength(300);
                entity.Property(e => e.MetaTitleAr).HasMaxLength(300);
                entity.HasIndex(e => e.PageSlug).IsUnique();
            });

            modelBuilder.Entity<AboutOverview>(entity =>
            {
                entity.ToTable("AboutOverviews");
                entity.Property(e => e.SectionLabel).HasMaxLength(150);
                entity.Property(e => e.SectionLabelAr).HasMaxLength(150);
                entity.Property(e => e.Title).HasMaxLength(300);
                entity.Property(e => e.TitleAr).HasMaxLength(300);
                entity.Property(e => e.ImagePath).HasMaxLength(500);
                entity.Property(e => e.ImageAltText).HasMaxLength(300);
                entity.Property(e => e.PresenceTitle).HasMaxLength(300);
                entity.Property(e => e.PresenceTitleAr).HasMaxLength(300);
                entity.Property(e => e.PresenceImagePath).HasMaxLength(500);
                entity.Property(e => e.PresenceImageAltText).HasMaxLength(300);
                entity.Property(e => e.RegionalSectionTitle).HasMaxLength(300);
                entity.Property(e => e.RegionalSectionTitleAr).HasMaxLength(300);
            });

            modelBuilder.Entity<AboutPresenceItem>(entity =>
            {
                entity.ToTable("AboutPresenceItems");
                entity.Property(e => e.Title).HasMaxLength(200).IsRequired();
                entity.Property(e => e.TitleAr).HasMaxLength(200);
                entity.Property(e => e.ImagePath).HasMaxLength(500);
                entity.Property(e => e.ImageAltText).HasMaxLength(300);
            });

            modelBuilder.Entity<VisionMissionSetting>(entity =>
            {
                entity.ToTable("VisionMissionSettings");
                entity.Property(e => e.VisionTitle).HasMaxLength(200);
                entity.Property(e => e.VisionTitleAr).HasMaxLength(200);
                entity.Property(e => e.VisionImagePath).HasMaxLength(500);
                entity.Property(e => e.VisionImageAltText).HasMaxLength(300);
                entity.Property(e => e.MissionTitle).HasMaxLength(200);
                entity.Property(e => e.MissionTitleAr).HasMaxLength(200);
                entity.Property(e => e.MissionImagePath).HasMaxLength(500);
                entity.Property(e => e.MissionImageAltText).HasMaxLength(300);
                entity.Property(e => e.ValuesTitle).HasMaxLength(200);
                entity.Property(e => e.ValuesTitleAr).HasMaxLength(200);
                entity.Property(e => e.ValuesImagePath).HasMaxLength(500);
                entity.Property(e => e.ValuesImageAltText).HasMaxLength(300);
            });

            modelBuilder.Entity<CoreValueItem>(entity =>
            {
                entity.ToTable("CoreValueItems");
                entity.Property(e => e.Title).HasMaxLength(200).IsRequired();
                entity.Property(e => e.TitleAr).HasMaxLength(200);
            });

            modelBuilder.Entity<BoardMember>(entity =>
            {
                entity.ToTable("BoardMembers");
                entity.Property(e => e.Name).HasMaxLength(200).IsRequired();
                entity.Property(e => e.NameAr).HasMaxLength(200);
                entity.Property(e => e.RoleTitle).HasMaxLength(200);
                entity.Property(e => e.RoleTitleAr).HasMaxLength(200);
                entity.Property(e => e.ImagePath).HasMaxLength(500);
                entity.Property(e => e.ImageAltText).HasMaxLength(300);
                entity.Property(e => e.FacebookUrl).HasMaxLength(500);
                entity.Property(e => e.InstagramUrl).HasMaxLength(500);
                entity.Property(e => e.LinkedInUrl).HasMaxLength(500);
            });

            modelBuilder.Entity<ContactSetting>(entity =>
            {
                entity.ToTable("ContactSettings");
                entity.Property(e => e.CallTitle).HasMaxLength(150);
                entity.Property(e => e.CallTitleAr).HasMaxLength(150);
                entity.Property(e => e.Phone1).HasMaxLength(60);
                entity.Property(e => e.Phone2).HasMaxLength(60);
                entity.Property(e => e.EmailTitle).HasMaxLength(150);
                entity.Property(e => e.EmailTitleAr).HasMaxLength(150);
                entity.Property(e => e.Email1).HasMaxLength(200);
                entity.Property(e => e.Email2).HasMaxLength(200);
                entity.Property(e => e.AddressTitle).HasMaxLength(150);
                entity.Property(e => e.AddressTitleAr).HasMaxLength(150);
                entity.Property(e => e.Address).HasMaxLength(500);
                entity.Property(e => e.AddressAr).HasMaxLength(500);
                entity.Property(e => e.HomeFormSubTitle).HasMaxLength(250);
                entity.Property(e => e.HomeFormSubTitleAr).HasMaxLength(250);
                entity.Property(e => e.HomeFormTitle).HasMaxLength(250);
                entity.Property(e => e.HomeFormTitleAr).HasMaxLength(250);
                entity.Property(e => e.HomeAddressTitle).HasMaxLength(150);
                entity.Property(e => e.HomeAddressTitleAr).HasMaxLength(150);
                entity.Property(e => e.HomeAddress).HasMaxLength(500);
                entity.Property(e => e.HomeAddressAr).HasMaxLength(500);
                entity.Property(e => e.FormSubTitle).HasMaxLength(200);
                entity.Property(e => e.FormSubTitleAr).HasMaxLength(200);
                entity.Property(e => e.FormTitle).HasMaxLength(300);
                entity.Property(e => e.FormTitleAr).HasMaxLength(300);
                entity.Property(e => e.FormBackgroundImagePath).HasMaxLength(500);
                entity.Property(e => e.FormBackgroundImageAltText).HasMaxLength(300);
                entity.Property(e => e.MapEmbedUrl).HasMaxLength(1500);
                entity.Property(e => e.CopyrightText).HasMaxLength(300);
                entity.Property(e => e.CopyrightTextAr).HasMaxLength(300);
            });

            modelBuilder.Entity<ContactInquiry>(entity =>
            {
                entity.ToTable("ContactInquiries");
                entity.Property(e => e.Name).HasMaxLength(200).IsRequired();
                entity.Property(e => e.Email).HasMaxLength(200).IsRequired();
                entity.Property(e => e.PhoneNumber).HasMaxLength(60);
                entity.Property(e => e.Subject).HasMaxLength(200);
                entity.Property(e => e.Message).IsRequired();
            });

            modelBuilder.Entity<SocialMediaLink>(entity =>
            {
                entity.ToTable("SocialMediaLinks");
                entity.Property(e => e.Name).HasMaxLength(100).IsRequired();
                entity.Property(e => e.Url).HasMaxLength(500).IsRequired();
                entity.Property(e => e.IconClass).HasMaxLength(100).IsRequired();
            });

            modelBuilder.Entity<ContactSubject>(entity =>
            {
                entity.ToTable("ContactSubjects");
                entity.Property(e => e.Title).HasMaxLength(200).IsRequired();
                entity.Property(e => e.TitleAr).HasMaxLength(200);
            });

            modelBuilder.Entity<SmtpSetting>(entity =>
            {
                entity.ToTable("SmtpSettings");
                entity.Property(e => e.PurposeKey).HasMaxLength(50).IsRequired();
                entity.Property(e => e.SmtpHost).HasMaxLength(250);
                entity.Property(e => e.Username).HasMaxLength(250);
                entity.Property(e => e.Password).HasMaxLength(500);
                entity.Property(e => e.FromName).HasMaxLength(200);
                entity.Property(e => e.FromEmail).HasMaxLength(250);
                entity.Property(e => e.NotificationRecipients).HasMaxLength(2000);
                entity.HasIndex(e => e.PurposeKey).IsUnique();
            });

            modelBuilder.Entity<AdminAccount>(entity =>
            {
                entity.ToTable("AdminAccounts");
                entity.Property(e => e.Email).HasMaxLength(200).IsRequired();
                entity.Property(e => e.DisplayName).HasMaxLength(200).IsRequired();
                entity.Property(e => e.PasswordHash).HasMaxLength(256).IsRequired();
                entity.Property(e => e.PasswordSalt).HasMaxLength(128).IsRequired();
                entity.HasIndex(e => e.Email).IsUnique();
            });

            modelBuilder.Entity<AnalyticsSession>(entity =>
            {
                entity.ToTable("AnalyticsSessions");
                entity.HasKey(s => s.Id);
                entity.Property(s => s.Id).HasMaxLength(64);
                entity.Property(s => s.VisitorId).HasMaxLength(64);
                entity.Property(s => s.IpHash).HasMaxLength(128);
                entity.Property(s => s.LandingPage).HasMaxLength(500);
                entity.Property(s => s.ExitPage).HasMaxLength(500);
                entity.Property(s => s.Source).HasMaxLength(150);
                entity.Property(s => s.Medium).HasMaxLength(150);
                entity.Property(s => s.Campaign).HasMaxLength(200);
                entity.Property(s => s.ReferrerHost).HasMaxLength(250);
                entity.Property(s => s.Referrer).HasMaxLength(1000);
                entity.Property(s => s.Device).HasMaxLength(150);
                entity.Property(s => s.DeviceType).HasMaxLength(50);
                entity.Property(s => s.Os).HasMaxLength(100);
                entity.Property(s => s.Browser).HasMaxLength(100);
                entity.Property(s => s.Language).HasMaxLength(50);
                entity.Property(s => s.SiteLanguage).HasMaxLength(20);
                entity.Property(s => s.Country).HasMaxLength(150);
                entity.Property(s => s.CountryCode).HasMaxLength(16);
                entity.Property(s => s.City).HasMaxLength(150);
                entity.Property(s => s.Region).HasMaxLength(150);
                entity.Property(s => s.BotType).HasMaxLength(64);
                entity.Property(s => s.BotName).HasMaxLength(150);
                entity.HasIndex(s => s.StartedAt);
                entity.HasIndex(s => s.LastSeenAt);
                entity.HasIndex(s => s.VisitorId);
                entity.HasIndex(s => s.IsBot);
            });

            modelBuilder.Entity<AnalyticsPageview>(entity =>
            {
                entity.ToTable("AnalyticsPageviews");
                entity.HasKey(p => p.Id);
                entity.Property(p => p.Id).HasMaxLength(64);
                entity.Property(p => p.SessionId).HasMaxLength(64);
                entity.Property(p => p.VisitorId).HasMaxLength(64);
                entity.Property(p => p.Path).HasMaxLength(500);
                entity.Property(p => p.Title).HasMaxLength(300);
                entity.HasIndex(p => p.At);
                entity.HasIndex(p => p.SessionId);
            });

            modelBuilder.Entity<AnalyticsEvent>(entity =>
            {
                entity.ToTable("AnalyticsEvents");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).HasMaxLength(64);
                entity.Property(e => e.SessionId).HasMaxLength(64);
                entity.Property(e => e.VisitorId).HasMaxLength(64);
                entity.Property(e => e.Type).HasMaxLength(100);
                entity.Property(e => e.Label).HasMaxLength(300);
                entity.Property(e => e.Page).HasMaxLength(500);
                entity.HasIndex(e => e.At);
                entity.HasIndex(e => e.SessionId);
            });

            modelBuilder.Entity<AnalyticsLead>(entity =>
            {
                entity.ToTable("AnalyticsLeads");
                entity.HasKey(l => l.Id);
                entity.Property(l => l.Id).HasMaxLength(64);
                entity.Property(l => l.SessionId).HasMaxLength(64);
                entity.Property(l => l.VisitorId).HasMaxLength(64);
                entity.Property(l => l.Type).HasMaxLength(100);
                entity.Property(l => l.Page).HasMaxLength(500);
                entity.Property(l => l.Country).HasMaxLength(150);
                entity.Property(l => l.CountryCode).HasMaxLength(16);
                entity.Property(l => l.City).HasMaxLength(150);
                entity.HasIndex(l => l.At);
            });

            modelBuilder.Entity<AnalyticsBotHit>(entity =>
            {
                entity.ToTable("AnalyticsBotHits");
                entity.HasKey(b => b.Id);
                entity.Property(b => b.Name).HasMaxLength(150).IsRequired();
                entity.Property(b => b.Type).HasMaxLength(64).IsRequired();
                entity.Property(b => b.LastPath).HasMaxLength(500);
                entity.HasIndex(b => new { b.Day, b.Name }).IsUnique();
                entity.HasIndex(b => b.LastSeen);
            });

            modelBuilder.Entity<SeoSocial>(entity =>
            {
                entity.ToTable("SeoSocials");
                entity.HasKey(s => s.Id);
                entity.Property(s => s.Path).HasMaxLength(300);
                entity.Property(s => s.Title).HasMaxLength(200);
                entity.Property(s => s.Description).HasMaxLength(500);
                entity.Property(s => s.Image).HasMaxLength(500);
                entity.Property(s => s.Url).HasMaxLength(500);
                entity.HasIndex(s => s.Path).IsUnique();
            });

            modelBuilder.Entity<SocialSetting>(entity =>
            {
                entity.ToTable("SocialSettings");
                entity.HasKey(s => s.Id);
                entity.Property(s => s.Key).HasMaxLength(100);
                entity.Property(s => s.Value).HasMaxLength(1000);
                entity.HasIndex(s => s.Key).IsUnique();
            });

            modelBuilder.Entity<SeoSetting>(entity =>
            {
                entity.ToTable("SeoSettings");
                entity.HasKey(s => s.Id);
                entity.Property(s => s.SettingKey).HasMaxLength(100);
                entity.Property(s => s.SettingValue).HasColumnType("longtext");
                entity.HasIndex(s => s.SettingKey).IsUnique();
            });

            modelBuilder.Entity<SeoPageRule>(entity =>
            {
                entity.ToTable("SeoPageRules");
                entity.HasKey(r => r.Id);
                entity.Property(r => r.Path).HasMaxLength(300);
                entity.Property(r => r.CanonicalUrl).HasMaxLength(500);
                entity.HasIndex(r => r.Path).IsUnique();
            });

            modelBuilder.Entity<SeoRedirect>(entity =>
            {
                entity.ToTable("SeoRedirects");
                entity.HasKey(r => r.Id);
                entity.Property(r => r.FromPath).HasMaxLength(300);
                entity.Property(r => r.ToUrl).HasMaxLength(500);
                entity.HasIndex(r => r.FromPath).IsUnique();
                entity.HasIndex(r => r.IsActive);
            });
        }

        public override int SaveChanges()
        {
            ApplyAuditTimestamps();
            return base.SaveChanges();
        }

        public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            ApplyAuditTimestamps();
            return base.SaveChangesAsync(cancellationToken);
        }

        private void ApplyAuditTimestamps()
        {
            var utcNow = DateTime.UtcNow;
            foreach (var entry in ChangeTracker.Entries<BaseEntity>())
            {
                if (entry.State == EntityState.Added && entry.Entity.CreatedDate == default)
                {
                    entry.Entity.CreatedDate = utcNow;
                }
                else if (entry.State == EntityState.Modified)
                {
                    entry.Entity.UpdatedDate = utcNow;
                }
            }
        }
    }
}
