using Kafproperties.Application.DTOs;
using Kafproperties.Domain.Entities;

namespace Kafproperties.Application.Services
{
    public interface IContactService
    {
        Task<ContactAdminIndexDto> GetAdminIndexAsync(CancellationToken cancellationToken = default);
        Task<ContactPublicPageDto> GetPublicPageAsync(bool isArabic, CancellationToken cancellationToken = default);
        Task<ContactSetting?> GetSiteSettingsAsync(CancellationToken cancellationToken = default);
        Task<ContactSetting> SaveSettingsAsync(ContactSetting settings, CancellationToken cancellationToken = default);

        Task<ContactInquiry?> GetInquiryByIdAsync(int id, CancellationToken cancellationToken = default);
        Task<ContactInquiry> SubmitInquiryAsync(ContactInquiry inquiry, CancellationToken cancellationToken = default);
        Task MarkInquiryReadAsync(int id, CancellationToken cancellationToken = default);
        Task<ContactInquiry?> DeleteInquiryAsync(int id, CancellationToken cancellationToken = default);
        Task<int> DeleteAllInquiriesAsync(CancellationToken cancellationToken = default);

        Task<List<SocialMediaLink>> GetActiveSocialLinksAsync(CancellationToken cancellationToken = default);
        Task<SocialMediaLink?> GetSocialLinkByIdAsync(int id, CancellationToken cancellationToken = default);
        Task<SocialMediaLink> SaveSocialLinkAsync(SocialMediaLink link, CancellationToken cancellationToken = default);
        Task<SocialMediaLink?> DeleteSocialLinkAsync(int id, CancellationToken cancellationToken = default);
        Task UpdateSocialLinkOrdersAsync(List<int> orderedIds, CancellationToken cancellationToken = default);

        Task<ContactSubject?> GetSubjectByIdAsync(int id, CancellationToken cancellationToken = default);
        Task<ContactSubject> SaveSubjectAsync(ContactSubject subject, CancellationToken cancellationToken = default);
        Task<ContactSubject?> DeleteSubjectAsync(int id, CancellationToken cancellationToken = default);
        Task UpdateSubjectOrdersAsync(List<int> orderedIds, CancellationToken cancellationToken = default);
    }
}
