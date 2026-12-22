using Kafproperties.Application.Common;
using Kafproperties.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace Kafproperties.Web.Controllers
{
    public class AboutController : Controller
    {
        private readonly IAboutService _aboutService;

        public AboutController(IAboutService aboutService)
        {
            _aboutService = aboutService;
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
            var std = StandardPages.FindBySlug("about")!;

            ViewData["IsArabic"] = isArabic;
            ViewData["ShowFloatingLogo"] = true;
            ViewData["CurrentPath"] = isArabic ? "/ar/about" : "/about";
            ViewData["AlternatePath"] = isArabic ? "/about" : "/ar/about";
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
            var std = StandardPages.FindBySlug("vision-mission")!;

            ViewData["IsArabic"] = isArabic;
            ViewData["ShowFloatingLogo"] = true;
            ViewData["CurrentPath"] = isArabic ? "/ar/vision-mission" : "/vision-mission";
            ViewData["AlternatePath"] = isArabic ? "/vision-mission" : "/ar/vision-mission";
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
            var std = StandardPages.FindBySlug("board-directors")!;

            ViewData["IsArabic"] = isArabic;
            ViewData["ShowFloatingLogo"] = true;
            ViewData["CurrentPath"] = isArabic ? "/ar/board-directors" : "/board-directors";
            ViewData["AlternatePath"] = isArabic ? "/board-directors" : "/ar/board-directors";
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
