using System.Security.Claims;
using Capstone.Models;
using Capstone1.DTOs;

namespace Capstone1.Services
{
    public interface IWarehouseService
    {
        Task<Warehouse> AddWarehouseAsync(AddWarehouseDto addWarehouseDto);
        Task<List<Warehouse>> GetAllWarehousesAsync(ClaimsPrincipal userClaims);
        Task<Warehouse> GetWarehouseByIdAsync(int id, ClaimsPrincipal userClaims);
        Task<DeletedWarehouse> DeleteWarehouseByIdAsync(int id, ClaimsPrincipal userClaims, string deletedBy);
        Task<Warehouse> UpdateWarehouseAsync(int id, UpdateWarehouseDto dto, ClaimsPrincipal userClaims);
        Task<IEnumerable<object>> GetWarehousesForDropdownAsync(ClaimsPrincipal userClaims);
    }
}
