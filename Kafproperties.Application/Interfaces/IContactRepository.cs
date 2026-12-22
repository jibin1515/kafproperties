using Kafproperties.Domain.Entities;

namespace Kafproperties.Application.Interfaces
{
    public interface IContactRepository : ICmsRepository
    {
        Task<List<ContactInquiry>> GetInquiriesNewestFirstAsync(CancellationToken cancellationToken = default);
        Task MarkInquiryReadAsync(int id, CancellationToken cancellationToken = default);
        Task<int> DeleteAllInquiriesAsync(CancellationToken cancellationToken = default);
    }
}
