using Kafproperties.Application.Common;
using Kafproperties.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace Kafproperties.Web.Controllers
{
    public class ServicesController : Controller
    {
        private readonly IServiceCatalogService _serviceCatalog;

        public ServicesController(IServiceCatalogService serviceCatalog)
        {
            _serviceCatalog = serviceCatalog;
        }

        [HttpGet("/services")]
        public Task<IActionResult> Index(CancellationToken cancellationToken) =>
            RenderIndexAsync(isArabic: false, cancellationToken);

        [HttpGet("/ar/services")]
        public Task<IActionResult> IndexAr(CancellationToken cancellationToken) =>
            RenderIndexAsync(isArabic: true, cancellationToken);

        [HttpGet("/services/{slug}")]
        public Task<IActionResult> Details(string slug, CancellationToken cancellationToken) =>
            RenderDetailsAsync(slug, isArabic: false, cancellationToken);

        [HttpGet("/ar/services/{slug}")]
        public Task<IActionResult> DetailsAr(string slug, CancellationToken cancellationToken) =>
            RenderDetailsAsync(slug, isArabic: true, cancellationToken);

        private async Task<IActionResult> RenderIndexAsync(bool isArabic, CancellationToken cancellationToken)
        {
            var dto = await _serviceCatalog.GetPublicListAsync(isArabic, cancellationToken);
            var std = StandardPages.FindBySlug("services")!;

            ViewData["IsArabic"] = isArabic;
            ViewData["ShowFloatingLogo"] = true;
            ViewData["CurrentPath"] = isArabic ? "/ar/services" : "/services";
            ViewData["AlternatePath"] = isArabic ? "/services" : "/ar/services";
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
            var dto = await _serviceCatalog.GetPublicDetailsBySlugAsync(slug, isArabic, cancellationToken);
            if (dto is null)
            {
                return NotFound();
            }

            var service = dto.Service;
            var title = isArabic && !string.IsNullOrWhiteSpace(service.TitleAr) ? service.TitleAr : service.Title;
            var shortDesc = isArabic && !string.IsNullOrWhiteSpace(service.ShortDescriptionAr)
                ? service.ShortDescriptionAr
                : service.ShortDescription;

            ViewData["IsArabic"] = isArabic;
            ViewData["ShowFloatingLogo"] = true;
            ViewData["CurrentPath"] = isArabic ? $"/ar/services/{service.PageUrl}" : $"/services/{service.PageUrl}";
            ViewData["AlternatePath"] = isArabic ? $"/services/{service.PageUrl}" : $"/ar/services/{service.PageUrl}";
            ViewData["SeoTitle"] = isArabic
                ? (service.MetaTitleAr ?? $"{title} | كاف العقارية")
                : (service.MetaTitle ?? $"{title} | KAF Properties");
            ViewData["SeoDescription"] = isArabic
                ? (service.MetaDescriptionAr ?? shortDesc ?? string.Empty)
                : (service.MetaDescription ?? shortDesc ?? string.Empty);

            return View("Details", dto);
        }
    }
}
