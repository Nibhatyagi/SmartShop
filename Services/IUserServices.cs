using SmartShop.API.Models;

namespace SmartShop.API.Services
{
    public interface IUserServices
    {
        Task<User?> getByIdAsync(int id);
        Task<List<User>> getAllUsers();
    }
}
