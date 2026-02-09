using PIM.Api.Models;

namespace PIM.Api.Interfaces
{
    public interface ICategoryRepository
    {

        Task<IEnumerable<Category>> GetAllAsync();
        Task<Category?> GetByIdAsync(int id);
        Task<int> CreateAsync(Category c);
        Task<bool> UpdateAsync(Category c);
        Task<bool> DeleteAsync(int id);

    }
}
