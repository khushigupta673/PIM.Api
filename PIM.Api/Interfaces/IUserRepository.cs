using PIM.Api.Models;

namespace PIM.Api.Interfaces
{
    public interface IUserRepository
    {


        Task<User?> GetByEmailAsync(string email);
      

    }
}
