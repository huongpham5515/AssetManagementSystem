using Capstone.Models;
using Microsoft.EntityFrameworkCore;

namespace Capstone1.Repositories
{
    public class WarehouseManagerRepository : IWarehouseManagerRepository
    {
        private readonly APIDbContext _dbContext;
        public WarehouseManagerRepository(APIDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task AssignManagerToWarehouseAsync(WarehouseManager warehouseManager)
        {
            _dbContext.WarehouseManagers.AddAsync(warehouseManager);
            await _dbContext.SaveChangesAsync();
        }

        public async Task DeleteListWarehouseManager(List<WarehouseManager> warehouseManagers)
        {
           _dbContext.WarehouseManagers.RemoveRange(warehouseManagers);
            await _dbContext.SaveChangesAsync();
        }

        public async Task DeleteWarehouseManager(int warehouseId, int userId)
        {
            var manager = await _dbContext.WarehouseManagers
                .FirstOrDefaultAsync(wm => wm.WarehouseID == warehouseId && wm.UserID == userId);
            if (manager != null)
            {
                _dbContext.WarehouseManagers.Remove(manager);
                await _dbContext.SaveChangesAsync();
            }
        }

        public async Task<List<WarehouseManager>> GetWarehouseByWarehouseManagerId(int userId)
        {
            var warehouse = await _dbContext.WarehouseManagers
                .Where(wm => wm.UserID == userId)
                .Include(wm => wm.User)
                .Include(wm => wm.Warehouse).ToListAsync();
            return warehouse;
        }

        public async Task<List<WarehouseManager>> GetWarehouseManagerByWarehouseId(int warehouseId)
        {
            var warehouseManager = await _dbContext.WarehouseManagers
                .Where(wm => wm.WarehouseID == warehouseId)
                .Include(wm => wm.User)
                .Include(wm => wm.Warehouse)
                .ToListAsync();
            return warehouseManager;
        }

        public Task<List<WarehouseManager>> GetWarehouseManagersAsync()
        {
           return _dbContext.WarehouseManagers
                .Include(wm => wm.Warehouse)
                .Include(wm => wm.User)
                .ToListAsync();
        }
    }
}
