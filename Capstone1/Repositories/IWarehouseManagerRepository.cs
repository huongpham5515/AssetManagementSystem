using Capstone.Models;

namespace Capstone1.Repositories
{
    public interface IWarehouseManagerRepository
    {
        Task AssignManagerToWarehouseAsync(WarehouseManager warehouseManager);
        Task<List<WarehouseManager>> GetWarehouseManagersAsync();

        Task<List<WarehouseManager>> GetWarehouseManagerByWarehouseId(int warehouseId);
        Task<List<WarehouseManager>> GetWarehouseByWarehouseManagerId(int userId);

        Task DeleteWarehouseManager(int warehouseId, int userId);

        Task DeleteListWarehouseManager(List<WarehouseManager> warehouseManagers);
    }
}
