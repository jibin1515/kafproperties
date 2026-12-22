using Kafproperties.Application.Common;
using Kafproperties.Application.Interfaces;
using Kafproperties.Application.Services;
using Kafproperties.Domain.Entities;
using Kafproperties.Web.Areas.Admin.Models;
using Microsoft.AspNetCore.Mvc;

namespace Kafproperties.Web.Areas.Admin.Controllers
{
    public class PropertiesController : AdminControllerBase
    {
        private readonly IPropertyCatalogService _propertyCatalog;
        private readonly IFileStorageService _storage;

        public PropertiesController(IPropertyCatalogService propertyCatalog, IFileStorageService storage)
        {
            _propertyCatalog = propertyCatalog;
            _storage = storage;
        }

        [HttpGet]
        public async Task<IActionResult> Index(CancellationToken cancellationToken)
        {
            var model = await _propertyCatalog.GetAdminIndexAsync(cancellationToken);
            return View(model);
        }

        // Categories CRUD
        [HttpGet]
        public async Task<IActionResult> CreateCategory(CancellationToken cancellationToken)
        {
            var categories = await _propertyCatalog.GetCategoriesAsync(false, cancellationToken);
            return View(new PropertyCategoryFormModel { DisplayOrder = categories.Count + 1, IsActive = true });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateCategory(PropertyCategoryFormModel model, CancellationToken cancellationToken)
        {
            model.Slug = SlugHelper.Normalize(string.IsNullOrWhiteSpace(model.Slug) ? model.Name : model.Slug);
            if (string.IsNullOrWhiteSpace(model.Slug))
            {
                ModelState.AddModelError(nameof(model.Slug), "Valid URL slug is required.");
            }
            else if (await _propertyCatalog.IsCategorySlugTakenAsync(model.Slug, null, cancellationToken))
            {
                ModelState.AddModelError(nameof(model.Slug), "This category slug is already in use.");
            }

            if (!ModelState.IsValid) return View(model);

            await _propertyCatalog.SaveCategoryAsync(new PropertyCategory
            {
                Name = model.Name.Trim(),
                NameAr = model.NameAr?.Trim(),
                Slug = model.Slug,
                DisplayOrder = model.DisplayOrder,
                IsActive = model.IsActive
            }, cancellationToken);

            SetSuccess("Property category created.");
            return RedirectToAdmin();
        }

        [HttpGet]
        public async Task<IActionResult> EditCategory(int id, CancellationToken cancellationToken)
        {
            var category = await _propertyCatalog.GetCategoryByIdAsync(id, cancellationToken);
            if (category is null) return NotFound();

            return View(new PropertyCategoryFormModel
            {
                Id = category.Id,
                Name = category.Name,
                NameAr = category.NameAr,
                Slug = category.Slug,
                DisplayOrder = category.DisplayOrder,
                IsActive = category.IsActive
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditCategory(int id, PropertyCategoryFormModel model, CancellationToken cancellationToken)
        {
            if (id != model.Id) return BadRequest();
            var category = await _propertyCatalog.GetCategoryByIdAsync(id, cancellationToken);
            if (category is null) return NotFound();

            model.Slug = SlugHelper.Normalize(string.IsNullOrWhiteSpace(model.Slug) ? model.Name : model.Slug);
            if (string.IsNullOrWhiteSpace(model.Slug))
            {
                ModelState.AddModelError(nameof(model.Slug), "Valid URL slug is required.");
            }
            else if (await _propertyCatalog.IsCategorySlugTakenAsync(model.Slug, id, cancellationToken))
            {
                ModelState.AddModelError(nameof(model.Slug), "This category slug is already in use.");
            }

            if (!ModelState.IsValid) return View(model);

            category.Name = model.Name.Trim();
            category.NameAr = model.NameAr?.Trim();
            category.Slug = model.Slug;
            category.DisplayOrder = model.DisplayOrder;
            category.IsActive = model.IsActive;

            await _propertyCatalog.SaveCategoryAsync(category, cancellationToken);
            SetSuccess("Property category updated.");
            return RedirectToAdmin();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteCategory(int id, CancellationToken cancellationToken)
        {
            await _propertyCatalog.DeleteCategoryAsync(id, cancellationToken);
            SetSuccess("Property category deleted.");
            return RedirectToAdmin();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateCategoryOrders([FromBody] List<int> orderedIds, CancellationToken cancellationToken)
        {
            await _propertyCatalog.UpdateCategoryOrdersAsync(orderedIds, cancellationToken);
            return Ok();
        }

        // Properties CRUD
        [HttpGet]
        public async Task<IActionResult> Create(CancellationToken cancellationToken)
        {
            var data = await _propertyCatalog.GetAdminIndexAsync(cancellationToken);
            return View(new PropertyFormModel
            {
                Categories = data.Categories,
                DisplayOrder = data.Properties.Count + 1,
                IsActive = true,
                ShowOnHome = true
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(PropertyFormModel model, CancellationToken cancellationToken)
        {
            model.PageUrl = SlugHelper.Normalize(string.IsNullOrWhiteSpace(model.PageUrl) ? model.Title : model.PageUrl);
            if (string.IsNullOrWhiteSpace(model.PageUrl))
            {
                ModelState.AddModelError(nameof(model.PageUrl), "Valid URL slug is required.");
            }
            else if (await _propertyCatalog.IsPropertyPageUrlTakenAsync(model.PageUrl, null, cancellationToken))
            {
                ModelState.AddModelError(nameof(model.PageUrl), "This property URL slug is already in use.");
            }

            if (!ModelState.IsValid)
            {
                model.Categories = await _propertyCatalog.GetCategoriesAsync(false, cancellationToken);
                return View(model);
            }

            var (okCard, cardPath, errCard) = await ProcessUploadedImageAsync(_storage, model.CardImageFile, null, false, "properties", "Card Image", cancellationToken);
            if (!okCard) { ModelState.AddModelError(nameof(model.CardImageFile), errCard!); model.Categories = await _propertyCatalog.GetCategoriesAsync(false, cancellationToken); return View(model); }

            var (okDetail, detailPath, errDetail) = await ProcessUploadedImageAsync(_storage, model.DetailImageFile, null, false, "properties", "Detail Image", cancellationToken);
            if (!okDetail) { ModelState.AddModelError(nameof(model.DetailImageFile), errDetail!); model.Categories = await _propertyCatalog.GetCategoriesAsync(false, cancellationToken); return View(model); }

            var (okBanner, bannerPath, errBanner) = await ProcessUploadedImageAsync(_storage, model.BannerImageFile, null, false, "properties", "Banner Image", cancellationToken);
            if (!okBanner) { ModelState.AddModelError(nameof(model.BannerImageFile), errBanner!); model.Categories = await _propertyCatalog.GetCategoriesAsync(false, cancellationToken); return View(model); }

            await _propertyCatalog.SavePropertyAsync(new Property
            {
                PropertyCategoryId = model.PropertyCategoryId,
                Title = model.Title.Trim(),
                TitleAr = model.TitleAr?.Trim(),
                PageUrl = model.PageUrl,
                CategoryLabel = model.CategoryLabel?.Trim(),
                CategoryLabelAr = model.CategoryLabelAr?.Trim(),
                ClientName = model.ClientName?.Trim(),
                ClientNameAr = model.ClientNameAr?.Trim(),
                Industry = model.Industry?.Trim(),
                IndustryAr = model.IndustryAr?.Trim(),
                ServicesSummary = model.ServicesSummary?.Trim(),
                ServicesSummaryAr = model.ServicesSummaryAr?.Trim(),
                WebsiteUrl = model.WebsiteUrl?.Trim(),
                Location = model.Location?.Trim(),
                LocationAr = model.LocationAr?.Trim(),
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
                ShowOnHome = model.ShowOnHome,
                DisplayOrder = model.DisplayOrder,
                IsActive = model.IsActive,
                MetaTitle = model.MetaTitle?.Trim(),
                MetaTitleAr = model.MetaTitleAr?.Trim(),
                MetaDescription = model.MetaDescription?.Trim(),
                MetaDescriptionAr = model.MetaDescriptionAr?.Trim()
            }, cancellationToken);

            SetSuccess("Property created successfully.");
            return RedirectToAdmin();
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken cancellationToken)
        {
            var item = await _propertyCatalog.GetPropertyByIdAsync(id, false, cancellationToken);
            if (item is null) return NotFound();

            return View(new PropertyFormModel
            {
                Id = item.Id,
                PropertyCategoryId = item.PropertyCategoryId,
                Categories = await _propertyCatalog.GetCategoriesAsync(false, cancellationToken),
                Title = item.Title,
                TitleAr = item.TitleAr,
                PageUrl = item.PageUrl,
                CategoryLabel = item.CategoryLabel,
                CategoryLabelAr = item.CategoryLabelAr,
                ClientName = item.ClientName,
                ClientNameAr = item.ClientNameAr,
                Industry = item.Industry,
                IndustryAr = item.IndustryAr,
                ServicesSummary = item.ServicesSummary,
                ServicesSummaryAr = item.ServicesSummaryAr,
                WebsiteUrl = item.WebsiteUrl,
                Location = item.Location,
                LocationAr = item.LocationAr,
                Overview = item.Overview,
                OverviewAr = item.OverviewAr,
                CardImagePath = item.CardImagePath,
                CardImageAltText = item.CardImageAltText,
                DetailImagePath = item.DetailImagePath,
                DetailImageAltText = item.DetailImageAltText,
                BannerImagePath = item.BannerImagePath,
                BannerImageAltText = item.BannerImageAltText,
                ButtonText = item.ButtonText,
                ButtonTextAr = item.ButtonTextAr,
                ShowOnHome = item.ShowOnHome,
                DisplayOrder = item.DisplayOrder,
                IsActive = item.IsActive,
                MetaTitle = item.MetaTitle,
                MetaTitleAr = item.MetaTitleAr,
                MetaDescription = item.MetaDescription,
                MetaDescriptionAr = item.MetaDescriptionAr
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, PropertyFormModel model, CancellationToken cancellationToken)
        {
            if (id != model.Id) return BadRequest();
            var item = await _propertyCatalog.GetPropertyByIdAsync(id, false, cancellationToken);
            if (item is null) return NotFound();

            model.PageUrl = SlugHelper.Normalize(string.IsNullOrWhiteSpace(model.PageUrl) ? model.Title : model.PageUrl);
            if (string.IsNullOrWhiteSpace(model.PageUrl))
            {
                ModelState.AddModelError(nameof(model.PageUrl), "Valid URL slug is required.");
            }
            else if (await _propertyCatalog.IsPropertyPageUrlTakenAsync(model.PageUrl, id, cancellationToken))
            {
                ModelState.AddModelError(nameof(model.PageUrl), "This property URL slug is already in use.");
            }

            if (!ModelState.IsValid)
            {
                model.Categories = await _propertyCatalog.GetCategoriesAsync(false, cancellationToken);
                model.CardImagePath = item.CardImagePath;
                model.DetailImagePath = item.DetailImagePath;
                model.BannerImagePath = item.BannerImagePath;
                return View(model);
            }

            var (okCard, cardPath, errCard) = await ProcessUploadedImageAsync(_storage, model.CardImageFile, item.CardImagePath, model.RemoveCardImage, "properties", "Card Image", cancellationToken);
            if (!okCard) { ModelState.AddModelError(nameof(model.CardImageFile), errCard!); model.Categories = await _propertyCatalog.GetCategoriesAsync(false, cancellationToken); return View(model); }

            var (okDetail, detailPath, errDetail) = await ProcessUploadedImageAsync(_storage, model.DetailImageFile, item.DetailImagePath, model.RemoveDetailImage, "properties", "Detail Image", cancellationToken);
            if (!okDetail) { ModelState.AddModelError(nameof(model.DetailImageFile), errDetail!); model.Categories = await _propertyCatalog.GetCategoriesAsync(false, cancellationToken); return View(model); }

            var (okBanner, bannerPath, errBanner) = await ProcessUploadedImageAsync(_storage, model.BannerImageFile, item.BannerImagePath, model.RemoveBannerImage, "properties", "Banner Image", cancellationToken);
            if (!okBanner) { ModelState.AddModelError(nameof(model.BannerImageFile), errBanner!); model.Categories = await _propertyCatalog.GetCategoriesAsync(false, cancellationToken); return View(model); }

            item.PropertyCategoryId = model.PropertyCategoryId;
            item.Title = model.Title.Trim();
            item.TitleAr = model.TitleAr?.Trim();
            item.PageUrl = model.PageUrl;
            item.CategoryLabel = model.CategoryLabel?.Trim();
            item.CategoryLabelAr = model.CategoryLabelAr?.Trim();
            item.ClientName = model.ClientName?.Trim();
            item.ClientNameAr = model.ClientNameAr?.Trim();
            item.Industry = model.Industry?.Trim();
            item.IndustryAr = model.IndustryAr?.Trim();
            item.ServicesSummary = model.ServicesSummary?.Trim();
            item.ServicesSummaryAr = model.ServicesSummaryAr?.Trim();
            item.WebsiteUrl = model.WebsiteUrl?.Trim();
            item.Location = model.Location?.Trim();
            item.LocationAr = model.LocationAr?.Trim();
            item.Overview = model.Overview;
            item.OverviewAr = model.OverviewAr;
            item.CardImagePath = cardPath;
            item.CardImageAltText = CleanAlt(model.CardImageAltText);
            item.DetailImagePath = detailPath;
            item.DetailImageAltText = CleanAlt(model.DetailImageAltText);
            item.BannerImagePath = bannerPath;
            item.BannerImageAltText = CleanAlt(model.BannerImageAltText);
            item.ButtonText = model.ButtonText?.Trim();
            item.ButtonTextAr = model.ButtonTextAr?.Trim();
            item.ShowOnHome = model.ShowOnHome;
            item.DisplayOrder = model.DisplayOrder;
            item.IsActive = model.IsActive;
            item.MetaTitle = model.MetaTitle?.Trim();
            item.MetaTitleAr = model.MetaTitleAr?.Trim();
            item.MetaDescription = model.MetaDescription?.Trim();
            item.MetaDescriptionAr = model.MetaDescriptionAr?.Trim();

            await _propertyCatalog.SavePropertyAsync(item, cancellationToken);
            SetSuccess("Property updated successfully.");
            return RedirectToAdmin();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
        {
            var deleted = await _propertyCatalog.DeletePropertyAsync(id, cancellationToken);
            if (deleted is not null)
            {
                _storage.DeleteFile(deleted.CardImagePath);
                _storage.DeleteFile(deleted.DetailImagePath);
                _storage.DeleteFile(deleted.BannerImagePath);
                SetSuccess("Property deleted.");
            }
            return RedirectToAdmin();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateOrders([FromBody] List<int> orderedIds, CancellationToken cancellationToken)
        {
            await _propertyCatalog.UpdatePropertyOrdersAsync(orderedIds, cancellationToken);
            return Ok();
        }

        // Gallery CRUD
        [HttpGet]
        public async Task<IActionResult> Gallery(int id, CancellationToken cancellationToken)
        {
            var property = await _propertyCatalog.GetPropertyByIdAsync(id, true, cancellationToken);
            if (property is null) return NotFound();
            ViewBag.Property = property;
            var images = await _propertyCatalog.GetGalleryImagesAsync(id, cancellationToken);
            return View(images);
        }

        [HttpGet]
        public async Task<IActionResult> CreateGalleryImage(int propertyId, CancellationToken cancellationToken)
        {
            var property = await _propertyCatalog.GetPropertyByIdAsync(propertyId, false, cancellationToken);
            if (property is null) return NotFound();
            var list = await _propertyCatalog.GetGalleryImagesAsync(propertyId, cancellationToken);
            ViewBag.Property = property;
            return View(new PropertyGalleryImageFormModel { PropertyId = propertyId, DisplayOrder = list.Count + 1, IsActive = true });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateGalleryImage(PropertyGalleryImageFormModel model, CancellationToken cancellationToken)
        {
            if (model.ImageFile is null || model.ImageFile.Length == 0)
            {
                ModelState.AddModelError(nameof(model.ImageFile), "Please upload a gallery image.");
            }
            if (!ModelState.IsValid)
            {
                ViewBag.Property = await _propertyCatalog.GetPropertyByIdAsync(model.PropertyId, false, cancellationToken);
                return View(model);
            }

            var (ok, imagePath, err) = await ProcessUploadedImageAsync(_storage, model.ImageFile, null, false, "properties", "Gallery Image", cancellationToken);
            if (!ok)
            {
                ModelState.AddModelError(nameof(model.ImageFile), err!);
                ViewBag.Property = await _propertyCatalog.GetPropertyByIdAsync(model.PropertyId, false, cancellationToken);
                return View(model);
            }

            await _propertyCatalog.SaveGalleryImageAsync(new PropertyGalleryImage
            {
                PropertyId = model.PropertyId,
                ImagePath = imagePath!,
                AltText = CleanAlt(model.AltText),
                DisplayOrder = model.DisplayOrder,
                IsActive = model.IsActive
            }, cancellationToken);

            SetSuccess("Gallery image added.");
            return RedirectToAdmin(nameof(Gallery), new { id = model.PropertyId });
        }

        [HttpGet]
        public async Task<IActionResult> EditGalleryImage(int id, CancellationToken cancellationToken)
        {
            var image = await _propertyCatalog.GetGalleryImageByIdAsync(id, cancellationToken);
            if (image is null) return NotFound();
            ViewBag.Property = await _propertyCatalog.GetPropertyByIdAsync(image.PropertyId, false, cancellationToken);

            return View(new PropertyGalleryImageFormModel
            {
                Id = image.Id,
                PropertyId = image.PropertyId,
                ImagePath = image.ImagePath,
                AltText = image.AltText,
                DisplayOrder = image.DisplayOrder,
                IsActive = image.IsActive
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditGalleryImage(int id, PropertyGalleryImageFormModel model, CancellationToken cancellationToken)
        {
            if (id != model.Id) return BadRequest();
            var image = await _propertyCatalog.GetGalleryImageByIdAsync(id, cancellationToken);
            if (image is null) return NotFound();

            if (!ModelState.IsValid)
            {
                model.ImagePath = image.ImagePath;
                ViewBag.Property = await _propertyCatalog.GetPropertyByIdAsync(image.PropertyId, false, cancellationToken);
                return View(model);
            }

            var (ok, imagePath, err) = await ProcessUploadedImageAsync(_storage, model.ImageFile, image.ImagePath, model.RemoveImage, "properties", "Gallery Image", cancellationToken);
            if (!ok || string.IsNullOrWhiteSpace(imagePath))
            {
                ModelState.AddModelError(nameof(model.ImageFile), err ?? "Gallery image cannot be empty.");
                model.ImagePath = image.ImagePath;
                ViewBag.Property = await _propertyCatalog.GetPropertyByIdAsync(image.PropertyId, false, cancellationToken);
                return View(model);
            }

            image.ImagePath = imagePath;
            image.AltText = CleanAlt(model.AltText);
            image.DisplayOrder = model.DisplayOrder;
            image.IsActive = model.IsActive;

            await _propertyCatalog.SaveGalleryImageAsync(image, cancellationToken);
            SetSuccess("Gallery image updated.");
            return RedirectToAdmin(nameof(Gallery), new { id = image.PropertyId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteGalleryImage(int id, CancellationToken cancellationToken)
        {
            var deleted = await _propertyCatalog.DeleteGalleryImageAsync(id, cancellationToken);
            if (deleted is not null)
            {
                _storage.DeleteFile(deleted.ImagePath);
                SetSuccess("Gallery image removed.");
                return RedirectToAdmin(nameof(Gallery), new { id = deleted.PropertyId });
            }
            return RedirectToAdmin();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateGalleryOrders(int propertyId, [FromBody] List<int> orderedIds, CancellationToken cancellationToken)
        {
            await _propertyCatalog.UpdateGalleryImageOrdersAsync(propertyId, orderedIds, cancellationToken);
            return Ok();
        }
    }
}
