using PIM.Api.Models;

namespace PIM.Api.Interfaces
{
    public interface IAttribuiteRepository
    {

        Task<IEnumerable<Attributes>> GetAllAsync();
        Task<Attributes?> GetByIdAsync(int id);
        Task<int> CreateAsync(Attributes a);
        Task<bool> UpdateAsync(Attributes a);
        Task<bool> DeleteAsync(int id);

    }
}
