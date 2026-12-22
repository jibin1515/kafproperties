using Kafproperties.Application.Common;
using Kafproperties.Application.Interfaces;
using Kafproperties.Application.Services;
using Kafproperties.Domain.Entities;
using Kafproperties.Web.Areas.Admin.Models;
using Microsoft.AspNetCore.Mvc;

namespace Kafproperties.Web.Areas.Admin.Controllers
{
    public class ServicesController : AdminControllerBase
    {
        private readonly IServiceCatalogService _serviceCatalog;
        private readonly IFileStorageService _storage;

        public ServicesController(IServiceCatalogService serviceCatalog, IFileStorageService storage)
        {
            _serviceCatalog = serviceCatalog;
            _storage = storage;
        }

        [HttpGet]
        public async Task<IActionResult> Index(CancellationToken cancellationToken)
        {
            var model = await _serviceCatalog.GetAdminIndexAsync(cancellationToken);
            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> Create(CancellationToken cancellationToken)
        {
            var data = await _serviceCatalog.GetAdminIndexAsync(cancellationToken);
            return View(new ServiceFormModel
            {
                DisplayOrder = data.Services.Count + 1,
                IsActive = true,
                ShowOnHome = true
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ServiceFormModel model, CancellationToken cancellationToken)
        {
            model.PageUrl = SlugHelper.Normalize(string.IsNullOrWhiteSpace(model.PageUrl) ? model.Title : model.PageUrl);
            if (string.IsNullOrWhiteSpace(model.PageUrl))
            {
                ModelState.AddModelError(nameof(model.PageUrl), "Valid URL slug is required.");
            }
            else if (await _serviceCatalog.IsPageUrlTakenAsync(model.PageUrl, null, cancellationToken))
            {
                ModelState.AddModelError(nameof(model.PageUrl), "This service URL slug is already in use.");
            }

            if (!ModelState.IsValid) return View(model);

            var (okCard, cardPath, errCard) = await ProcessUploadedImageAsync(_storage, model.CardImageFile, null, false, "services", "Card Image", cancellationToken);
            if (!okCard) { ModelState.AddModelError(nameof(model.CardImageFile), errCard!); return View(model); }

            var (okDetail, detailPath, errDetail) = await ProcessUploadedImageAsync(_storage, model.DetailImageFile, null, false, "services", "Detail Image", cancellationToken);
            if (!okDetail) { ModelState.AddModelError(nameof(model.DetailImageFile), errDetail!); return View(model); }

            var (okBanner, bannerPath, errBanner) = await ProcessUploadedImageAsync(_storage, model.BannerImageFile, null, false, "services", "Banner Image", cancellationToken);
            if (!okBanner) { ModelState.AddModelError(nameof(model.BannerImageFile), errBanner!); return View(model); }

            var entity = new Service
            {
                Title = model.Title.Trim(),
                TitleAr = model.TitleAr?.Trim(),
                PageUrl = model.PageUrl,
                ShortDescription = model.ShortDescription?.Trim(),
                ShortDescriptionAr = model.ShortDescriptionAr?.Trim(),
                Overview = model.Overview,
                OverviewAr = model.OverviewAr,
                CardImagePath = cardPath,
                CardImageAltText = CleanAlt(model.CardImageAltText),
                DetailImagePath = detailPath,
                DetailImageAltText = CleanAlt(model.DetailImageAltText),
                BannerImagePath = bannerPath,
                BannerImageAltText = CleanAlt(model.BannerImageAltText),
                ButtonText = model.ButtonText?.Trim(),
                ButtonTextAr = model.ButtonTextAr?.Trim(),
                FeaturesSectionTitle = model.FeaturesSectionTitle?.Trim(),
                FeaturesSectionTitleAr = model.FeaturesSectionTitleAr?.Trim(),
                ShowOnHome = model.ShowOnHome,
                DisplayOrder = model.DisplayOrder,
                IsActive = model.IsActive,
                MetaTitle = model.MetaTitle?.Trim(),
                MetaTitleAr = model.MetaTitleAr?.Trim(),
                MetaDescription = model.MetaDescription?.Trim(),
                MetaDescriptionAr = model.MetaDescriptionAr?.Trim()
            };

            await _serviceCatalog.SaveServiceAsync(entity, cancellationToken);
            SetSuccess("Service created successfully.");
            return RedirectToAdmin();
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken cancellationToken)
        {
            var entity = await _serviceCatalog.GetByIdAsync(id, false, cancellationToken);
            if (entity is null) return NotFound();

            return View(new ServiceFormModel
            {
                Id = entity.Id,
                Title = entity.Title,
                TitleAr = entity.TitleAr,
                PageUrl = entity.PageUrl,
                ShortDescription = entity.ShortDescription,
                ShortDescriptionAr = entity.ShortDescriptionAr,
                Overview = entity.Overview,
                OverviewAr = entity.OverviewAr,
                CardImagePath = entity.CardImagePath,
                CardImageAltText = entity.CardImageAltText,
                DetailImagePath = entity.DetailImagePath,
                DetailImageAltText = entity.DetailImageAltText,
                BannerImagePath = entity.BannerImagePath,
                BannerImageAltText = entity.BannerImageAltText,
                ButtonText = entity.ButtonText,
                ButtonTextAr = entity.ButtonTextAr,
                FeaturesSectionTitle = entity.FeaturesSectionTitle,
                FeaturesSectionTitleAr = entity.FeaturesSectionTitleAr,
                ShowOnHome = entity.ShowOnHome,
                DisplayOrder = entity.DisplayOrder,
                IsActive = entity.IsActive,
                MetaTitle = entity.MetaTitle,
                MetaTitleAr = entity.MetaTitleAr,
                MetaDescription = entity.MetaDescription,
                MetaDescriptionAr = entity.MetaDescriptionAr
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, ServiceFormModel model, CancellationToken cancellationToken)
        {
            if (id != model.Id) return BadRequest();
            var entity = await _serviceCatalog.GetByIdAsync(id, false, cancellationToken);
            if (entity is null) return NotFound();

            model.PageUrl = SlugHelper.Normalize(string.IsNullOrWhiteSpace(model.PageUrl) ? model.Title : model.PageUrl);
            if (string.IsNullOrWhiteSpace(model.PageUrl))
            {
                ModelState.AddModelError(nameof(model.PageUrl), "Valid URL slug is required.");
            }
            else if (await _serviceCatalog.IsPageUrlTakenAsync(model.PageUrl, id, cancellationToken))
            {
                ModelState.AddModelError(nameof(model.PageUrl), "This service URL slug is already in use.");
            }

            if (!ModelState.IsValid)
            {
                model.CardImagePath = entity.CardImagePath;
                model.DetailImagePath = entity.DetailImagePath;
                model.BannerImagePath = entity.BannerImagePath;
                return View(model);
            }

            var (okCard, cardPath, errCard) = await ProcessUploadedImageAsync(_storage, model.CardImageFile, entity.CardImagePath, model.RemoveCardImage, "services", "Card Image", cancellationToken);
            if (!okCard) { ModelState.AddModelError(nameof(model.CardImageFile), errCard!); return View(model); }

            var (okDetail, detailPath, errDetail) = await ProcessUploadedImageAsync(_storage, model.DetailImageFile, entity.DetailImagePath, model.RemoveDetailImage, "services", "Detail Image", cancellationToken);
            if (!okDetail) { ModelState.AddModelError(nameof(model.DetailImageFile), errDetail!); return View(model); }

            var (okBanner, bannerPath, errBanner) = await ProcessUploadedImageAsync(_storage, model.BannerImageFile, entity.BannerImagePath, model.RemoveBannerImage, "services", "Banner Image", cancellationToken);
            if (!okBanner) { ModelState.AddModelError(nameof(model.BannerImageFile), errBanner!); return View(model); }

            entity.Title = model.Title.Trim();
            entity.TitleAr = model.TitleAr?.Trim();
            entity.PageUrl = model.PageUrl;
            entity.ShortDescription = model.ShortDescription?.Trim();
            entity.ShortDescriptionAr = model.ShortDescriptionAr?.Trim();
            entity.Overview = model.Overview;
            entity.OverviewAr = model.OverviewAr;
            entity.CardImagePath = cardPath;
            entity.CardImageAltText = CleanAlt(model.CardImageAltText);
            entity.DetailImagePath = detailPath;
            entity.DetailImageAltText = CleanAlt(model.DetailImageAltText);
            entity.BannerImagePath = bannerPath;
            entity.BannerImageAltText = CleanAlt(model.BannerImageAltText);
            entity.ButtonText = model.ButtonText?.Trim();
            entity.ButtonTextAr = model.ButtonTextAr?.Trim();
            entity.FeaturesSectionTitle = model.FeaturesSectionTitle?.Trim();
            entity.FeaturesSectionTitleAr = model.FeaturesSectionTitleAr?.Trim();
            entity.ShowOnHome = model.ShowOnHome;
            entity.DisplayOrder = model.DisplayOrder;
            entity.IsActive = model.IsActive;
            entity.MetaTitle = model.MetaTitle?.Trim();
            entity.MetaTitleAr = model.MetaTitleAr?.Trim();
            entity.MetaDescription = model.MetaDescription?.Trim();
            entity.MetaDescriptionAr = model.MetaDescriptionAr?.Trim();

            await _serviceCatalog.SaveServiceAsync(entity, cancellationToken);
            SetSuccess("Service updated successfully.");
            return RedirectToAdmin();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
        {
            var deleted = await _serviceCatalog.DeleteServiceAsync(id, cancellationToken);
            if (deleted is not null)
            {
                _storage.DeleteFile(deleted.CardImagePath);
                _storage.DeleteFile(deleted.DetailImagePath);
                _storage.DeleteFile(deleted.BannerImagePath);
                SetSuccess("Service deleted.");
            }
            return RedirectToAdmin();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateOrders([FromBody] List<int> orderedIds, CancellationToken cancellationToken)
        {
            await _serviceCatalog.UpdateServiceOrdersAsync(orderedIds, cancellationToken);
            return Ok();
        }

        // Service Features
        [HttpGet]
        public async Task<IActionResult> Features(int id, CancellationToken cancellationToken)
        {
            var service = await _serviceCatalog.GetByIdAsync(id, true, cancellationToken);
            if (service is null) return NotFound();
            ViewBag.Service = service;
            var features = await _serviceCatalog.GetFeaturesAsync(id, cancellationToken);
            return View(features);
        }

        [HttpGet]
        public async Task<IActionResult> CreateFeature(int serviceId, CancellationToken cancellationToken)
        {
            var service = await _serviceCatalog.GetByIdAsync(serviceId, false, cancellationToken);
            if (service is null) return NotFound();
            var list = await _serviceCatalog.GetFeaturesAsync(serviceId, cancellationToken);
            ViewBag.Service = service;
            return View(new ServiceFeatureFormModel { ServiceId = serviceId, DisplayOrder = list.Count + 1, IsActive = true });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateFeature(ServiceFeatureFormModel model, CancellationToken cancellationToken)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Service = await _serviceCatalog.GetByIdAsync(model.ServiceId, false, cancellationToken);
                return View(model);
            }

            var (ok, imgPath, err) = await ProcessUploadedImageAsync(_storage, model.ImageFile, null, false, "services", "Feature Image", cancellationToken);
            if (!ok)
            {
                ModelState.AddModelError(nameof(model.ImageFile), err!);
                ViewBag.Service = await _serviceCatalog.GetByIdAsync(model.ServiceId, false, cancellationToken);
                return View(model);
            }

            await _serviceCatalog.SaveFeatureAsync(new ServiceFeature
            {
                ServiceId = model.ServiceId,
                Title = model.Title.Trim(),
                TitleAr = model.TitleAr?.Trim(),
                Description = model.Description?.Trim(),
                DescriptionAr = model.DescriptionAr?.Trim(),
                ImagePath = imgPath,
                ImageAltText = CleanAlt(model.ImageAltText),
                DisplayOrder = model.DisplayOrder,
                IsActive = model.IsActive
            }, cancellationToken);

            SetSuccess("Service feature created.");
            return RedirectToAdmin(nameof(Features), new { id = model.ServiceId });
        }

        [HttpGet]
        public async Task<IActionResult> EditFeature(int id, CancellationToken cancellationToken)
        {
            var feature = await _serviceCatalog.GetFeatureByIdAsync(id, cancellationToken);
            if (feature is null) return NotFound();
            ViewBag.Service = await _serviceCatalog.GetByIdAsync(feature.ServiceId, false, cancellationToken);

            return View(new ServiceFeatureFormModel
            {
                Id = feature.Id,
                ServiceId = feature.ServiceId,
                Title = feature.Title,
                TitleAr = feature.TitleAr,
                Description = feature.Description,
                DescriptionAr = feature.DescriptionAr,
                ImagePath = feature.ImagePath,
                ImageAltText = feature.ImageAltText,
                DisplayOrder = feature.DisplayOrder,
                IsActive = feature.IsActive
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditFeature(int id, ServiceFeatureFormModel model, CancellationToken cancellationToken)
        {
            if (id != model.Id) return BadRequest();
            var feature = await _serviceCatalog.GetFeatureByIdAsync(id, cancellationToken);
            if (feature is null) return NotFound();

            if (!ModelState.IsValid)
            {
                model.ImagePath = feature.ImagePath;
                ViewBag.Service = await _serviceCatalog.GetByIdAsync(feature.ServiceId, false, cancellationToken);
                return View(model);
            }

            var (ok, imgPath, err) = await ProcessUploadedImageAsync(_storage, model.ImageFile, feature.ImagePath, model.RemoveImage, "services", "Feature Image", cancellationToken);
            if (!ok)
            {
                ModelState.AddModelError(nameof(model.ImageFile), err!);
                model.ImagePath = feature.ImagePath;
                ViewBag.Service = await _serviceCatalog.GetByIdAsync(feature.ServiceId, false, cancellationToken);
                return View(model);
            }

            feature.Title = model.Title.Trim();
            feature.TitleAr = model.TitleAr?.Trim();
            feature.Description = model.Description?.Trim();
            feature.DescriptionAr = model.DescriptionAr?.Trim();
            feature.ImagePath = imgPath;
            feature.ImageAltText = CleanAlt(model.ImageAltText);
            feature.DisplayOrder = model.DisplayOrder;
            feature.IsActive = model.IsActive;

            await _serviceCatalog.SaveFeatureAsync(feature, cancellationToken);
            SetSuccess("Service feature updated.");
            return RedirectToAdmin(nameof(Features), new { id = feature.ServiceId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteFeature(int id, CancellationToken cancellationToken)
        {
            var deleted = await _serviceCatalog.DeleteFeatureAsync(id, cancellationToken);
            if (deleted is not null)
            {
                _storage.DeleteFile(deleted.ImagePath);
                SetSuccess("Service feature deleted.");
                return RedirectToAdmin(nameof(Features), new { id = deleted.ServiceId });
            }
            return RedirectToAdmin();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateFeatureOrders(int serviceId, [FromBody] List<int> orderedIds, CancellationToken cancellationToken)
        {
            await _serviceCatalog.UpdateFeatureOrdersAsync(serviceId, orderedIds, cancellationToken);
            return Ok();
        }
    }
}
