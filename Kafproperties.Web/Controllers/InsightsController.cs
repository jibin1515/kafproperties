using Kafproperties.Application.Common;
using Kafproperties.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace Kafproperties.Web.Controllers
{
    public class InsightsController : Controller
    {
        private readonly INewsCatalogService _newsCatalog;

        public InsightsController(INewsCatalogService newsCatalog)
        {
            _newsCatalog = newsCatalog;
        }

        [HttpGet("/insights-articles")]
        public Task<IActionResult> Index(CancellationToken cancellationToken) =>
            RenderIndexAsync(isArabic: false, cancellationToken);

        [HttpGet("/ar/insights-articles")]
        public Task<IActionResult> IndexAr(CancellationToken cancellationToken) =>
            RenderIndexAsync(isArabic: true, cancellationToken);

        [HttpGet("/insights-articles/{slug}")]
        public Task<IActionResult> Details(string slug, CancellationToken cancellationToken) =>
            RenderDetailsAsync(slug, isArabic: false, cancellationToken);

        [HttpGet("/ar/insights-articles/{slug}")]
        public Task<IActionResult> DetailsAr(string slug, CancellationToken cancellationToken) =>
            RenderDetailsAsync(slug, isArabic: true, cancellationToken);

        private async Task<IActionResult> RenderIndexAsync(bool isArabic, CancellationToken cancellationToken)
        {
            var dto = await _newsCatalog.GetPublicListAsync("Insight", isArabic, cancellationToken);
            var std = StandardPages.FindBySlug("insights-articles")!;

            ViewData["IsArabic"] = isArabic;
            ViewData["ShowFloatingLogo"] = true;
            ViewData["CurrentPath"] = isArabic ? "/ar/insights-articles" : "/insights-articles";
            ViewData["AlternatePath"] = isArabic ? "/insights-articles" : "/ar/insights-articles";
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
            var dto = await _newsCatalog.GetPublicDetailsBySlugAsync(slug, "Insight", isArabic, cancellationToken);
            if (dto is null)
            {
                return NotFound();
            }

            var article = dto.Article;
            var title = isArabic && !string.IsNullOrWhiteSpace(article.TitleAr) ? article.TitleAr : article.Title;
            var desc = isArabic && !string.IsNullOrWhiteSpace(article.MetaDescriptionAr)
                ? article.MetaDescriptionAr
                : (article.MetaDescription ?? (isArabic ? article.SummaryAr : article.Summary) ?? string.Empty);

            ViewData["IsArabic"] = isArabic;
            ViewData["ShowFloatingLogo"] = true;
            ViewData["CurrentPath"] = isArabic ? $"/ar/insights-articles/{article.PageUrl}" : $"/insights-articles/{article.PageUrl}";
            ViewData["AlternatePath"] = isArabic ? $"/insights-articles/{article.PageUrl}" : $"/ar/insights-articles/{article.PageUrl}";
            ViewData["SeoTitle"] = isArabic
                ? (article.MetaTitleAr ?? $"{title} | كاف العقارية")
                : (article.MetaTitle ?? $"{title} | KAF Properties");
            ViewData["SeoDescription"] = desc;

            return View("Details", dto);
        }
    }
}

