using System.Diagnostics;
using System.Net.Mail;
using System.Text.RegularExpressions;
using Kafproperties.Application.Common;
using Kafproperties.Application.Interfaces;
using Kafproperties.Application.Services;
using Kafproperties.Domain.Entities;
using Kafproperties.Web.Analytics;
using Kafproperties.Web.Helpers;
using Kafproperties.Web.Models;
using Microsoft.AspNetCore.Mvc;

namespace Kafproperties.Web.Controllers
{
    public class HomeController : Controller
    {
        private readonly IHomepageService _homepageService;
        private readonly IPageSettingService _pageSettingService;
        private readonly IContactService _contactService;
        private readonly IEmailNotificationService _emailService;
        private readonly AnalyticsIngestService _analytics;
        private readonly RecaptchaService _recaptcha;
        private readonly ILogger<HomeController> _logger;

        public HomeController(
            IHomepageService homepageService,
            IPageSettingService pageSettingService,
            IContactService contactService,
            IEmailNotificationService emailService,
            AnalyticsIngestService analytics,
            RecaptchaService recaptcha,
            ILogger<HomeController> logger)
        {
            _homepageService = homepageService;
            _pageSettingService = pageSettingService;
            _contactService = contactService;
            _emailService = emailService;
            _analytics = analytics;
            _recaptcha = recaptcha;
            _logger = logger;
        }

        [HttpGet("/")]
        [HttpGet("/en")]
        public Task<IActionResult> Index(CancellationToken cancellationToken) =>
            RenderHomepageAsync(isArabic: false, cancellationToken);

        [HttpGet("/ar")]
        public Task<IActionResult> IndexAr(CancellationToken cancellationToken) =>
            RenderHomepageAsync(isArabic: true, cancellationToken);

        private async Task<IActionResult> RenderHomepageAsync(bool isArabic, CancellationToken cancellationToken)
        {
            var dto = await _homepageService.GetPublicHomepageAsync(isArabic, cancellationToken);
            var homePageSetting = await _pageSettingService.GetBySlugAsync(StandardPages.HomeSlug, activeOnly: true, cancellationToken);
            var stdHome = StandardPages.FindBySlug(StandardPages.HomeSlug)!;

            ViewData["IsArabic"] = isArabic;
            ViewData["RecaptchaSiteKey"] = _recaptcha.SiteKey;
            ViewData["CurrentPath"] = isArabic ? "/ar" : "/";
            ViewData["AlternatePath"] = isArabic ? "/" : "/ar";
            ViewData["SeoTitle"] = isArabic
                ? (homePageSetting?.MetaTitleAr ?? stdHome.DefaultSeoTitleAr)
                : (homePageSetting?.MetaTitle ?? stdHome.DefaultSeoTitle);
            ViewData["SeoDescription"] = isArabic
                ? (homePageSetting?.MetaDescriptionAr ?? stdHome.DefaultSeoDescriptionAr)
                : (homePageSetting?.MetaDescription ?? stdHome.DefaultSeoDescription);

            return View("Index", dto);
        }

        [HttpPost("/home/feedback")]
        [HttpPost("/ar/home/feedback")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SubmitFeedback(
            [FromForm] string? name,
            [FromForm] string? email,
            [FromForm] string? phone,
            [FromForm] string? message,
            [FromForm] bool isArabic = false,
            CancellationToken cancellationToken = default)
        {
            var isAjax = string.Equals(Request.Headers["X-Requested-With"], "XMLHttpRequest", StringComparison.OrdinalIgnoreCase)
                || Request.Headers.Accept.ToString().Contains("application/json", StringComparison.OrdinalIgnoreCase);

            name = (name ?? string.Empty).Trim();
            email = (email ?? string.Empty).Trim();
            phone = string.IsNullOrWhiteSpace(phone) ? null : phone.Trim();
            message = string.IsNullOrWhiteSpace(message) ? null : message.Trim();

            string? errMsg = null;
            if (name.Length < 2)
            {
                errMsg = isArabic
                    ? "يرجى إدخال اسمك الكامل (حرفين على الأقل)."
                    : "Please enter your full name (at least 2 characters).";
            }
            else if (!MailAddress.TryCreate(email, out _))
            {
                errMsg = isArabic
                    ? "يرجى إدخال بريد إلكتروني صحيح."
                    : "Please enter a valid email address.";
            }
            else if (!string.IsNullOrEmpty(phone) && !Regex.IsMatch(phone, @"^[+\d\s\-()]{7,20}$"))
            {
                errMsg = isArabic
                    ? "يرجى إدخال رقم هاتف صحيح."
                    : "Please enter a valid phone number.";
            }
            else if (string.IsNullOrWhiteSpace(message) || message.Length < 10)
            {
                errMsg = isArabic
                    ? "يرجى كتابة رسالة لا تقل عن 10 أحرف."
                    : "Please enter a message of at least 10 characters.";
            }

            if (errMsg is not null)
            {
                if (isAjax) return BadRequest(new { ok = false, message = errMsg });
                TempData["FeedbackError"] = errMsg;
                return Redirect(isArabic ? "/ar#contact" : "/#contact");
            }

            var recaptchaToken = Request.Form["g-recaptcha-response"].ToString();
            var remoteIp = HttpContext.Connection.RemoteIpAddress?.ToString();
            if (!await _recaptcha.VerifyAsync(recaptchaToken, remoteIp, cancellationToken))
            {
                var captchaErr = isArabic
                    ? "يرجى التحقق من مربع reCAPTCHA قبل إرسال الرسالة."
                    : "Please complete the reCAPTCHA checkbox before sending your message.";
                if (isAjax) return BadRequest(new { ok = false, message = captchaErr });
                TempData["FeedbackError"] = captchaErr;
                return Redirect(isArabic ? "/ar#contact" : "/#contact");
            }

            var inquiry = await _contactService.SubmitInquiryAsync(new ContactInquiry
            {
                Name = name,
                Email = email,
                PhoneNumber = phone,
                Subject = isArabic ? "ملاحظات الصفحة الرئيسية" : "Homepage Feedback",
                Message = message!,
                IsArabic = isArabic,
                CreatedDate = DateTime.UtcNow
            }, cancellationToken);

            _analytics.TrackLead(HttpContext, "contact", inquiry.Id);

            try
            {
                var settings = await _contactService.GetSiteSettingsAsync(cancellationToken);
                await _emailService.SendContactInquiryAlertAsync(inquiry, settings?.Email1, cancellationToken);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Non-fatal failure dispatching inquiry email alert for inquiry {InquiryId}.", inquiry.Id);
            }

            var okMsg = isArabic
                ? "تم إرسال رسالتك بنجاح. سنتواصل معك قريباً."
                : "Your message has been sent successfully. We'll be in touch soon!";
            if (isAjax) return Json(new { ok = true, message = okMsg });

            TempData["FeedbackSuccess"] = okMsg;
            return Redirect(isArabic ? "/ar#contact" : "/#contact");
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
