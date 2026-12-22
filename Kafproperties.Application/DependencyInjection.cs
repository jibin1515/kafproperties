using Kafproperties.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace Kafproperties.Application
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            services.AddScoped<IHomepageService, HomepageService>();
            services.AddScoped<IAboutService, AboutService>();
            services.AddScoped<IPageSettingService, PageSettingService>();
            services.AddScoped<IServiceCatalogService, ServiceCatalogService>();
            services.AddScoped<IPropertyCatalogService, PropertyCatalogService>();
            services.AddScoped<INewsCatalogService, NewsCatalogService>();
            services.AddScoped<IContactService, ContactService>();
            services.AddScoped<ISmtpSettingService, SmtpSettingService>();
            return services;
        }
    }
}
