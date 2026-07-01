using System.Security.Claims;
using Capstone.Models;

namespace Capstone1.Repositories
{
    public interface IUserRepository
    {
        Task<List<User>> GetAllUsersAsync();
        Task<User> GetUserByIdAsync(int id);
        Task AddUserAsync(User user);
        Task UpdateUserAsync(User user);
        Task DeleteUserAsync(User user);
        Task<bool> IsManagedByAsync(int userId, int staffId);
        Task<User> GetUserByUsernameAsync(string username);

        Task<User> GetUserByEmailAsync(string email);
    }
}
