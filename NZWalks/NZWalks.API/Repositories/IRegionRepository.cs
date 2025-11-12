using NZWalks.API.Models.Domain;

namespace NZWalks.API.Repositories
{
    public interface IRegionRepository
    {
        Task<List<Region>> GetAllAsync();
        Task<Region?> getRowByIdAsync(Guid id);
        Task<Region> CreateNewRegionAsync(Region region);
        Task<Region?> UpdateRegionAsync(Guid id,Region region);
        Task<Region?> DeleteRowAsync(Guid id);
    }
}
