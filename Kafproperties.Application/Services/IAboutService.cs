using Kafproperties.Application.DTOs;
using Kafproperties.Domain.Entities;

namespace Kafproperties.Application.Services
{
    public interface IAboutService
    {
        Task<AboutAdminDto> GetAdminAsync(CancellationToken cancellationToken = default);
        Task<AboutPublicPageDto> GetPublicOverviewAsync(bool isArabic, CancellationToken cancellationToken = default);
        Task<VisionMissionPublicPageDto> GetPublicVisionMissionAsync(bool isArabic, CancellationToken cancellationToken = default);
        Task<BoardDirectorsPublicPageDto> GetPublicBoardDirectorsAsync(bool isArabic, CancellationToken cancellationToken = default);
        Task<AboutOverview?> GetOverviewAsync(CancellationToken cancellationToken = default);
        Task SaveOverviewAsync(AboutOverview entity, CancellationToken cancellationToken = default);
        Task<VisionMissionSetting?> GetVisionMissionAsync(CancellationToken cancellationToken = default);
        Task SaveVisionMissionAsync(VisionMissionSetting entity, CancellationToken cancellationToken = default);

        Task<AboutPresenceItem?> GetPresenceItemByIdAsync(int id, CancellationToken cancellationToken = default);
        Task<AboutPresenceItem> SavePresenceItemAsync(AboutPresenceItem item, CancellationToken cancellationToken = default);
        Task<AboutPresenceItem?> DeletePresenceItemAsync(int id, CancellationToken cancellationToken = default);
        Task UpdatePresenceOrdersAsync(List<int> orderedIds, CancellationToken cancellationToken = default);

        Task<CoreValueItem?> GetCoreValueByIdAsync(int id, CancellationToken cancellationToken = default);
        Task<CoreValueItem> SaveCoreValueAsync(CoreValueItem item, CancellationToken cancellationToken = default);
        Task<CoreValueItem?> DeleteCoreValueAsync(int id, CancellationToken cancellationToken = default);
        Task UpdateCoreValueOrdersAsync(List<int> orderedIds, CancellationToken cancellationToken = default);

        Task<BoardMember?> GetBoardMemberByIdAsync(int id, CancellationToken cancellationToken = default);
        Task<BoardMember> SaveBoardMemberAsync(BoardMember member, CancellationToken cancellationToken = default);
        Task<BoardMember?> DeleteBoardMemberAsync(int id, CancellationToken cancellationToken = default);
        Task UpdateBoardMemberOrdersAsync(List<int> orderedIds, CancellationToken cancellationToken = default);
    }
}
