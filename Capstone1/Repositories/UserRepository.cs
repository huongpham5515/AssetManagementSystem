using System.Security.Claims;
using Capstone.Models;
using Microsoft.EntityFrameworkCore;

namespace Capstone1.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly APIDbContext _dbContext;


        public UserRepository(APIDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public  async Task AddUserAsync(User user)
        {
            await _dbContext.Users.AddAsync(user);
            await _dbContext.SaveChangesAsync();
        }

        public async Task DeleteUserAsync(User user)
        {
            _dbContext.Users.Remove(user);
            await _dbContext.SaveChangesAsync();
        }

        public async Task<List<User>> GetAllUsersAsync()
        {
          return await _dbContext.Users
                .Include(u => u.Role)
                .ToListAsync();
        }

        public async Task<User> GetUserByIdAsync(int id)
        {
            return await _dbContext.Users
                   .Include(u => u.Role)
                   .FirstOrDefaultAsync(u => u.UserID == id);
        }

        public async Task<User> GetUserByUsernameAsync(string username)
        {
            return await _dbContext.Users.FirstOrDefaultAsync(u => u.Username == username);
        }

        public async Task<User> GetUserByEmailAsync(string email)
        {
            return await _dbContext.Users.FirstOrDefaultAsync(u => u.Email == email);
        }

        public async Task<bool> IsManagedByAsync(int userId, int staffId)
        {
            var user = await GetUserByIdAsync(staffId);
            if(user == null)
            {
                return false;
            }
            if(user.ManagerID == null || user.ManagerID != userId)
            {
                return false;
            }
            return true;
        }


        public async Task UpdateUserAsync(User user)
        {
            _dbContext.Users.Update(user);
            await _dbContext.SaveChangesAsync();
        }
    }
}
