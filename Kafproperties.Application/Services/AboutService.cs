using Kafproperties.Application.DTOs;
using Kafproperties.Application.Interfaces;
using Kafproperties.Domain.Entities;

namespace Kafproperties.Application.Services
{
    public class AboutService : IAboutService
    {
        private readonly ICmsRepository _repository;

        public AboutService(ICmsRepository repository)
        {
            _repository = repository;
        }

        public async Task<AboutAdminDto> GetAdminAsync(CancellationToken cancellationToken = default) =>
            new()
            {
                Overview = await _repository.GetSingleAsync<AboutOverview>(cancellationToken),
                PresenceItems = await _repository.GetOrderedListAsync<AboutPresenceItem>(activeOnly: false, cancellationToken),
                VisionMission = await _repository.GetSingleAsync<VisionMissionSetting>(cancellationToken),
                CoreValues = await _repository.GetOrderedListAsync<CoreValueItem>(activeOnly: false, cancellationToken),
                BoardMembers = await _repository.GetOrderedListAsync<BoardMember>(activeOnly: false, cancellationToken),
                AboutPageSetting = await _repository.GetPageBySlugAsync("about", activeOnly: false, cancellationToken)
            };

        public async Task<AboutPublicPageDto> GetPublicOverviewAsync(bool isArabic, CancellationToken cancellationToken = default) =>
            new()
            {
                IsArabic = isArabic,
                PageBanner = await _repository.GetPageBySlugAsync("about", activeOnly: true, cancellationToken),
                Overview = await _repository.GetSingleAsync<AboutOverview>(cancellationToken),
                PresenceItems = await _repository.GetOrderedListAsync<AboutPresenceItem>(activeOnly: true, cancellationToken)
            };

        public async Task<VisionMissionPublicPageDto> GetPublicVisionMissionAsync(bool isArabic, CancellationToken cancellationToken = default) =>
            new()
            {
                IsArabic = isArabic,
                PageBanner = await _repository.GetPageBySlugAsync("vision-mission", activeOnly: true, cancellationToken),
                Settings = await _repository.GetSingleAsync<VisionMissionSetting>(cancellationToken),
                CoreValues = await _repository.GetOrderedListAsync<CoreValueItem>(activeOnly: true, cancellationToken)
            };

        public async Task<BoardDirectorsPublicPageDto> GetPublicBoardDirectorsAsync(bool isArabic, CancellationToken cancellationToken = default) =>
            new()
            {
                IsArabic = isArabic,
                PageBanner = await _repository.GetPageBySlugAsync("board-directors", activeOnly: true, cancellationToken),
                Settings = await _repository.GetSingleAsync<VisionMissionSetting>(cancellationToken),
                Members = await _repository.GetOrderedListAsync<BoardMember>(activeOnly: true, cancellationToken)
            };

        public Task<AboutOverview?> GetOverviewAsync(CancellationToken cancellationToken = default) =>
            _repository.GetSingleAsync<AboutOverview>(cancellationToken);

        public Task SaveOverviewAsync(AboutOverview entity, CancellationToken cancellationToken = default) =>
            _repository.UpsertSingleAsync(entity, cancellationToken);

        public Task<VisionMissionSetting?> GetVisionMissionAsync(CancellationToken cancellationToken = default) =>
            _repository.GetSingleAsync<VisionMissionSetting>(cancellationToken);

        public Task SaveVisionMissionAsync(VisionMissionSetting entity, CancellationToken cancellationToken = default) =>
            _repository.UpsertSingleAsync(entity, cancellationToken);

        public Task<AboutPresenceItem?> GetPresenceItemByIdAsync(int id, CancellationToken cancellationToken = default) =>
            _repository.GetByIdAsync<AboutPresenceItem>(id, cancellationToken);

        public Task<AboutPresenceItem> SavePresenceItemAsync(AboutPresenceItem item, CancellationToken cancellationToken = default) =>
            _repository.SaveOrderedAsync(item, cancellationToken);

        public Task<AboutPresenceItem?> DeletePresenceItemAsync(int id, CancellationToken cancellationToken = default) =>
            _repository.DeleteWithOrderShiftAsync<AboutPresenceItem>(id, cancellationToken);

        public Task UpdatePresenceOrdersAsync(List<int> orderedIds, CancellationToken cancellationToken = default) =>
            _repository.UpdateDisplayOrdersAsync<AboutPresenceItem>(orderedIds, cancellationToken);

        public Task<CoreValueItem?> GetCoreValueByIdAsync(int id, CancellationToken cancellationToken = default) =>
            _repository.GetByIdAsync<CoreValueItem>(id, cancellationToken);

        public Task<CoreValueItem> SaveCoreValueAsync(CoreValueItem item, CancellationToken cancellationToken = default) =>
            _repository.SaveOrderedAsync(item, cancellationToken);

        public Task<CoreValueItem?> DeleteCoreValueAsync(int id, CancellationToken cancellationToken = default) =>
            _repository.DeleteWithOrderShiftAsync<CoreValueItem>(id, cancellationToken);

        public Task UpdateCoreValueOrdersAsync(List<int> orderedIds, CancellationToken cancellationToken = default) =>
            _repository.UpdateDisplayOrdersAsync<CoreValueItem>(orderedIds, cancellationToken);

        public Task<BoardMember?> GetBoardMemberByIdAsync(int id, CancellationToken cancellationToken = default) =>
            _repository.GetByIdAsync<BoardMember>(id, cancellationToken);

        public Task<BoardMember> SaveBoardMemberAsync(BoardMember member, CancellationToken cancellationToken = default) =>
            _repository.SaveOrderedAsync(member, cancellationToken);

        public Task<BoardMember?> DeleteBoardMemberAsync(int id, CancellationToken cancellationToken = default) =>
            _repository.DeleteWithOrderShiftAsync<BoardMember>(id, cancellationToken);

        public Task UpdateBoardMemberOrdersAsync(List<int> orderedIds, CancellationToken cancellationToken = default) =>
            _repository.UpdateDisplayOrdersAsync<BoardMember>(orderedIds, cancellationToken);
    }
}
