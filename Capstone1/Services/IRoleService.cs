using Capstone.Models;
using Capstone1.DTOs;
namespace Capstone1.Services
{
    public interface IRoleService
    {
        Task<List<Role>> GetAllRolesAsync();
        Task<Role> GetRoleByIdAsync(int id);
        Task<Role> CreateRoleAsync(RoleDto dto);
        Task<Role> UpdateRoleAsync(int id, RoleDto dto);
        Task<Role> DeleteRoleAsync(int id);
    }
}
