using Kafproperties.Application.Common;
using Kafproperties.Application.Services;
using Kafproperties.Web.Helpers;
using Microsoft.AspNetCore.Mvc;

namespace Kafproperties.Web.Controllers
{
    public class AboutController : Controller
    {
        private readonly IAboutService _aboutService;
        private readonly PageRouteResolver _routeResolver;

        public AboutController(IAboutService aboutService, PageRouteResolver routeResolver)
        {
            _aboutService = aboutService;
            _routeResolver = routeResolver;
        }

        [HttpGet("/about")]
        public Task<IActionResult> Index(CancellationToken cancellationToken) =>
            RenderAboutAsync(isArabic: false, cancellationToken);

        [HttpGet("/ar/about")]
        public Task<IActionResult> IndexAr(CancellationToken cancellationToken) =>
            RenderAboutAsync(isArabic: true, cancellationToken);

        [HttpGet("/vision-mission")]
        public Task<IActionResult> VisionMission(CancellationToken cancellationToken) =>
            RenderVisionMissionAsync(isArabic: false, cancellationToken);

        [HttpGet("/ar/vision-mission")]
        public Task<IActionResult> VisionMissionAr(CancellationToken cancellationToken) =>
            RenderVisionMissionAsync(isArabic: true, cancellationToken);

        [HttpGet("/board-directors")]
        public Task<IActionResult> BoardDirectors(CancellationToken cancellationToken) =>
            RenderBoardDirectorsAsync(isArabic: false, cancellationToken);

        [HttpGet("/ar/board-directors")]
        public Task<IActionResult> BoardDirectorsAr(CancellationToken cancellationToken) =>
            RenderBoardDirectorsAsync(isArabic: true, cancellationToken);

        private async Task<IActionResult> RenderAboutAsync(bool isArabic, CancellationToken cancellationToken)
        {
            var dto = await _aboutService.GetPublicOverviewAsync(isArabic, cancellationToken);
            dto.PageBanner ??= await _routeResolver.GetPageBannerAsync("about", cancellationToken);
            var std = StandardPages.FindBySlug("about")!;
            var slug = await _routeResolver.GetSlugAsync("about", cancellationToken);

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

        private async Task<IActionResult> RenderVisionMissionAsync(bool isArabic, CancellationToken cancellationToken)
        {
            var dto = await _aboutService.GetPublicVisionMissionAsync(isArabic, cancellationToken);
            dto.PageBanner ??= await _routeResolver.GetPageBannerAsync("vision-mission", cancellationToken);
            var std = StandardPages.FindBySlug("vision-mission")!;
            var slug = await _routeResolver.GetSlugAsync("vision-mission", cancellationToken);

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

            return View("VisionMission", dto);
        }

        private async Task<IActionResult> RenderBoardDirectorsAsync(bool isArabic, CancellationToken cancellationToken)
        {
            var dto = await _aboutService.GetPublicBoardDirectorsAsync(isArabic, cancellationToken);
            dto.PageBanner ??= await _routeResolver.GetPageBannerAsync("board-directors", cancellationToken);
            var std = StandardPages.FindBySlug("board-directors")!;
            var slug = await _routeResolver.GetSlugAsync("board-directors", cancellationToken);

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

            return View("BoardDirectors", dto);
        }
    }
}
