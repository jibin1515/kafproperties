using Kafproperties.Application.Common;
using Kafproperties.Application.Services;
using Kafproperties.Domain.Entities;
using Kafproperties.Web.Helpers;
using Microsoft.AspNetCore.Mvc;
using System.Net.Mail;
using System.Text.RegularExpressions;

namespace Kafproperties.Web.Controllers
{
    public class ContactController : Controller
    {
        private readonly IContactService _contactService;
        private readonly RecaptchaService _recaptcha;
        private readonly PageRouteResolver _routeResolver;

        public ContactController(IContactService contactService, RecaptchaService recaptcha, PageRouteResolver routeResolver)
        {
            _contactService = contactService;
            _recaptcha = recaptcha;
            _routeResolver = routeResolver;
        }

        [HttpGet("/contact")]
        public Task<IActionResult> Index(CancellationToken cancellationToken) =>
            RenderIndexAsync(isArabic: false, cancellationToken);

        [HttpGet("/ar/contact")]
        public Task<IActionResult> IndexAr(CancellationToken cancellationToken) =>
            RenderIndexAsync(isArabic: true, cancellationToken);

        [HttpPost("/contact/submit")]
        [ValidateAntiForgeryToken]
        public Task<IActionResult> Submit(string? name, string? phone, string? email, string? subject, string? comment, CancellationToken cancellationToken) =>
            HandleSubmitAsync(isArabic: false, name, phone, email, subject, comment, cancellationToken);

        [HttpPost("/ar/contact/submit")]
        [ValidateAntiForgeryToken]
        public Task<IActionResult> SubmitAr(string? name, string? phone, string? email, string? subject, string? comment, CancellationToken cancellationToken) =>
            HandleSubmitAsync(isArabic: true, name, phone, email, subject, comment, cancellationToken);

        private async Task<IActionResult> RenderIndexAsync(bool isArabic, CancellationToken cancellationToken)
        {
            var dto = await _contactService.GetPublicPageAsync(isArabic, cancellationToken);
            dto.PageBanner ??= await _routeResolver.GetPageBannerAsync("contact", cancellationToken);
            var std = StandardPages.FindBySlug("contact")!;
            var slug = await _routeResolver.GetSlugAsync("contact", cancellationToken);

            ViewBag.SocialLinks = await _contactService.GetActiveSocialLinksAsync(cancellationToken);
            ViewData["IsArabic"] = isArabic;
            ViewData["RecaptchaSiteKey"] = _recaptcha.SiteKey;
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

        private async Task<IActionResult> HandleSubmitAsync(
            bool isArabic,
            string? name,
            string? phone,
            string? email,
            string? subject,
            string? comment,
            CancellationToken cancellationToken)
        {
            var isAjax = string.Equals(Request.Headers["X-Requested-With"], "XMLHttpRequest", StringComparison.OrdinalIgnoreCase)
                || Request.Headers.Accept.ToString().Contains("application/json", StringComparison.OrdinalIgnoreCase);

            var targetUrl = isArabic ? "/ar/contact#contact" : "/contact#contact";
            var cleanName = name?.Trim() ?? string.Empty;
            var cleanPhone = phone?.Trim() ?? string.Empty;
            var cleanEmail = email?.Trim() ?? string.Empty;
            var cleanSubject = subject?.Trim() ?? string.Empty;
            var cleanMessage = comment?.Trim() ?? string.Empty;

            void PreserveForm()
            {
                TempData["ContactName"] = cleanName;
                TempData["ContactPhone"] = cleanPhone;
                TempData["ContactEmail"] = cleanEmail;
                TempData["ContactSubject"] = cleanSubject;
                TempData["ContactMessage"] = cleanMessage;
            }

            string? errMsg = null;
            if (cleanName.Length < 2)
            {
                errMsg = isArabic
                    ? "يرجى إدخال اسمك الكامل (حرفين على الأقل)."
                    : "Please enter your full name (at least 2 characters).";
            }
            else if (!MailAddress.TryCreate(cleanEmail, out _))
            {
                errMsg = isArabic
                    ? "يرجى إدخال بريد إلكتروني صحيح."
                    : "Please enter a valid email address.";
            }
            else if (!string.IsNullOrEmpty(cleanPhone) && !Regex.IsMatch(cleanPhone, @"^[+\d\s\-()]{7,20}$"))
            {
                errMsg = isArabic
                    ? "يرجى إدخال رقم هاتف صحيح."
                    : "Please enter a valid phone number.";
            }
            else if (cleanMessage.Length < 10)
            {
                errMsg = isArabic
                    ? "يرجى كتابة رسالة لا تقل عن 10 أحرف."
                    : "Please enter a message of at least 10 characters.";
            }

            if (errMsg is not null)
            {
                if (isAjax) return BadRequest(new { ok = false, message = errMsg });
                PreserveForm();
                TempData["ContactError"] = errMsg;
                return Redirect(targetUrl);
            }

            var recaptchaToken = Request.Form["g-recaptcha-response"].ToString();
            var remoteIp = HttpContext.Connection.RemoteIpAddress?.ToString();
            if (!await _recaptcha.VerifyAsync(recaptchaToken, remoteIp, cancellationToken))
            {
                var captchaErr = isArabic
                    ? "يرجى التحقق من مربع reCAPTCHA قبل إرسال الرسالة."
                    : "Please complete the reCAPTCHA checkbox before sending your message.";
                if (isAjax) return BadRequest(new { ok = false, message = captchaErr });
                PreserveForm();
                TempData["ContactError"] = captchaErr;
                return Redirect(targetUrl);
            }

            await _contactService.SubmitInquiryAsync(new ContactInquiry
            {
                Name = cleanName,
                Email = cleanEmail,
                PhoneNumber = string.IsNullOrEmpty(cleanPhone) ? null : cleanPhone,
                Subject = string.IsNullOrEmpty(cleanSubject) ? null : cleanSubject,
                Message = cleanMessage,
                IsArabic = isArabic,
                IsRead = false,
                IsActive = true
            }, cancellationToken);

            var okMsg = isArabic
                ? "تم إرسال رسالتك بنجاح. سنتواصل معك قريباً."
                : "Your message has been sent successfully. We'll be in touch soon!";

            if (isAjax) return Json(new { ok = true, message = okMsg });

            TempData["ContactSuccess"] = okMsg;
            return Redirect(targetUrl);
        }
    }
}
