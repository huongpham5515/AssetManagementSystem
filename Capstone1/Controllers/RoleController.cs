using Capstone1.Services;
using Capstone1.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Capstone.Models;
using System.Data;

namespace Capstone1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class RoleController : ControllerBase
    {
        private readonly IRoleService _roleService;

        public RoleController(IRoleService roleService)
        {
            _roleService = roleService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllRoles()
        {
            try
            {
                var roles = await _roleService.GetAllRolesAsync();
                var response = new
                {
                    success = true,
                    data = roles,
                    message = "Roles fetched successfully"
                };
                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = "Internal server error during fetching role list" });
            }
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetRoleById(int id)
        {
            try
            {
                var role = await _roleService.GetRoleByIdAsync(id);
                var response = new
                {
                    success = true,
                    data = role,
                    message = "Roles fetched successfully"
                };
                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = "Internal server error during fetching role" });
            }
        }

        [HttpPost]
        public async Task<IActionResult> CreateRole([FromBody] RoleDto role)
        {
            try
            {
                var newRole = await _roleService.CreateRoleAsync(role);
                var response = new
                {
                    success = true,
                    data = newRole,
                    message = "Role created successfully"
                };
                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = "Internal server error during creating role" });
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateRole(int id, [FromBody] RoleDto role)
        {
            try
            {
               var updatedRole =  await _roleService.UpdateRoleAsync(id ,role);
                var response = new
                {
                    success = true,
                    data = updatedRole,
                    message = "Role updated successfully"
                };
                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error updating role: {ex.Message}");
            }
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteRole(int id)
        {
            try
            {
                var deletedRole = await _roleService.DeleteRoleAsync(id);
                return Ok(
                    new
                    {
                        success = true,
                        data = deletedRole,
                        message = "Role deleted successfully"
                    }
                );
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = "Internal server error during deleting role" });
            }
        }

    }
}
