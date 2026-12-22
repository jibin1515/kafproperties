using Kafproperties.Application.Common;
using Kafproperties.Application.Services;
using Kafproperties.Domain.Entities;
using Kafproperties.Web.Areas.Admin.Models;
using Microsoft.AspNetCore.Mvc;

namespace Kafproperties.Web.Areas.Admin.Controllers
{
    public class SmtpSettingsController : AdminControllerBase
    {
        private readonly ISmtpSettingService _smtpService;

        public SmtpSettingsController(ISmtpSettingService smtpService)
        {
            _smtpService = smtpService;
        }

        [HttpGet]
        public async Task<IActionResult> Index(CancellationToken cancellationToken)
        {
            var entity = await _smtpService.GetByPurposeAsync(SmtpPurposes.ContactUs, cancellationToken);
            var model = new SmtpSettingFormModel
            {
                PurposeKey = SmtpPurposes.ContactUs,
                SmtpHost = entity?.SmtpHost ?? string.Empty,
                Port = entity?.Port is > 0 ? entity.Port : 587,
                Username = entity?.Username ?? string.Empty,
                HasSavedPassword = !string.IsNullOrWhiteSpace(entity?.Password),
                FromName = entity?.FromName,
                FromEmail = entity?.FromEmail,
                NotificationRecipients = entity?.NotificationRecipients,
                EnableSsl = entity?.EnableSsl ?? true,
                IsActive = entity?.IsActive ?? false
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(SmtpSettingFormModel model, CancellationToken cancellationToken)
        {
            var existing = await _smtpService.GetByPurposeAsync(SmtpPurposes.ContactUs, cancellationToken);
            model.HasSavedPassword = !string.IsNullOrWhiteSpace(existing?.Password);

            if (!model.HasSavedPassword && string.IsNullOrWhiteSpace(model.Password))
            {
                ModelState.AddModelError(nameof(model.Password), "SMTP Password / App Password is required on initial setup.");
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var entity = new SmtpSetting
            {
                PurposeKey = SmtpPurposes.ContactUs,
                SmtpHost = model.SmtpHost.Trim(),
                Port = model.Port,
                Username = model.Username.Trim(),
                Password = string.IsNullOrWhiteSpace(model.Password) ? (existing?.Password ?? string.Empty) : model.Password.Trim(),
                FromName = string.IsNullOrWhiteSpace(model.FromName) ? null : model.FromName.Trim(),
                FromEmail = string.IsNullOrWhiteSpace(model.FromEmail) ? null : model.FromEmail.Trim(),
                NotificationRecipients = string.IsNullOrWhiteSpace(model.NotificationRecipients) ? null : model.NotificationRecipients.Trim(),
                EnableSsl = model.EnableSsl,
                IsActive = model.IsActive
            };

            await _smtpService.SaveByPurposeAsync(entity, cancellationToken);
            SetSuccess("SMTP email settings saved successfully.");
            return RedirectToAdmin();
        }
    }
}
