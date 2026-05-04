using SmartShop.API.Models;

namespace SmartShop.API.Services
{
    public class FakeUserService:IUserServices
    {
        private readonly List<User> _users = new List<User>
    {
        new User { Id = 1, Name = "Nibha",  Email = "nibha@gmail.com" },
        new User { Id = 2, Name = "Ibha",   Email = "ibha@gmail.com"  },
        new User { Id = 3, Name = "Bha",    Email = "bha@gmail.com"   }
    };
        public async Task<User?> getByIdAsync(int userId)
        {
            await Task.Delay(50);
            return _users.FirstOrDefault(u => u.Id==userId);
        }
        public async Task<List<User>> getAllUsers()
        {
            await Task.Delay(50);
            return _users;
        }
    }
}
