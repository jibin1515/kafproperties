using Kafproperties.Application.DTOs.Seo;

namespace Kafproperties.Application.Interfaces
{
    public interface ISeoAdminService
    {
        Task<List<SeoGroup>> LoadAllAsync();
        Task<List<SeoRow>> LoadAsync(string type);
        Task<SeoRow?> SaveAsync(SeoSaveRequest request);
    }
}
