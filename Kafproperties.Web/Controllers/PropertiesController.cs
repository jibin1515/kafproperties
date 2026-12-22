using Kafproperties.Application.Common;
using Kafproperties.Application.Services;
using Kafproperties.Web.Helpers;
using Microsoft.AspNetCore.Mvc;

namespace Kafproperties.Web.Controllers
{
    public class PropertiesController : Controller
    {
        private readonly IPropertyCatalogService _propertyCatalog;
        private readonly PageRouteResolver _routeResolver;

        public PropertiesController(IPropertyCatalogService propertyCatalog, PageRouteResolver routeResolver)
        {
            _propertyCatalog = propertyCatalog;
            _routeResolver = routeResolver;
        }

        [HttpGet("/properties")]
        public Task<IActionResult> Index(CancellationToken cancellationToken) =>
            RenderIndexAsync(isArabic: false, cancellationToken);

        [HttpGet("/ar/properties")]
        public Task<IActionResult> IndexAr(CancellationToken cancellationToken) =>
            RenderIndexAsync(isArabic: true, cancellationToken);

        [HttpGet("/properties/{slug}")]
        public Task<IActionResult> Details(string slug, CancellationToken cancellationToken) =>
            RenderDetailsAsync(slug, isArabic: false, cancellationToken);

        [HttpGet("/ar/properties/{slug}")]
        public Task<IActionResult> DetailsAr(string slug, CancellationToken cancellationToken) =>
            RenderDetailsAsync(slug, isArabic: true, cancellationToken);

        private async Task<IActionResult> RenderIndexAsync(bool isArabic, CancellationToken cancellationToken)
        {
            var dto = await _propertyCatalog.GetPublicListAsync(isArabic, cancellationToken);
            dto.PageBanner ??= await _routeResolver.GetPageBannerAsync("properties", cancellationToken);
            var std = StandardPages.FindBySlug("properties")!;
            var slug = await _routeResolver.GetSlugAsync("properties", cancellationToken);

            ViewData["IsArabic"] = isArabic;
            ViewData["ShowFloatingLogo"] = true;
            ViewData["CurrentPath"] = isArabic ? $"/ar/{slug}" : $"/{slug}";
            ViewData["AlternatePath"] = isArabic ? $"/{slug}" : $"/ar/{slug}";
            ViewData["SeoTitle"] = isArabic
                ? (dto.PageBanner?.MetaTitleAr ?? std.DefaultSeoTitleAr)
                : (dto.PageBanner?.MetaTitle ?? std.DefaultSeoTitle);
            ViewData["SeoDescription"] = isArabic
                ? (dto.PageBanner?.MetaDescriptionAr ?? std.DefaultSeoDescriptionAr)
                : (dto.PageBanner?.MetaDescription ?? std.DefaultSeoDescription);

            return View("Index", dto);
        }

        private async Task<IActionResult> RenderDetailsAsync(string slug, bool isArabic, CancellationToken cancellationToken)
        {
            var dto = await _propertyCatalog.GetPublicDetailsBySlugAsync(slug, isArabic, cancellationToken);
            if (dto is null)
            {
                return NotFound();
            }

            var prop = dto.Property;
            dto.PropertiesPageBanner ??= await _routeResolver.GetPageBannerAsync("properties", cancellationToken);
            var sectionSlug = await _routeResolver.GetSlugAsync("properties", cancellationToken);
            var title = isArabic && !string.IsNullOrWhiteSpace(prop.TitleAr) ? prop.TitleAr : prop.Title;
            var desc = isArabic && !string.IsNullOrWhiteSpace(prop.MetaDescriptionAr)
                ? prop.MetaDescriptionAr
                : (prop.MetaDescription ?? string.Empty);

            ViewData["IsArabic"] = isArabic;
            ViewData["ShowFloatingLogo"] = true;
            ViewData["CurrentPath"] = isArabic ? $"/ar/{sectionSlug}/{prop.PageUrl}" : $"/{sectionSlug}/{prop.PageUrl}";
            ViewData["AlternatePath"] = isArabic ? $"/{sectionSlug}/{prop.PageUrl}" : $"/ar/{sectionSlug}/{prop.PageUrl}";
            ViewData["SeoTitle"] = isArabic
                ? (prop.MetaTitleAr ?? $"{title} | كاف العقارية")
                : (prop.MetaTitle ?? $"{title} | KAF Properties");
            ViewData["SeoDescription"] = desc;

            return View("Details", dto);
        }
    }
}
