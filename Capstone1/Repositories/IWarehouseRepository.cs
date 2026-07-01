using Capstone.Models;

namespace Capstone1.Repositories
{
    public interface IWarehouseRepository
    {
        Task AddWarehouseAsync(Warehouse warehouse);
        Task<List<Warehouse>> GetAllWarehousesAsync();
        Task<List<Warehouse>> GetWarehousesForManagerAsync(int userID);
        Task<Warehouse> GetWarehouseByIdAsync(int id);
        Task<List<int>> GetManagedWarehouseIdsAsync(int userID);
        Task<Warehouse> UpdateWarehouseAsync(Warehouse warehouse);
        Task DeleteWarehouseAsync(Warehouse warehouse);
    }
}