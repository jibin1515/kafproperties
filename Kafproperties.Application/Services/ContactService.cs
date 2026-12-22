using Kafproperties.Application.Common;
using Kafproperties.Application.DTOs;
using Kafproperties.Application.Interfaces;
using Kafproperties.Domain.Entities;

namespace Kafproperties.Application.Services
{
    public class ContactService : IContactService
    {
        private readonly IContactRepository _repository;
        private readonly IEmailNotificationService _emailNotificationService;

        public ContactService(IContactRepository repository, IEmailNotificationService emailNotificationService)
        {
            _repository = repository;
            _emailNotificationService = emailNotificationService;
        }

        public async Task<ContactAdminIndexDto> GetAdminIndexAsync(CancellationToken cancellationToken = default) =>
            new()
            {
                Settings = await _repository.GetSingleAsync<ContactSetting>(cancellationToken),
                ContactPageSetting = await _repository.GetPageBySlugAsync("contact", activeOnly: false, cancellationToken),
                Subjects = await _repository.GetOrderedListAsync<ContactSubject>(activeOnly: false, cancellationToken),
                SocialLinks = await _repository.GetOrderedListAsync<SocialMediaLink>(activeOnly: false, cancellationToken),
                Inquiries = await _repository.GetInquiriesNewestFirstAsync(cancellationToken)
            };

        public async Task<ContactPublicPageDto> GetPublicPageAsync(bool isArabic, CancellationToken cancellationToken = default) =>
            new()
            {
                IsArabic = isArabic,
                PageBanner = await _repository.GetPageBySlugAsync("contact", activeOnly: true, cancellationToken),
                Settings = await _repository.GetSingleAsync<ContactSetting>(cancellationToken),
                Subjects = await _repository.GetOrderedListAsync<ContactSubject>(activeOnly: true, cancellationToken)
            };

        public Task<ContactSetting?> GetSiteSettingsAsync(CancellationToken cancellationToken = default) =>
            _repository.GetSingleAsync<ContactSetting>(cancellationToken);

        public Task<ContactSetting> SaveSettingsAsync(ContactSetting settings, CancellationToken cancellationToken = default) =>
            _repository.UpsertSingleAsync(settings, cancellationToken);

        public Task<ContactInquiry?> GetInquiryByIdAsync(int id, CancellationToken cancellationToken = default) =>
            _repository.GetByIdAsync<ContactInquiry>(id, cancellationToken);

        public async Task<ContactInquiry> SubmitInquiryAsync(ContactInquiry inquiry, CancellationToken cancellationToken = default)
        {
            var saved = await _repository.SaveEntityAsync(inquiry, cancellationToken);
            var siteSettings = await _repository.GetSingleAsync<ContactSetting>(cancellationToken);
            await _emailNotificationService.SendContactInquiryAlertAsync(saved, siteSettings?.Email1, cancellationToken);
            return saved;
        }

        public Task MarkInquiryReadAsync(int id, CancellationToken cancellationToken = default) =>
            _repository.MarkInquiryReadAsync(id, cancellationToken);

        public Task<ContactInquiry?> DeleteInquiryAsync(int id, CancellationToken cancellationToken = default) =>
            _repository.DeleteEntityAsync<ContactInquiry>(id, cancellationToken);

        public Task<int> DeleteAllInquiriesAsync(CancellationToken cancellationToken = default) =>
            _repository.DeleteAllInquiriesAsync(cancellationToken);

        public Task<List<SocialMediaLink>> GetActiveSocialLinksAsync(CancellationToken cancellationToken = default) =>
            _repository.GetOrderedListAsync<SocialMediaLink>(activeOnly: true, cancellationToken);

        public Task<SocialMediaLink?> GetSocialLinkByIdAsync(int id, CancellationToken cancellationToken = default) =>
            _repository.GetByIdAsync<SocialMediaLink>(id, cancellationToken);

        public Task<SocialMediaLink> SaveSocialLinkAsync(SocialMediaLink link, CancellationToken cancellationToken = default)
        {
            link.Name = link.Name.Trim();
            link.Url = link.Url.Trim();
            link.IconClass = SocialIconResolver.ResolveIconClass(link.Name);
            return _repository.SaveOrderedAsync(link, cancellationToken);
        }

        public Task<SocialMediaLink?> DeleteSocialLinkAsync(int id, CancellationToken cancellationToken = default) =>
            _repository.DeleteWithOrderShiftAsync<SocialMediaLink>(id, cancellationToken);

        public Task UpdateSocialLinkOrdersAsync(List<int> orderedIds, CancellationToken cancellationToken = default) =>
            _repository.UpdateDisplayOrdersAsync<SocialMediaLink>(orderedIds, cancellationToken);

        public Task<ContactSubject?> GetSubjectByIdAsync(int id, CancellationToken cancellationToken = default) =>
            _repository.GetByIdAsync<ContactSubject>(id, cancellationToken);

        public Task<ContactSubject> SaveSubjectAsync(ContactSubject subject, CancellationToken cancellationToken = default)
        {
            subject.Title = subject.Title.Trim();
            subject.TitleAr = subject.TitleAr?.Trim();
            return _repository.SaveOrderedAsync(subject, cancellationToken);
        }

        public Task<ContactSubject?> DeleteSubjectAsync(int id, CancellationToken cancellationToken = default) =>
            _repository.DeleteWithOrderShiftAsync<ContactSubject>(id, cancellationToken);

        public Task UpdateSubjectOrdersAsync(List<int> orderedIds, CancellationToken cancellationToken = default) =>
            _repository.UpdateDisplayOrdersAsync<ContactSubject>(orderedIds, cancellationToken);
    }
}
