using PIM.Api.Models;

namespace PIM.Api.Interfaces
{
    public interface IDigitalAssetRepository
    {
        Task<IEnumerable<DigitalAsset>> GetAllAsync();
        Task<DigitalAsset?> GetByIdAsync(int id);
        Task<int> CreateAsync(DigitalAsset asset);
        Task<bool> UpdateAsync(DigitalAsset asset);
        Task<bool> DeleteAsync(int id);
    }
}
