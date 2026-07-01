
using Capstone.Models;
using Microsoft.EntityFrameworkCore;

namespace Capstone1.Repositories
{
    public class WarehouseRepository : IWarehouseRepository
    {
        private readonly APIDbContext _dbContext;

        public WarehouseRepository(APIDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task AddWarehouseAsync(Warehouse warehouse)
        {
             _dbContext.Warehouses.Add(warehouse);   
            await _dbContext.SaveChangesAsync();
        }

        public async Task<List<Warehouse>> GetAllWarehousesAsync()
        {
            return await _dbContext.Warehouses.ToListAsync();
        }

        public async Task<Warehouse> GetWarehouseByIdAsync(int id)
        {
            return await _dbContext.Warehouses
         .Include(w => w.Managers)
         .FirstOrDefaultAsync(w => w.WarehouseID == id);
        }


        public async Task<List<int>> GetManagedWarehouseIdsAsync(int userID)
        {
            return await _dbContext.WarehouseManagers
                .Where(wm => wm.UserID == userID)
                .Select(wm => wm.WarehouseID)
                .ToListAsync();
        }

        public async Task<List<Warehouse>> GetWarehousesForManagerAsync(int userID)
        {
            var warehouseList = await GetManagedWarehouseIdsAsync(userID);
            return await _dbContext.Warehouses.Where(w => warehouseList.Contains(w.WarehouseID)).ToListAsync();
        }

        public async Task<Warehouse> UpdateWarehouseAsync(Warehouse warehouse)
        {
             _dbContext.Warehouses.Update(warehouse);
            await _dbContext.SaveChangesAsync();
            return warehouse;
        }

        public async Task DeleteWarehouseAsync(Warehouse warehouse)
        {
            _dbContext.Warehouses.Remove(warehouse);
            await _dbContext.SaveChangesAsync();
        }
    }
}
