using Kafproperties.Application.Common;
using Kafproperties.Application.Interfaces;
using Kafproperties.Application.Services;
using Kafproperties.Domain.Entities;
using Kafproperties.Web.Areas.Admin.Models;
using Microsoft.AspNetCore.Mvc;

namespace Kafproperties.Web.Areas.Admin.Controllers
{
    public class ContactController : AdminControllerBase
    {
        private readonly IContactService _contactService;
        private readonly IFileStorageService _storage;

        public ContactController(IContactService contactService, IFileStorageService storage)
        {
            _contactService = contactService;
            _storage = storage;
        }

        [HttpGet]
        public async Task<IActionResult> Index(CancellationToken cancellationToken)
        {
            var model = await _contactService.GetAdminIndexAsync(cancellationToken);
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SaveSettings(ContactSettingFormModel model, CancellationToken cancellationToken)
        {
            var existing = await _contactService.GetSiteSettingsAsync(cancellationToken);
            var (ok, bgPath, err) = await ProcessUploadedImageAsync(
                _storage, model.FormBackgroundImageFile, existing?.FormBackgroundImagePath ?? model.FormBackgroundImagePath, model.RemoveFormBackgroundImage, "contact", "Form Background Image", cancellationToken);
            if (!ok) { SetError(err!); return RedirectToAdmin(); }

            var entity = existing ?? new ContactSetting();
            entity.CallTitle = model.CallTitle?.Trim();
            entity.CallTitleAr = model.CallTitleAr?.Trim();
            entity.Phone1 = model.Phone1?.Trim();
            entity.Phone2 = model.Phone2?.Trim();
            entity.EmailTitle = model.EmailTitle?.Trim();
            entity.EmailTitleAr = model.EmailTitleAr?.Trim();
            entity.Email1 = model.Email1?.Trim();
            entity.Email2 = model.Email2?.Trim();
            entity.AddressTitle = model.AddressTitle?.Trim();
            entity.AddressTitleAr = model.AddressTitleAr?.Trim();
            entity.Address = model.Address;
            entity.AddressAr = model.AddressAr;
            entity.HomeFormSubTitle = model.HomeFormSubTitle?.Trim();
            entity.HomeFormSubTitleAr = model.HomeFormSubTitleAr?.Trim();
            entity.HomeFormTitle = model.HomeFormTitle?.Trim();
            entity.HomeFormTitleAr = model.HomeFormTitleAr?.Trim();
            entity.HomeAddressTitle = model.HomeAddressTitle?.Trim();
            entity.HomeAddressTitleAr = model.HomeAddressTitleAr?.Trim();
            entity.HomeAddress = model.HomeAddress;
            entity.HomeAddressAr = model.HomeAddressAr;
            entity.FormSubTitle = model.FormSubTitle?.Trim();
            entity.FormSubTitleAr = model.FormSubTitleAr?.Trim();
            entity.FormTitle = model.FormTitle?.Trim();
            entity.FormTitleAr = model.FormTitleAr?.Trim();
            entity.FormBackgroundImagePath = bgPath;
            entity.FormBackgroundImageAltText = CleanAlt(model.FormBackgroundImageAltText);
            entity.MapEmbedUrl = model.MapEmbedUrl?.Trim();
            entity.CopyrightText = model.CopyrightText?.Trim();
            entity.CopyrightTextAr = model.CopyrightTextAr?.Trim();
            entity.IsActive = model.IsActive;

            await _contactService.SaveSettingsAsync(entity, cancellationToken);
            SetSuccess("Contact & footer settings saved successfully.");
            return RedirectToAdmin();
        }

        // Social Links CRUD
        [HttpGet]
        public async Task<IActionResult> CreateSocialLink(CancellationToken cancellationToken)
        {
            var data = await _contactService.GetAdminIndexAsync(cancellationToken);
            return View(new SocialMediaLinkFormModel { DisplayOrder = data.SocialLinks.Count + 1, IsActive = true });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateSocialLink(SocialMediaLinkFormModel model, CancellationToken cancellationToken)
        {
            if (!ModelState.IsValid) return View(model);

            var iconClass = string.IsNullOrWhiteSpace(model.IconClass)
                ? SocialIconResolver.ResolveIconClass(model.Name)
                : model.IconClass.Trim();

            await _contactService.SaveSocialLinkAsync(new SocialMediaLink
            {
                Name = model.Name.Trim(),
                Url = model.Url.Trim(),
                IconClass = iconClass,
                DisplayOrder = model.DisplayOrder,
                IsActive = model.IsActive
            }, cancellationToken);

            SetSuccess("Social link added.");
            return RedirectToAdmin();
        }

        [HttpGet]
        public async Task<IActionResult> EditSocialLink(int id, CancellationToken cancellationToken)
        {
            var link = await _contactService.GetSocialLinkByIdAsync(id, cancellationToken);
            if (link is null) return NotFound();

            return View(new SocialMediaLinkFormModel
            {
                Id = link.Id,
                Name = link.Name,
                Url = link.Url,
                IconClass = link.IconClass,
                DisplayOrder = link.DisplayOrder,
                IsActive = link.IsActive
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditSocialLink(int id, SocialMediaLinkFormModel model, CancellationToken cancellationToken)
        {
            if (id != model.Id) return BadRequest();
            if (!ModelState.IsValid) return View(model);

            var link = await _contactService.GetSocialLinkByIdAsync(id, cancellationToken);
            if (link is null) return NotFound();

            link.Name = model.Name.Trim();
            link.Url = model.Url.Trim();
            link.IconClass = string.IsNullOrWhiteSpace(model.IconClass)
                ? SocialIconResolver.ResolveIconClass(model.Name)
                : model.IconClass.Trim();
            link.DisplayOrder = model.DisplayOrder;
            link.IsActive = model.IsActive;

            await _contactService.SaveSocialLinkAsync(link, cancellationToken);
            SetSuccess("Social link updated.");
            return RedirectToAdmin();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteSocialLink(int id, CancellationToken cancellationToken)
        {
            await _contactService.DeleteSocialLinkAsync(id, cancellationToken);
            SetSuccess("Social link deleted.");
            return RedirectToAdmin();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateSocialLinkOrders([FromBody] List<int> orderedIds, CancellationToken cancellationToken)
        {
            await _contactService.UpdateSocialLinkOrdersAsync(orderedIds, cancellationToken);
            return Ok();
        }

        // Contact Subjects CRUD
        [HttpGet]
        public async Task<IActionResult> CreateSubject(CancellationToken cancellationToken)
        {
            var data = await _contactService.GetAdminIndexAsync(cancellationToken);
            return View(new ContactSubjectFormModel { DisplayOrder = data.Subjects.Count + 1, IsActive = true });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateSubject(ContactSubjectFormModel model, CancellationToken cancellationToken)
        {
            if (!ModelState.IsValid) return View(model);

            await _contactService.SaveSubjectAsync(new ContactSubject
            {
                Title = model.Title.Trim(),
                TitleAr = model.TitleAr?.Trim(),
                DisplayOrder = model.DisplayOrder,
                IsActive = model.IsActive
            }, cancellationToken);

            SetSuccess("Contact inquiry subject added.");
            return RedirectToAdmin();
        }

        [HttpGet]
        public async Task<IActionResult> EditSubject(int id, CancellationToken cancellationToken)
        {
            var subject = await _contactService.GetSubjectByIdAsync(id, cancellationToken);
            if (subject is null) return NotFound();

            return View(new ContactSubjectFormModel
            {
                Id = subject.Id,
                Title = subject.Title,
                TitleAr = subject.TitleAr,
                DisplayOrder = subject.DisplayOrder,
                IsActive = subject.IsActive
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditSubject(int id, ContactSubjectFormModel model, CancellationToken cancellationToken)
        {
            if (id != model.Id) return BadRequest();
            if (!ModelState.IsValid) return View(model);

            var subject = await _contactService.GetSubjectByIdAsync(id, cancellationToken);
            if (subject is null) return NotFound();

            subject.Title = model.Title.Trim();
            subject.TitleAr = model.TitleAr?.Trim();
            subject.DisplayOrder = model.DisplayOrder;
            subject.IsActive = model.IsActive;

            await _contactService.SaveSubjectAsync(subject, cancellationToken);
            SetSuccess("Contact inquiry subject updated.");
            return RedirectToAdmin();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteSubject(int id, CancellationToken cancellationToken)
        {
            await _contactService.DeleteSubjectAsync(id, cancellationToken);
            SetSuccess("Contact inquiry subject deleted.");
            return RedirectToAdmin();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateSubjectOrders([FromBody] List<int> orderedIds, CancellationToken cancellationToken)
        {
            await _contactService.UpdateSubjectOrdersAsync(orderedIds, cancellationToken);
            return Ok();
        }

        // Inquiries
        [HttpGet]
        public async Task<IActionResult> Inquiry(int id, CancellationToken cancellationToken)
        {
            var inquiry = await _contactService.GetInquiryByIdAsync(id, cancellationToken);
            if (inquiry is null) return NotFound();

            await _contactService.MarkInquiryReadAsync(id, cancellationToken);
            return View(inquiry);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteInquiry(int id, CancellationToken cancellationToken)
        {
            await _contactService.DeleteInquiryAsync(id, cancellationToken);
            SetSuccess("Inquiry deleted.");
            return RedirectToAdmin();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteAllInquiries(CancellationToken cancellationToken)
        {
            var count = await _contactService.DeleteAllInquiriesAsync(cancellationToken);
            SetSuccess(count > 0 ? $"Deleted {count} inquiries." : "No inquiries to delete.");
            return RedirectToAdmin();
        }
    }
}
