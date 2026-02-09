using PIM.Api.Models;

namespace PIM.Api.Interfaces
{
    public interface IProductRepository
    {
        Task<IEnumerable<Product>> GetAllAsync();
        Task<Product?> GetByIdAsync(int id);
        Task<int> CreateAsync(Product p);
        Task<bool> UpdateAsync(Product p);
        Task<bool> DeleteAsync(int id);
    }
}
