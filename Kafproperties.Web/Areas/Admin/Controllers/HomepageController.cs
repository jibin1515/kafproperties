using Kafproperties.Application.Common;
using Kafproperties.Application.Interfaces;
using Kafproperties.Application.Services;
using Kafproperties.Domain.Entities;
using Kafproperties.Web.Areas.Admin.Models;
using Microsoft.AspNetCore.Mvc;

namespace Kafproperties.Web.Areas.Admin.Controllers
{
    public class HomepageController : AdminControllerBase
    {
        private readonly IHomepageService _homepageService;
        private readonly IFileStorageService _storage;

        public HomepageController(IHomepageService homepageService, IFileStorageService storage)
        {
            _homepageService = homepageService;
            _storage = storage;
        }

        [HttpGet]
        public async Task<IActionResult> Index(CancellationToken cancellationToken)
        {
            var dashboard = await _homepageService.GetAdminDashboardAsync(cancellationToken);
            return View(dashboard);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleSection([FromBody] ToggleSectionRequest request, CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(request.SectionKey))
            {
                return BadRequest(new { ok = false, error = "Invalid section key." });
            }

            await _homepageService.ToggleSectionAsync(request.SectionKey, request.IsActive, cancellationToken);
            return Json(new { ok = true, sectionKey = request.SectionKey, isActive = request.IsActive });
        }

        // Section 1: Hero Setting (Tagline + Hero Logo)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SaveHeroSetting(HomeHeroSettingFormModel model, CancellationToken cancellationToken)
        {
            var existing = await _homepageService.GetSingleSectionAsync<HomeHeroSetting>(cancellationToken);
            var currentPath = existing?.LogoPath ?? model.LogoPath;

            var (ok, logoPath, error) = await ProcessUploadedImageAsync(
                _storage, model.LogoFile, currentPath, model.RemoveLogo, "homepage", "Hero Logo", cancellationToken);
            if (!ok)
            {
                SetError(error!);
                return RedirectToAdmin();
            }

            var entity = existing ?? new HomeHeroSetting();
            entity.Tagline = model.Tagline?.Trim();
            entity.TaglineAr = model.TaglineAr?.Trim();
            entity.LogoPath = logoPath;
            entity.LogoAltText = CleanAlt(model.LogoAltText);

            await _homepageService.SaveHeroSettingAsync(entity, cancellationToken);
            SetSuccess("Hero sidebar setting updated successfully.");
            return RedirectToAdmin();
        }

        // Section 1: Hero Banners CRUD + Drag-Drop Order
        [HttpGet]
        public async Task<IActionResult> CreateBanner(CancellationToken cancellationToken)
        {
            var items = await _homepageService.GetOrderedItemsAsync<HomeBanner>(cancellationToken);
            return View(new HomeBannerFormModel
            {
                MediaType = "Image",
                DisplayOrder = items.Count + 1,
                IsActive = true
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateBanner(HomeBannerFormModel model, CancellationToken cancellationToken)
        {
            if (model.MediaFile is null || model.MediaFile.Length == 0)
            {
                ModelState.AddModelError(nameof(model.MediaFile), "Please upload a banner image or video.");
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var (ok, mediaPath, error) = await ProcessUploadedMediaAsync(
                _storage, model.MediaFile, null, false, model.MediaType, "banners", "Banner Media", cancellationToken);
            if (!ok)
            {
                ModelState.AddModelError(nameof(model.MediaFile), error!);
                return View(model);
            }

            var entity = new HomeBanner
            {
                Title = model.Title?.Trim(),
                TitleAr = model.TitleAr?.Trim(),
                Description = model.Description?.Trim(),
                DescriptionAr = model.DescriptionAr?.Trim(),
                ButtonText = model.ButtonText?.Trim(),
                ButtonTextAr = model.ButtonTextAr?.Trim(),
                ButtonLink = model.ButtonLink?.Trim(),
                MediaType = string.Equals(model.MediaType, "Video", StringComparison.OrdinalIgnoreCase) ? "Video" : "Image",
                MediaPath = mediaPath ?? string.Empty,
                MediaAltText = CleanAlt(model.MediaAltText),
                DisplayOrder = model.DisplayOrder,
                IsActive = model.IsActive
            };

            await _homepageService.SaveOrderedItemAsync(entity, HomepageSections.Banner, cancellationToken);
            SetSuccess("Hero banner slide created successfully.");
            return RedirectToAdmin();
        }

        [HttpGet]
        public async Task<IActionResult> EditBanner(int id, CancellationToken cancellationToken)
        {
            var entity = await _homepageService.GetOrderedItemByIdAsync<HomeBanner>(id, cancellationToken);
            if (entity is null) return NotFound();

            var model = new HomeBannerFormModel
            {
                Id = entity.Id,
                Title = entity.Title,
                TitleAr = entity.TitleAr,
                Description = entity.Description,
                DescriptionAr = entity.DescriptionAr,
                ButtonText = entity.ButtonText,
                ButtonTextAr = entity.ButtonTextAr,
                ButtonLink = entity.ButtonLink,
                MediaType = entity.MediaType,
                MediaPath = entity.MediaPath,
                MediaAltText = entity.MediaAltText,
                DisplayOrder = entity.DisplayOrder,
                IsActive = entity.IsActive
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditBanner(int id, HomeBannerFormModel model, CancellationToken cancellationToken)
        {
            if (id != model.Id) return BadRequest();

            var entity = await _homepageService.GetOrderedItemByIdAsync<HomeBanner>(id, cancellationToken);
            if (entity is null) return NotFound();

            if (!ModelState.IsValid)
            {
                model.MediaPath = entity.MediaPath;
                return View(model);
            }

            var (ok, mediaPath, error) = await ProcessUploadedMediaAsync(
                _storage, model.MediaFile, entity.MediaPath, model.RemoveMedia, model.MediaType, "banners", "Banner Media", cancellationToken);
            if (!ok)
            {
                ModelState.AddModelError(nameof(model.MediaFile), error!);
                model.MediaPath = entity.MediaPath;
                return View(model);
            }

            entity.Title = model.Title?.Trim();
            entity.TitleAr = model.TitleAr?.Trim();
            entity.Description = model.Description?.Trim();
            entity.DescriptionAr = model.DescriptionAr?.Trim();
            entity.ButtonText = model.ButtonText?.Trim();
            entity.ButtonTextAr = model.ButtonTextAr?.Trim();
            entity.ButtonLink = model.ButtonLink?.Trim();
            entity.MediaType = string.Equals(model.MediaType, "Video", StringComparison.OrdinalIgnoreCase) ? "Video" : "Image";
            entity.MediaPath = mediaPath ?? string.Empty;
            entity.MediaAltText = CleanAlt(model.MediaAltText);
            entity.DisplayOrder = model.DisplayOrder;
            entity.IsActive = model.IsActive;

            await _homepageService.SaveOrderedItemAsync(entity, HomepageSections.Banner, cancellationToken);
            SetSuccess("Hero banner slide updated successfully.");
            return RedirectToAdmin();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteBanner(int id, CancellationToken cancellationToken)
        {
            var deleted = await _homepageService.DeleteOrderedItemAsync<HomeBanner>(id, cancellationToken);
            if (deleted is not null)
            {
                _storage.DeleteFile(deleted.MediaPath);
                SetSuccess("Hero banner slide deleted and remaining order updated.");
            }
            return RedirectToAdmin();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateBannerOrders([FromBody] List<int> orderedIds, CancellationToken cancellationToken)
        {
            await _homepageService.UpdateDisplayOrdersAsync<HomeBanner>(orderedIds, cancellationToken);
            return Ok();
        }

        // Section 2: Intro Section
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SaveIntro(HomeIntroFormModel model, CancellationToken cancellationToken)
        {
            var entity = await _homepageService.GetSingleSectionAsync<HomeIntro>(cancellationToken) ?? new HomeIntro();
            entity.Title = model.Title?.Trim();
            entity.TitleAr = model.TitleAr?.Trim();
            entity.Description = model.Description;
            entity.DescriptionAr = model.DescriptionAr;
            entity.IsActive = model.IsActive;

            await _homepageService.SaveIntroAsync(entity, cancellationToken);
            SetSuccess("Company intro section updated successfully.");
            return RedirectToAdmin();
        }

        // Section 3: Services Section
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SaveServiceSection(HomeServiceFormModel model, CancellationToken cancellationToken)
        {
            var existing = await _homepageService.GetSingleSectionAsync<HomeService>(cancellationToken);

            var (ok1, img1Path, err1) = await ProcessUploadedImageAsync(
                _storage, model.Image1File, existing?.Image1Path ?? model.Image1Path, model.RemoveImage1, "homepage", "Services Image 1", cancellationToken);
            if (!ok1)
            {
                SetError(err1!);
                return RedirectToAdmin();
            }

            var (ok2, img2Path, err2) = await ProcessUploadedImageAsync(
                _storage, model.Image2File, existing?.Image2Path ?? model.Image2Path, model.RemoveImage2, "homepage", "Services Image 2", cancellationToken);
            if (!ok2)
            {
                SetError(err2!);
                return RedirectToAdmin();
            }

            var entity = existing ?? new HomeService();
            entity.SidePanelTitle = model.SidePanelTitle?.Trim();
            entity.SidePanelTitleAr = model.SidePanelTitleAr?.Trim();
            entity.Title = model.Title?.Trim();
            entity.TitleAr = model.TitleAr?.Trim();
            entity.Description = model.Description;
            entity.DescriptionAr = model.DescriptionAr;
            entity.Image1Path = img1Path;
            entity.Image1AltText = CleanAlt(model.Image1AltText);
            entity.Image2Path = img2Path;
            entity.Image2AltText = CleanAlt(model.Image2AltText);
            entity.ButtonText = model.ButtonText?.Trim();
            entity.ButtonTextAr = model.ButtonTextAr?.Trim();
            entity.ButtonLink = model.ButtonLink?.Trim();
            entity.IsActive = model.IsActive;

            await _homepageService.SaveServiceSectionAsync(entity, cancellationToken);
            SetSuccess("Our Services homepage section updated successfully.");
            return RedirectToAdmin();
        }

        // Section 4: Properties Section Header
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SavePropertySection(HomePropertyFormModel model, CancellationToken cancellationToken)
        {
            var entity = await _homepageService.GetSingleSectionAsync<HomeProperty>(cancellationToken) ?? new HomeProperty();
            entity.SidePanelTitle = model.SidePanelTitle?.Trim();
            entity.SidePanelTitleAr = model.SidePanelTitleAr?.Trim();
            entity.SidePanelLocations = model.SidePanelLocations?.Trim();
            entity.SidePanelLocationsAr = model.SidePanelLocationsAr?.Trim();
            entity.Title = model.Title?.Trim();
            entity.TitleAr = model.TitleAr?.Trim();
            entity.Description = model.Description;
            entity.DescriptionAr = model.DescriptionAr;
            entity.IsActive = model.IsActive;

            await _homepageService.SavePropertySectionAsync(entity, cancellationToken);
            SetSuccess("Our Properties homepage section updated successfully.");
            return RedirectToAdmin();
        }

        // Section 5: News & Updates Section Header
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SaveNewsSection(HomeNewsFormModel model, CancellationToken cancellationToken)
        {
            var entity = await _homepageService.GetSingleSectionAsync<HomeNews>(cancellationToken) ?? new HomeNews();
            entity.SidePanelTitle = model.SidePanelTitle?.Trim();
            entity.SidePanelTitleAr = model.SidePanelTitleAr?.Trim();
            entity.Title = model.Title?.Trim();
            entity.TitleAr = model.TitleAr?.Trim();
            entity.Description = model.Description;
            entity.DescriptionAr = model.DescriptionAr;
            entity.IsActive = model.IsActive;

            await _homepageService.SaveNewsSectionAsync(entity, cancellationToken);
            SetSuccess("News & Updates homepage section updated successfully.");
            return RedirectToAdmin();
        }
    }
}
