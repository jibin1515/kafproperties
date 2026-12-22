using Kafproperties.Application.Common;
using Kafproperties.Application.Interfaces;
using Kafproperties.Application.Services;
using Kafproperties.Domain.Entities;
using Kafproperties.Web.Areas.Admin.Models;
using Microsoft.AspNetCore.Mvc;

namespace Kafproperties.Web.Areas.Admin.Controllers
{
    public class NewsController : AdminControllerBase
    {
        protected virtual string DefaultArticleType => "News";
        protected virtual string SectionDisplayTitle => "News & Updates";
        protected virtual string ViewFolder => "~/Areas/Admin/Views/News";
        protected virtual string UploadFolder => "news";

        private readonly INewsCatalogService _newsCatalog;
        private readonly IFileStorageService _storage;

        public NewsController(INewsCatalogService newsCatalog, IFileStorageService storage)
        {
            _newsCatalog = newsCatalog;
            _storage = storage;
        }

        [HttpGet]
        public async Task<IActionResult> Index(CancellationToken cancellationToken)
        {
            ViewBag.SectionTitle = SectionDisplayTitle;
            var model = await _newsCatalog.GetAdminIndexAsync(DefaultArticleType, cancellationToken);
            return View($"{ViewFolder}/Index.cshtml", model);
        }

        [HttpGet]
        public async Task<IActionResult> Create(CancellationToken cancellationToken)
        {
            ViewBag.SectionTitle = SectionDisplayTitle;
            var data = await _newsCatalog.GetAdminIndexAsync(DefaultArticleType, cancellationToken);
            return View($"{ViewFolder}/Create.cshtml", new NewsArticleFormModel
            {
                ArticleType = DefaultArticleType,
                PublishedDate = DateTime.UtcNow.Date,
                DisplayOrder = data.Articles.Count + 1,
                IsActive = true,
                ShowOnHome = string.Equals(DefaultArticleType, "News", StringComparison.OrdinalIgnoreCase)
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(NewsArticleFormModel model, CancellationToken cancellationToken)
        {
            ViewBag.SectionTitle = SectionDisplayTitle;
            model.ArticleType = DefaultArticleType;
            model.PageUrl = SlugHelper.Normalize(string.IsNullOrWhiteSpace(model.PageUrl) ? model.Title : model.PageUrl);
            if (string.IsNullOrWhiteSpace(model.PageUrl))
            {
                ModelState.AddModelError(nameof(model.PageUrl), "Valid URL slug is required.");
            }
            else if (await _newsCatalog.IsPageUrlTakenAsync(model.PageUrl, null, cancellationToken))
            {
                ModelState.AddModelError(nameof(model.PageUrl), "This URL slug is already in use.");
            }

            if (!ModelState.IsValid) return View($"{ViewFolder}/Create.cshtml", model);

            var (okCard, cardPath, errCard) = await ProcessUploadedImageAsync(_storage, model.CardImageFile, null, false, UploadFolder, "Card Image", cancellationToken);
            if (!okCard) { ModelState.AddModelError(nameof(model.CardImageFile), errCard!); return View($"{ViewFolder}/Create.cshtml", model); }

            var (okDetail, detailPath, errDetail) = await ProcessUploadedImageAsync(_storage, model.DetailImageFile, null, false, UploadFolder, "Detail Image", cancellationToken);
            if (!okDetail) { ModelState.AddModelError(nameof(model.DetailImageFile), errDetail!); return View($"{ViewFolder}/Create.cshtml", model); }

            var (okBanner, bannerPath, errBanner) = await ProcessUploadedImageAsync(_storage, model.BannerImageFile, null, false, UploadFolder, "Banner Image", cancellationToken);
            if (!okBanner) { ModelState.AddModelError(nameof(model.BannerImageFile), errBanner!); return View($"{ViewFolder}/Create.cshtml", model); }

            await _newsCatalog.SaveArticleAsync(new NewsArticle
            {
                ArticleType = DefaultArticleType,
                Title = model.Title.Trim(),
                TitleAr = model.TitleAr?.Trim(),
                PageUrl = model.PageUrl,
                Category = model.Category?.Trim(),
                CategoryAr = model.CategoryAr?.Trim(),
                PublishedDate = model.PublishedDate,
                Summary = model.Summary?.Trim(),
                SummaryAr = model.SummaryAr?.Trim(),
                Content = model.Content,
                ContentAr = model.ContentAr,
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

            SetSuccess($"{SectionDisplayTitle} item created successfully.");
            return RedirectToAdmin();
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken cancellationToken)
        {
            ViewBag.SectionTitle = SectionDisplayTitle;
            var item = await _newsCatalog.GetArticleByIdAsync(id, false, cancellationToken);
            if (item is null) return NotFound();

            return View($"{ViewFolder}/Edit.cshtml", new NewsArticleFormModel
            {
                Id = item.Id,
                ArticleType = item.ArticleType,
                Title = item.Title,
                TitleAr = item.TitleAr,
                PageUrl = item.PageUrl,
                Category = item.Category,
                CategoryAr = item.CategoryAr,
                PublishedDate = item.PublishedDate,
                Summary = item.Summary,
                SummaryAr = item.SummaryAr,
                Content = item.Content,
                ContentAr = item.ContentAr,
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
        public async Task<IActionResult> Edit(int id, NewsArticleFormModel model, CancellationToken cancellationToken)
        {
            ViewBag.SectionTitle = SectionDisplayTitle;
            if (id != model.Id) return BadRequest();
            var item = await _newsCatalog.GetArticleByIdAsync(id, false, cancellationToken);
            if (item is null) return NotFound();

            model.ArticleType = item.ArticleType;
            model.PageUrl = SlugHelper.Normalize(string.IsNullOrWhiteSpace(model.PageUrl) ? model.Title : model.PageUrl);
            if (string.IsNullOrWhiteSpace(model.PageUrl))
            {
                ModelState.AddModelError(nameof(model.PageUrl), "Valid URL slug is required.");
            }
            else if (await _newsCatalog.IsPageUrlTakenAsync(model.PageUrl, id, cancellationToken))
            {
                ModelState.AddModelError(nameof(model.PageUrl), "This URL slug is already in use.");
            }

            if (!ModelState.IsValid)
            {
                model.CardImagePath = item.CardImagePath;
                model.DetailImagePath = item.DetailImagePath;
                model.BannerImagePath = item.BannerImagePath;
                return View($"{ViewFolder}/Edit.cshtml", model);
            }

            var (okCard, cardPath, errCard) = await ProcessUploadedImageAsync(_storage, model.CardImageFile, item.CardImagePath, model.RemoveCardImage, UploadFolder, "Card Image", cancellationToken);
            if (!okCard) { ModelState.AddModelError(nameof(model.CardImageFile), errCard!); return View($"{ViewFolder}/Edit.cshtml", model); }

            var (okDetail, detailPath, errDetail) = await ProcessUploadedImageAsync(_storage, model.DetailImageFile, item.DetailImagePath, model.RemoveDetailImage, UploadFolder, "Detail Image", cancellationToken);
            if (!okDetail) { ModelState.AddModelError(nameof(model.DetailImageFile), errDetail!); return View($"{ViewFolder}/Edit.cshtml", model); }

            var (okBanner, bannerPath, errBanner) = await ProcessUploadedImageAsync(_storage, model.BannerImageFile, item.BannerImagePath, model.RemoveBannerImage, UploadFolder, "Banner Image", cancellationToken);
            if (!okBanner) { ModelState.AddModelError(nameof(model.BannerImageFile), errBanner!); return View($"{ViewFolder}/Edit.cshtml", model); }

            item.Title = model.Title.Trim();
            item.TitleAr = model.TitleAr?.Trim();
            item.PageUrl = model.PageUrl;
            item.Category = model.Category?.Trim();
            item.CategoryAr = model.CategoryAr?.Trim();
            item.PublishedDate = model.PublishedDate;
            item.Summary = model.Summary?.Trim();
            item.SummaryAr = model.SummaryAr?.Trim();
            item.Content = model.Content;
            item.ContentAr = model.ContentAr;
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

            await _newsCatalog.SaveArticleAsync(item, cancellationToken);
            SetSuccess($"{SectionDisplayTitle} item updated successfully.");
            return RedirectToAdmin();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
        {
            var deleted = await _newsCatalog.DeleteArticleAsync(id, cancellationToken);
            if (deleted is not null)
            {
                _storage.DeleteFile(deleted.CardImagePath);
                _storage.DeleteFile(deleted.DetailImagePath);
                _storage.DeleteFile(deleted.BannerImagePath);
                SetSuccess($"{SectionDisplayTitle} item deleted.");
            }
            return RedirectToAdmin();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateOrders([FromBody] List<int> orderedIds, CancellationToken cancellationToken)
        {
            await _newsCatalog.UpdateArticleOrdersAsync(orderedIds, cancellationToken);
            return Ok();
        }

        // Gallery CRUD
        [HttpGet]
        public async Task<IActionResult> Gallery(int id, CancellationToken cancellationToken)
        {
            var article = await _newsCatalog.GetArticleByIdAsync(id, true, cancellationToken);
            if (article is null) return NotFound();
            ViewBag.Article = article;
            var images = await _newsCatalog.GetGalleryImagesAsync(id, cancellationToken);
            return View($"{ViewFolder}/Gallery.cshtml", images);
        }

        [HttpGet]
        public async Task<IActionResult> CreateGalleryImage(int newsArticleId, CancellationToken cancellationToken)
        {
            var article = await _newsCatalog.GetArticleByIdAsync(newsArticleId, false, cancellationToken);
            if (article is null) return NotFound();
            var list = await _newsCatalog.GetGalleryImagesAsync(newsArticleId, cancellationToken);
            ViewBag.Article = article;
            return View($"{ViewFolder}/CreateGalleryImage.cshtml", new NewsGalleryImageFormModel
            {
                NewsArticleId = newsArticleId,
                DisplayOrder = list.Count + 1,
                IsActive = true
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateGalleryImage(NewsGalleryImageFormModel model, CancellationToken cancellationToken)
        {
            if (model.ImageFile is null || model.ImageFile.Length == 0)
            {
                ModelState.AddModelError(nameof(model.ImageFile), "Please upload a gallery image.");
            }
            if (!ModelState.IsValid)
            {
                ViewBag.Article = await _newsCatalog.GetArticleByIdAsync(model.NewsArticleId, false, cancellationToken);
                return View($"{ViewFolder}/CreateGalleryImage.cshtml", model);
            }

            var (ok, imagePath, err) = await ProcessUploadedImageAsync(_storage, model.ImageFile, null, false, UploadFolder, "Gallery Image", cancellationToken);
            if (!ok)
            {
                ModelState.AddModelError(nameof(model.ImageFile), err!);
                ViewBag.Article = await _newsCatalog.GetArticleByIdAsync(model.NewsArticleId, false, cancellationToken);
                return View($"{ViewFolder}/CreateGalleryImage.cshtml", model);
            }

            await _newsCatalog.SaveGalleryImageAsync(new NewsGalleryImage
            {
                NewsArticleId = model.NewsArticleId,
                ImagePath = imagePath!,
                AltText = CleanAlt(model.AltText),
                DisplayOrder = model.DisplayOrder,
                IsActive = model.IsActive
            }, cancellationToken);

            SetSuccess("Gallery image added.");
            return RedirectToAdmin(nameof(Gallery), new { id = model.NewsArticleId });
        }

        [HttpGet]
        public async Task<IActionResult> EditGalleryImage(int id, CancellationToken cancellationToken)
        {
            var image = await _newsCatalog.GetGalleryImageByIdAsync(id, cancellationToken);
            if (image is null) return NotFound();
            ViewBag.Article = await _newsCatalog.GetArticleByIdAsync(image.NewsArticleId, false, cancellationToken);

            return View($"{ViewFolder}/EditGalleryImage.cshtml", new NewsGalleryImageFormModel
            {
                Id = image.Id,
                NewsArticleId = image.NewsArticleId,
                ImagePath = image.ImagePath,
                AltText = image.AltText,
                DisplayOrder = image.DisplayOrder,
                IsActive = image.IsActive
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditGalleryImage(int id, NewsGalleryImageFormModel model, CancellationToken cancellationToken)
        {
            if (id != model.Id) return BadRequest();
            var image = await _newsCatalog.GetGalleryImageByIdAsync(id, cancellationToken);
            if (image is null) return NotFound();

            if (!ModelState.IsValid)
            {
                model.ImagePath = image.ImagePath;
                ViewBag.Article = await _newsCatalog.GetArticleByIdAsync(image.NewsArticleId, false, cancellationToken);
                return View($"{ViewFolder}/EditGalleryImage.cshtml", model);
            }

            var (ok, imagePath, err) = await ProcessUploadedImageAsync(_storage, model.ImageFile, image.ImagePath, model.RemoveImage, UploadFolder, "Gallery Image", cancellationToken);
            if (!ok || string.IsNullOrWhiteSpace(imagePath))
            {
                ModelState.AddModelError(nameof(model.ImageFile), err ?? "Gallery image cannot be empty.");
                model.ImagePath = image.ImagePath;
                ViewBag.Article = await _newsCatalog.GetArticleByIdAsync(image.NewsArticleId, false, cancellationToken);
                return View($"{ViewFolder}/EditGalleryImage.cshtml", model);
            }

            image.ImagePath = imagePath;
            image.AltText = CleanAlt(model.AltText);
            image.DisplayOrder = model.DisplayOrder;
            image.IsActive = model.IsActive;

            await _newsCatalog.SaveGalleryImageAsync(image, cancellationToken);
            SetSuccess("Gallery image updated.");
            return RedirectToAdmin(nameof(Gallery), new { id = image.NewsArticleId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteGalleryImage(int id, CancellationToken cancellationToken)
        {
            var deleted = await _newsCatalog.DeleteGalleryImageAsync(id, cancellationToken);
            if (deleted is not null)
            {
                _storage.DeleteFile(deleted.ImagePath);
                SetSuccess("Gallery image removed.");
                return RedirectToAdmin(nameof(Gallery), new { id = deleted.NewsArticleId });
            }
            return RedirectToAdmin();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateGalleryOrders(int newsArticleId, [FromBody] List<int> orderedIds, CancellationToken cancellationToken)
        {
            await _newsCatalog.UpdateGalleryImageOrdersAsync(newsArticleId, orderedIds, cancellationToken);
            return Ok();
        }
    }
}
