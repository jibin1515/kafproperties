using Kafproperties.Application.Common;
using Kafproperties.Application.Interfaces;
using Kafproperties.Application.Services;
using Kafproperties.Domain.Entities;
using Kafproperties.Web.Areas.Admin.Models;
using Kafproperties.Web.Helpers;
using Microsoft.AspNetCore.Mvc;

namespace Kafproperties.Web.Areas.Admin.Controllers
{
    public class PagesController : AdminControllerBase
    {
        private readonly IPageSettingService _pageService;
        private readonly IFileStorageService _storage;
        private readonly PageRouteResolver _routeResolver;

        public PagesController(IPageSettingService pageService, IFileStorageService storage, PageRouteResolver routeResolver)
        {
            _pageService = pageService;
            _storage = storage;
            _routeResolver = routeResolver;
        }

        [HttpGet]
        public async Task<IActionResult> Index(CancellationToken cancellationToken)
        {
            var pages = await _pageService.GetAllAsync(cancellationToken);
            return View(pages);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SyncStandardPages(CancellationToken cancellationToken)
        {
            var added = await _pageService.SyncStandardPagesAsync(cancellationToken);
            _routeResolver.Invalidate();
            SetSuccess(added > 0
                ? $"Added {added} standard website page(s)."
                : "All standard website pages already exist.");
            return RedirectToAdmin();
        }

        [HttpGet]
        public async Task<IActionResult> Create(string? slug = null, string? name = null, CancellationToken cancellationToken = default)
        {
            var pages = await _pageService.GetAllAsync(cancellationToken);
            var cleanSlug = SlugHelper.Normalize(slug);
            var std = StandardPages.FindBySlug(cleanSlug);

            return View(new PageSettingFormModel
            {
                PageName = std?.Name ?? name ?? string.Empty,
                PageSlug = std?.Slug ?? cleanSlug,
                BannerTitle = std?.BannerTitle ?? name,
                BannerTitleAr = std?.BannerTitleAr,
                MetaTitle = std?.DefaultSeoTitle,
                MetaTitleAr = std?.DefaultSeoTitleAr,
                MetaDescription = std?.DefaultSeoDescription,
                MetaDescriptionAr = std?.DefaultSeoDescriptionAr,
                DisplayOrder = pages.Count + 1,
                IsActive = true,
                IsPermanent = std?.IsPermanent ?? false
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(PageSettingFormModel model, CancellationToken cancellationToken)
        {
            model.PageSlug = SlugHelper.Normalize(model.PageSlug);
            if (string.IsNullOrWhiteSpace(model.PageSlug))
            {
                ModelState.AddModelError(nameof(model.PageSlug), "Page slug is required.");
            }

            if (!ModelState.IsValid) return View(model);

            var existingSlug = await _pageService.GetBySlugAsync(model.PageSlug, false, cancellationToken);
            if (existingSlug is not null)
            {
                ModelState.AddModelError(nameof(model.PageSlug), "A page with this URL slug already exists.");
                return View(model);
            }

            var (ok, bannerPath, err) = await ProcessUploadedImageAsync(
                _storage, model.BannerImageFile, null, false, "pages", "Page Banner Image", cancellationToken);
            if (!ok) { ModelState.AddModelError(nameof(model.BannerImageFile), err!); return View(model); }

            await _pageService.SaveAsync(new PageSetting
            {
                PageName = model.PageName.Trim(),
                PageNameAr = model.PageNameAr?.Trim(),
                PageSlug = model.PageSlug,
                BannerTitle = model.BannerTitle?.Trim(),
                BannerTitleAr = model.BannerTitleAr?.Trim(),
                BannerImagePath = bannerPath,
                BannerAltText = CleanAlt(model.BannerAltText),
                BreadcrumbLabel = model.BreadcrumbLabel?.Trim(),
                BreadcrumbLabelAr = model.BreadcrumbLabelAr?.Trim(),
                MetaTitle = model.MetaTitle?.Trim(),
                MetaTitleAr = model.MetaTitleAr?.Trim(),
                MetaDescription = model.MetaDescription?.Trim(),
                MetaDescriptionAr = model.MetaDescriptionAr?.Trim(),
                DisplayOrder = model.DisplayOrder,
                IsActive = model.IsActive,
                ShowOnFooter = model.ShowOnFooter,
                IsPermanent = string.Equals(model.PageSlug, StandardPages.HomeSlug, StringComparison.OrdinalIgnoreCase)
            }, cancellationToken);

            _routeResolver.Invalidate();
            SetSuccess("Page setting created successfully.");
            return RedirectToAdmin();
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken cancellationToken)
        {
            var entity = await _pageService.GetByIdAsync(id, cancellationToken);
            if (entity is null) return NotFound();

            return View(new PageSettingFormModel
            {
                Id = entity.Id,
                PageName = entity.PageName,
                PageNameAr = entity.PageNameAr,
                PageSlug = entity.PageSlug,
                BannerTitle = entity.BannerTitle,
                BannerTitleAr = entity.BannerTitleAr,
                BannerImagePath = entity.BannerImagePath,
                BannerAltText = entity.BannerAltText,
                BreadcrumbLabel = entity.BreadcrumbLabel,
                BreadcrumbLabelAr = entity.BreadcrumbLabelAr,
                MetaTitle = entity.MetaTitle,
                MetaTitleAr = entity.MetaTitleAr,
                MetaDescription = entity.MetaDescription,
                MetaDescriptionAr = entity.MetaDescriptionAr,
                DisplayOrder = entity.DisplayOrder,
                IsActive = entity.IsActive,
                ShowOnFooter = entity.ShowOnFooter,
                IsPermanent = entity.IsPermanent
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, PageSettingFormModel model, CancellationToken cancellationToken)
        {
            if (id != model.Id) return BadRequest();
            var entity = await _pageService.GetByIdAsync(id, cancellationToken);
            if (entity is null) return NotFound();

            if (!entity.IsPermanent)
            {
                model.PageSlug = SlugHelper.Normalize(model.PageSlug);
            }
            else
            {
                model.PageSlug = entity.PageSlug;
            }

            if (!ModelState.IsValid)
            {
                model.BannerImagePath = entity.BannerImagePath;
                model.IsPermanent = entity.IsPermanent;
                return View(model);
            }

            var (ok, bannerPath, err) = await ProcessUploadedImageAsync(
                _storage, model.BannerImageFile, entity.BannerImagePath, model.RemoveBannerImage, "pages", "Page Banner Image", cancellationToken);
            if (!ok)
            {
                ModelState.AddModelError(nameof(model.BannerImageFile), err!);
                model.BannerImagePath = entity.BannerImagePath;
                model.IsPermanent = entity.IsPermanent;
                return View(model);
            }

            entity.PageName = model.PageName.Trim();
            entity.PageNameAr = model.PageNameAr?.Trim();
            entity.PageSlug = model.PageSlug;
            entity.BannerTitle = model.BannerTitle?.Trim();
            entity.BannerTitleAr = model.BannerTitleAr?.Trim();
            entity.BannerImagePath = bannerPath;
            entity.BannerAltText = CleanAlt(model.BannerAltText);
            entity.BreadcrumbLabel = model.BreadcrumbLabel?.Trim();
            entity.BreadcrumbLabelAr = model.BreadcrumbLabelAr?.Trim();
            entity.MetaTitle = model.MetaTitle?.Trim();
            entity.MetaTitleAr = model.MetaTitleAr?.Trim();
            entity.MetaDescription = model.MetaDescription?.Trim();
            entity.MetaDescriptionAr = model.MetaDescriptionAr?.Trim();
            entity.DisplayOrder = model.DisplayOrder;
            entity.IsActive = entity.IsPermanent || model.IsActive;
            entity.ShowOnFooter = model.ShowOnFooter;

            await _pageService.SaveAsync(entity, cancellationToken);
            _routeResolver.Invalidate();
            SetSuccess("Page setting updated successfully.");
            return RedirectToAdmin();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
        {
            var existing = await _pageService.GetByIdAsync(id, cancellationToken);
            if (existing is null) return RedirectToAdmin();
            if (existing.IsPermanent)
            {
                SetError("The Home page setting is permanent and cannot be deleted.");
                return RedirectToAdmin();
            }

            var deleted = await _pageService.DeleteAsync(id, cancellationToken);
            if (deleted is not null)
            {
                _storage.DeleteFile(deleted.BannerImagePath);
                _routeResolver.Invalidate();
                SetSuccess("Page deleted and remaining order updated.");
            }
            return RedirectToAdmin();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateOrders([FromBody] List<int> orderedIds, CancellationToken cancellationToken)
        {
            await _pageService.UpdateDisplayOrdersAsync(orderedIds, cancellationToken);
            _routeResolver.Invalidate();
            return Ok();
        }
    }
}
