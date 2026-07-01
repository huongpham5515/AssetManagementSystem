using Capstone.Models;
using Capstone1.DTOs;
namespace Capstone1.Repositories
{
    public interface IRoleRepository
    {
        Task<List<Role>> GetAllRolesAsync();
        Task<Role> GetRoleByIdAsync(int id);
        Task AddRoleAsync(Role role);
        Task UpdateRoleAsync(Role role);
        Task DeleteRoleAsync(Role role);
        Task<bool> HasUsersInRoleAsync(int roleId);
    }
}
