using Kafproperties.Application.Interfaces;
using Kafproperties.Domain.Entities;
using Kafproperties.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Kafproperties.Infrastructure.Repositories
{
    public class ContactRepository : EfCmsRepository, IContactRepository
    {
        public ContactRepository(KafpropertiesDbContext context) : base(context)
        {
        }

        public Task<List<ContactInquiry>> GetInquiriesNewestFirstAsync(CancellationToken cancellationToken = default) =>
            Context.ContactInquiries
                .AsNoTracking()
                .OrderByDescending(i => i.CreatedDate)
                .ThenByDescending(i => i.Id)
                .ToListAsync(cancellationToken);

        public async Task MarkInquiryReadAsync(int id, CancellationToken cancellationToken = default)
        {
            var entity = await Context.ContactInquiries.FirstOrDefaultAsync(i => i.Id == id, cancellationToken);
            if (entity is null || entity.IsRead) return;
            entity.IsRead = true;
            await Context.SaveChangesAsync(cancellationToken);
        }

        public async Task<int> DeleteAllInquiriesAsync(CancellationToken cancellationToken = default)
        {
            return await Context.ContactInquiries.ExecuteDeleteAsync(cancellationToken);
        }
    }
}
