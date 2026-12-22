using Kafproperties.Application.Analytics;
using Kafproperties.Application.Common;
using Kafproperties.Application.Interfaces;
using Kafproperties.Application.PageSpeed;
using Kafproperties.Application.Services;
using Kafproperties.Infrastructure.Analytics;
using Kafproperties.Infrastructure.PageSpeed;
using Kafproperties.Infrastructure.Persistence;
using Kafproperties.Infrastructure.Repositories;
using Kafproperties.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace Kafproperties.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            var connectionString = configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("Connection string 'DefaultConnection' was not found.");

            services.AddDbContext<KafpropertiesDbContext>(options =>
                options.UseMySql(connectionString, new MySqlServerVersion(new Version(8, 0, 46))));

            services.AddScoped<ICmsRepository, EfCmsRepository>();
            services.AddScoped<IHomepageRepository, HomepageRepository>();
            services.AddScoped<IServiceRepository, ServiceRepository>();
            services.AddScoped<IPropertyRepository, PropertyRepository>();
            services.AddScoped<INewsRepository, NewsRepository>();
            services.AddScoped<IContactRepository, ContactRepository>();
            services.AddScoped<IFileStorageService, LocalFileStorageService>();

            services.Configure<EmailSettingsOptions>(configuration.GetSection(EmailSettingsOptions.SectionName));
            services.AddScoped<IEmailNotificationService, MailKitEmailNotificationService>();
            services.AddScoped<IAdminAuthService, AdminAuthService>();

            services.AddScoped<ISeoAdminService, SeoAdminService>();
            services.AddScoped<ISocialService, SocialService>();

            services.Configure<AnalyticsOptions>(configuration.GetSection(AnalyticsOptions.Section));
            services.AddSingleton<IGeoLocator, GeoLocator>();
            services.AddSingleton<IAnalyticsStore, EfAnalyticsStore>();

            services.Configure<PageSpeedOptions>(configuration.GetSection(PageSpeedOptions.Section));
            services.AddHttpClient<IPageSpeedClient, PageSpeedClient>((sp, client) =>
                client.Timeout = TimeSpan.FromSeconds(Math.Clamp(
                    sp.GetRequiredService<IOptions<PageSpeedOptions>>().Value.TimeoutSeconds, 10, 300)))
                .RemoveAllLoggers();

            return services;
        }
    }
}
