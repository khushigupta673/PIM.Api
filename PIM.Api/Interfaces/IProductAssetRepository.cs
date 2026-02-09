using PIM.Api.Models;

namespace PIM.Api.Interfaces
{
    public interface IProductAssetRepository
    {
        Task<IEnumerable<ProductAsset>> GetByProductIdAsync(int productId);
        Task<ProductAsset?> GetAsync(int productId, int assetId);
        Task<bool> CreateAsync(ProductAsset pa);
        Task<bool> UpdateAsync(ProductAsset pa);
        Task<bool> DeleteAsync(int productId, int assetId);
    }
}
