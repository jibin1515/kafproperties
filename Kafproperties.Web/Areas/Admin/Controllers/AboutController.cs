using Kafproperties.Application.Interfaces;
using Kafproperties.Application.Services;
using Kafproperties.Domain.Entities;
using Kafproperties.Web.Areas.Admin.Models;
using Microsoft.AspNetCore.Mvc;

namespace Kafproperties.Web.Areas.Admin.Controllers
{
    public class AboutController : AdminControllerBase
    {
        private readonly IAboutService _aboutService;
        private readonly IFileStorageService _storage;

        public AboutController(IAboutService aboutService, IFileStorageService storage)
        {
            _aboutService = aboutService;
            _storage = storage;
        }

        [HttpGet]
        public async Task<IActionResult> Index(CancellationToken cancellationToken)
        {
            var model = await _aboutService.GetAdminAsync(cancellationToken);
            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> VisionMission(CancellationToken cancellationToken)
        {
            var model = await _aboutService.GetAdminAsync(cancellationToken);
            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> BoardDirectors(CancellationToken cancellationToken)
        {
            var model = await _aboutService.GetAdminAsync(cancellationToken);
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SaveOverview(AboutOverviewFormModel model, CancellationToken cancellationToken)
        {
            var existing = await _aboutService.GetOverviewAsync(cancellationToken);

            var (okImg, imgPath, errImg) = await ProcessUploadedImageAsync(
                _storage, model.ImageFile, existing?.ImagePath ?? model.ImagePath, model.RemoveImage, "about", "Overview Image", cancellationToken);
            if (!okImg) { SetError(errImg!); return RedirectToAdmin(); }

            var (okPres, presPath, errPres) = await ProcessUploadedImageAsync(
                _storage, model.PresenceImageFile, existing?.PresenceImagePath ?? model.PresenceImagePath, model.RemovePresenceImage, "about", "Presence Image", cancellationToken);
            if (!okPres) { SetError(errPres!); return RedirectToAdmin(); }

            var entity = existing ?? new AboutOverview();
            entity.SectionLabel = model.SectionLabel?.Trim();
            entity.SectionLabelAr = model.SectionLabelAr?.Trim();
            entity.Title = model.Title?.Trim();
            entity.TitleAr = model.TitleAr?.Trim();
            entity.Description = model.Description;
            entity.DescriptionAr = model.DescriptionAr;
            entity.ImagePath = imgPath;
            entity.ImageAltText = CleanAlt(model.ImageAltText);
            entity.PresenceTitle = model.PresenceTitle?.Trim();
            entity.PresenceTitleAr = model.PresenceTitleAr?.Trim();
            entity.PresenceDescription = model.PresenceDescription;
            entity.PresenceDescriptionAr = model.PresenceDescriptionAr;
            entity.PresenceImagePath = presPath;
            entity.PresenceImageAltText = CleanAlt(model.PresenceImageAltText);
            entity.IsActive = model.IsActive;

            await _aboutService.SaveOverviewAsync(entity, cancellationToken);
            SetSuccess("Company Overview settings saved successfully.");
            return RedirectToAdmin();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SaveRegionalTitle(string? regionalSectionTitle, string? regionalSectionTitleAr, CancellationToken cancellationToken)
        {
            var entity = await _aboutService.GetOverviewAsync(cancellationToken) ?? new AboutOverview();
            entity.RegionalSectionTitle = regionalSectionTitle?.Trim();
            entity.RegionalSectionTitleAr = regionalSectionTitleAr?.Trim();

            await _aboutService.SaveOverviewAsync(entity, cancellationToken);
            SetSuccess("Regional Presence section title saved successfully.");
            return RedirectToAdmin();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SaveVisionMission(VisionMissionFormModel model, CancellationToken cancellationToken)
        {
            var existing = await _aboutService.GetVisionMissionAsync(cancellationToken);

            var (okVis, visPath, errVis) = await ProcessUploadedImageAsync(
                _storage, model.VisionImageFile, existing?.VisionImagePath ?? model.VisionImagePath, model.RemoveVisionImage, "about", "Vision Image", cancellationToken);
            if (!okVis) { SetError(errVis!); return RedirectToAdmin(nameof(VisionMission)); }

            var (okMis, misPath, errMis) = await ProcessUploadedImageAsync(
                _storage, model.MissionImageFile, existing?.MissionImagePath ?? model.MissionImagePath, model.RemoveMissionImage, "about", "Mission Image", cancellationToken);
            if (!okMis) { SetError(errMis!); return RedirectToAdmin(nameof(VisionMission)); }

            var (okVal, valPath, errVal) = await ProcessUploadedImageAsync(
                _storage, model.ValuesImageFile, existing?.ValuesImagePath ?? model.ValuesImagePath, model.RemoveValuesImage, "about", "Values Image", cancellationToken);
            if (!okVal) { SetError(errVal!); return RedirectToAdmin(nameof(VisionMission)); }

            var entity = existing ?? new VisionMissionSetting();
            entity.VisionTitle = model.VisionTitle?.Trim();
            entity.VisionTitleAr = model.VisionTitleAr?.Trim();
            entity.VisionDescription = model.VisionDescription;
            entity.VisionDescriptionAr = model.VisionDescriptionAr;
            entity.VisionImagePath = visPath;
            entity.VisionImageAltText = CleanAlt(model.VisionImageAltText);
            entity.MissionTitle = model.MissionTitle?.Trim();
            entity.MissionTitleAr = model.MissionTitleAr?.Trim();
            entity.MissionDescription = model.MissionDescription;
            entity.MissionDescriptionAr = model.MissionDescriptionAr;
            entity.MissionImagePath = misPath;
            entity.MissionImageAltText = CleanAlt(model.MissionImageAltText);
            entity.ValuesTitle = model.ValuesTitle?.Trim();
            entity.ValuesTitleAr = model.ValuesTitleAr?.Trim();
            entity.ValuesImagePath = valPath;
            entity.ValuesImageAltText = CleanAlt(model.ValuesImageAltText);
            entity.IsActive = model.IsActive;

            await _aboutService.SaveVisionMissionAsync(entity, cancellationToken);
            SetSuccess("Vision, Mission & Values settings saved successfully.");
            return RedirectToAdmin(nameof(VisionMission));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SaveBoardIntro(string? boardIntroText, string? boardIntroTextAr, CancellationToken cancellationToken)
        {
            var entity = await _aboutService.GetVisionMissionAsync(cancellationToken) ?? new VisionMissionSetting();
            entity.BoardIntroText = boardIntroText;
            entity.BoardIntroTextAr = boardIntroTextAr;

            await _aboutService.SaveVisionMissionAsync(entity, cancellationToken);
            SetSuccess("Board of Directors intro saved successfully.");
            return RedirectToAdmin(nameof(BoardDirectors));
        }

        // Geographic Presence CRUD
        [HttpGet]
        public async Task<IActionResult> CreatePresence(CancellationToken cancellationToken)
        {
            var data = await _aboutService.GetAdminAsync(cancellationToken);
            return View(new AboutPresenceFormModel { DisplayOrder = data.PresenceItems.Count + 1, IsActive = true });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreatePresence(AboutPresenceFormModel model, CancellationToken cancellationToken)
        {
            if (!ModelState.IsValid) return View(model);

            var (ok, imgPath, err) = await ProcessUploadedImageAsync(_storage, model.ImageFile, null, false, "about", "Presence Image", cancellationToken);
            if (!ok) { ModelState.AddModelError(nameof(model.ImageFile), err!); return View(model); }

            await _aboutService.SavePresenceItemAsync(new AboutPresenceItem
            {
                Title = model.Title.Trim(),
                TitleAr = model.TitleAr?.Trim(),
                Description = model.Description?.Trim(),
                DescriptionAr = model.DescriptionAr?.Trim(),
                ImagePath = imgPath,
                ImageAltText = CleanAlt(model.ImageAltText),
                DisplayOrder = model.DisplayOrder,
                IsActive = model.IsActive
            }, cancellationToken);

            SetSuccess("Presence region added.");
            return RedirectToAdmin();
        }

        [HttpGet]
        public async Task<IActionResult> EditPresence(int id, CancellationToken cancellationToken)
        {
            var item = await _aboutService.GetPresenceItemByIdAsync(id, cancellationToken);
            if (item is null) return NotFound();

            return View(new AboutPresenceFormModel
            {
                Id = item.Id,
                Title = item.Title,
                TitleAr = item.TitleAr,
                Description = item.Description,
                DescriptionAr = item.DescriptionAr,
                ImagePath = item.ImagePath,
                ImageAltText = item.ImageAltText,
                DisplayOrder = item.DisplayOrder,
                IsActive = item.IsActive
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditPresence(int id, AboutPresenceFormModel model, CancellationToken cancellationToken)
        {
            if (id != model.Id) return BadRequest();
            var item = await _aboutService.GetPresenceItemByIdAsync(id, cancellationToken);
            if (item is null) return NotFound();

            if (!ModelState.IsValid) { model.ImagePath = item.ImagePath; return View(model); }

            var (ok, imgPath, err) = await ProcessUploadedImageAsync(_storage, model.ImageFile, item.ImagePath, model.RemoveImage, "about", "Presence Image", cancellationToken);
            if (!ok) { ModelState.AddModelError(nameof(model.ImageFile), err!); model.ImagePath = item.ImagePath; return View(model); }

            item.Title = model.Title.Trim();
            item.TitleAr = model.TitleAr?.Trim();
            item.Description = model.Description?.Trim();
            item.DescriptionAr = model.DescriptionAr?.Trim();
            item.ImagePath = imgPath;
            item.ImageAltText = CleanAlt(model.ImageAltText);
            item.DisplayOrder = model.DisplayOrder;
            item.IsActive = model.IsActive;

            await _aboutService.SavePresenceItemAsync(item, cancellationToken);
            SetSuccess("Presence region updated.");
            return RedirectToAdmin();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeletePresence(int id, CancellationToken cancellationToken)
        {
            var deleted = await _aboutService.DeletePresenceItemAsync(id, cancellationToken);
            if (deleted is not null) _storage.DeleteFile(deleted.ImagePath);
            SetSuccess("Presence region deleted.");
            return RedirectToAdmin();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdatePresenceOrders([FromBody] List<int> orderedIds, CancellationToken cancellationToken)
        {
            await _aboutService.UpdatePresenceOrdersAsync(orderedIds, cancellationToken);
            return Ok();
        }

        // Core Values CRUD
        [HttpGet]
        public async Task<IActionResult> CreateCoreValue(CancellationToken cancellationToken)
        {
            var data = await _aboutService.GetAdminAsync(cancellationToken);
            return View(new CoreValueFormModel { DisplayOrder = data.CoreValues.Count + 1, IsActive = true });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateCoreValue(CoreValueFormModel model, CancellationToken cancellationToken)
        {
            if (!ModelState.IsValid) return View(model);

            await _aboutService.SaveCoreValueAsync(new CoreValueItem
            {
                Title = model.Title.Trim(),
                TitleAr = model.TitleAr?.Trim(),
                Description = model.Description?.Trim(),
                DescriptionAr = model.DescriptionAr?.Trim(),
                DisplayOrder = model.DisplayOrder,
                IsActive = model.IsActive
            }, cancellationToken);

            SetSuccess("Core value created.");
            return RedirectToAdmin(nameof(VisionMission));
        }

        [HttpGet]
        public async Task<IActionResult> EditCoreValue(int id, CancellationToken cancellationToken)
        {
            var item = await _aboutService.GetCoreValueByIdAsync(id, cancellationToken);
            if (item is null) return NotFound();

            return View(new CoreValueFormModel
            {
                Id = item.Id,
                Title = item.Title,
                TitleAr = item.TitleAr,
                Description = item.Description,
                DescriptionAr = item.DescriptionAr,
                DisplayOrder = item.DisplayOrder,
                IsActive = item.IsActive
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditCoreValue(int id, CoreValueFormModel model, CancellationToken cancellationToken)
        {
            if (id != model.Id) return BadRequest();
            if (!ModelState.IsValid) return View(model);

            var item = await _aboutService.GetCoreValueByIdAsync(id, cancellationToken);
            if (item is null) return NotFound();

            item.Title = model.Title.Trim();
            item.TitleAr = model.TitleAr?.Trim();
            item.Description = model.Description?.Trim();
            item.DescriptionAr = model.DescriptionAr?.Trim();
            item.DisplayOrder = model.DisplayOrder;
            item.IsActive = model.IsActive;

            await _aboutService.SaveCoreValueAsync(item, cancellationToken);
            SetSuccess("Core value updated.");
            return RedirectToAdmin(nameof(VisionMission));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteCoreValue(int id, CancellationToken cancellationToken)
        {
            await _aboutService.DeleteCoreValueAsync(id, cancellationToken);
            SetSuccess("Core value deleted.");
            return RedirectToAdmin(nameof(VisionMission));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateCoreValueOrders([FromBody] List<int> orderedIds, CancellationToken cancellationToken)
        {
            await _aboutService.UpdateCoreValueOrdersAsync(orderedIds, cancellationToken);
            return Ok();
        }

        // Board of Directors CRUD
        [HttpGet]
        public async Task<IActionResult> CreateBoardMember(CancellationToken cancellationToken)
        {
            var data = await _aboutService.GetAdminAsync(cancellationToken);
            return View(new BoardMemberFormModel { DisplayOrder = data.BoardMembers.Count + 1, IsActive = true });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateBoardMember(BoardMemberFormModel model, CancellationToken cancellationToken)
        {
            if (!ModelState.IsValid) return View(model);

            var (ok, photoPath, err) = await ProcessUploadedImageAsync(
                _storage, model.ImageFile, null, false, "board", "Member Photo", cancellationToken);
            if (!ok) { ModelState.AddModelError(nameof(model.ImageFile), err!); return View(model); }

            await _aboutService.SaveBoardMemberAsync(new BoardMember
            {
                Name = model.Name.Trim(),
                NameAr = model.NameAr?.Trim(),
                RoleTitle = model.RoleTitle?.Trim(),
                RoleTitleAr = model.RoleTitleAr?.Trim(),
                ImagePath = photoPath,
                ImageAltText = CleanAlt(model.ImageAltText),
                FacebookUrl = model.FacebookUrl?.Trim(),
                InstagramUrl = model.InstagramUrl?.Trim(),
                LinkedInUrl = model.LinkedInUrl?.Trim(),
                DisplayOrder = model.DisplayOrder,
                IsActive = model.IsActive
            }, cancellationToken);

            SetSuccess("Board member added.");
            return RedirectToAdmin(nameof(BoardDirectors));
        }

        [HttpGet]
        public async Task<IActionResult> EditBoardMember(int id, CancellationToken cancellationToken)
        {
            var item = await _aboutService.GetBoardMemberByIdAsync(id, cancellationToken);
            if (item is null) return NotFound();

            return View(new BoardMemberFormModel
            {
                Id = item.Id,
                Name = item.Name,
                NameAr = item.NameAr,
                RoleTitle = item.RoleTitle,
                RoleTitleAr = item.RoleTitleAr,
                ImagePath = item.ImagePath,
                ImageAltText = item.ImageAltText,
                FacebookUrl = item.FacebookUrl,
                InstagramUrl = item.InstagramUrl,
                LinkedInUrl = item.LinkedInUrl,
                DisplayOrder = item.DisplayOrder,
                IsActive = item.IsActive
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditBoardMember(int id, BoardMemberFormModel model, CancellationToken cancellationToken)
        {
            if (id != model.Id) return BadRequest();
            var item = await _aboutService.GetBoardMemberByIdAsync(id, cancellationToken);
            if (item is null) return NotFound();

            if (!ModelState.IsValid) { model.ImagePath = item.ImagePath; return View(model); }

            var (ok, photoPath, err) = await ProcessUploadedImageAsync(
                _storage, model.ImageFile, item.ImagePath, model.RemoveImage, "board", "Member Photo", cancellationToken);
            if (!ok) { ModelState.AddModelError(nameof(model.ImageFile), err!); model.ImagePath = item.ImagePath; return View(model); }

            item.Name = model.Name.Trim();
            item.NameAr = model.NameAr?.Trim();
            item.RoleTitle = model.RoleTitle?.Trim();
            item.RoleTitleAr = model.RoleTitleAr?.Trim();
            item.ImagePath = photoPath;
            item.ImageAltText = CleanAlt(model.ImageAltText);
            item.FacebookUrl = model.FacebookUrl?.Trim();
            item.InstagramUrl = model.InstagramUrl?.Trim();
            item.LinkedInUrl = model.LinkedInUrl?.Trim();
            item.DisplayOrder = model.DisplayOrder;
            item.IsActive = model.IsActive;

            await _aboutService.SaveBoardMemberAsync(item, cancellationToken);
            SetSuccess("Board member updated.");
            return RedirectToAdmin(nameof(BoardDirectors));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteBoardMember(int id, CancellationToken cancellationToken)
        {
            var deleted = await _aboutService.DeleteBoardMemberAsync(id, cancellationToken);
            if (deleted is not null) _storage.DeleteFile(deleted.ImagePath);
            SetSuccess("Board member deleted.");
            return RedirectToAdmin(nameof(BoardDirectors));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateBoardMemberOrders([FromBody] List<int> orderedIds, CancellationToken cancellationToken)
        {
            await _aboutService.UpdateBoardMemberOrdersAsync(orderedIds, cancellationToken);
            return Ok();
        }
    }
}
