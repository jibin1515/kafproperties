using Kafproperties.Application.Common;
using Kafproperties.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace Kafproperties.Web.Controllers
{
    public class PropertiesController : Controller
    {
        private readonly IPropertyCatalogService _propertyCatalog;

        public PropertiesController(IPropertyCatalogService propertyCatalog)
        {
            _propertyCatalog = propertyCatalog;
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
            var std = StandardPages.FindBySlug("properties")!;

            ViewData["IsArabic"] = isArabic;
            ViewData["ShowFloatingLogo"] = true;
            ViewData["CurrentPath"] = isArabic ? "/ar/properties" : "/properties";
            ViewData["AlternatePath"] = isArabic ? "/properties" : "/ar/properties";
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
            var title = isArabic && !string.IsNullOrWhiteSpace(prop.TitleAr) ? prop.TitleAr : prop.Title;
            var desc = isArabic && !string.IsNullOrWhiteSpace(prop.MetaDescriptionAr)
                ? prop.MetaDescriptionAr
                : (prop.MetaDescription ?? string.Empty);

            ViewData["IsArabic"] = isArabic;
            ViewData["ShowFloatingLogo"] = true;
            ViewData["CurrentPath"] = isArabic ? $"/ar/properties/{prop.PageUrl}" : $"/properties/{prop.PageUrl}";
            ViewData["AlternatePath"] = isArabic ? $"/properties/{prop.PageUrl}" : $"/ar/properties/{prop.PageUrl}";
            ViewData["SeoTitle"] = isArabic
                ? (prop.MetaTitleAr ?? $"{title} | كاف العقارية")
                : (prop.MetaTitle ?? $"{title} | KAF Properties");
            ViewData["SeoDescription"] = desc;

            return View("Details", dto);
        }
    }
}
