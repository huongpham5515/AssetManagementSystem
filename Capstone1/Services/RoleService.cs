using System.Data;
using Capstone.Models;
using Capstone1.DTOs;
using Capstone1.Repositories;

namespace Capstone1.Services
{
    public class RoleService : IRoleService
    {
        private readonly IRoleRepository _repo;
        public RoleService(IRoleRepository repo)
        {
            _repo = repo;
        }
        public async Task<Role> CreateRoleAsync(RoleDto dto)
        {
            var Role = new Role
            {
                RoleName = dto.RoleName
            };
            await _repo.AddRoleAsync(Role);
            return Role;
        }

        public async Task<Role> DeleteRoleAsync(int id)
        {
            var role = await _repo.GetRoleByIdAsync(id) ?? throw new KeyNotFoundException("Role not found.");

            var hasUsers = await _repo.HasUsersInRoleAsync(id);
            if (hasUsers)
                throw new InvalidOperationException("Cannot delete role because it is assigned to one or more users.");

            await _repo.DeleteRoleAsync(role);
            return role;
        }

        public async Task<List<Role>> GetAllRolesAsync()
        {
            return await _repo.GetAllRolesAsync();
        }

        public async Task<Role> GetRoleByIdAsync(int id)
        {
            var role = await _repo.GetRoleByIdAsync(id);
            if (role == null)
                throw new KeyNotFoundException("Role not found.");
            return role;
        }

        public async Task<Role> UpdateRoleAsync(int id, RoleDto dto)
        {
            var existing = await _repo.GetRoleByIdAsync(id);
            if (existing == null)
                throw new KeyNotFoundException("Role not found.");

            existing.RoleName = dto.RoleName;

            await _repo.UpdateRoleAsync(existing);
            return existing;
        }
    }
}
