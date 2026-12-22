using Kafproperties.Application.Interfaces;
using Kafproperties.Domain.Entities;

namespace Kafproperties.Application.Services
{
    public class SmtpSettingService : ISmtpSettingService
    {
        private readonly ICmsRepository _repository;

        public SmtpSettingService(ICmsRepository repository)
        {
            _repository = repository;
        }

        public async Task<SmtpSetting?> GetByPurposeAsync(string purposeKey, CancellationToken cancellationToken = default)
        {
            var items = await _repository.GetListAsync<SmtpSetting>(activeOnly: false, cancellationToken);
            return items.FirstOrDefault(x => string.Equals(x.PurposeKey, purposeKey, StringComparison.OrdinalIgnoreCase));
        }

        public async Task<SmtpSetting> SaveByPurposeAsync(SmtpSetting entity, CancellationToken cancellationToken = default)
        {
            var existing = await GetByPurposeAsync(entity.PurposeKey, cancellationToken);
            if (existing is not null)
            {
                entity.Id = existing.Id;
                if (string.IsNullOrWhiteSpace(entity.Password))
                {
                    entity.Password = existing.Password;
                }
            }

            return await _repository.SaveEntityAsync(entity, cancellationToken);
        }
    }
}
