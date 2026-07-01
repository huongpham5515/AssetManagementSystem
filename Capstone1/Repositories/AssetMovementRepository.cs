using Capstone.Models;
using Microsoft.EntityFrameworkCore;

namespace Capstone1.Repositories
{
    public class AssetMovementRepository : IAssetMovementRepository
    {
        private readonly APIDbContext _dbContext;

        public AssetMovementRepository(APIDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task AddMovementAsync(AssetMovement movement)
        {
            await _dbContext.AssetMovements.AddAsync(movement);
            await _dbContext.SaveChangesAsync(); 
        }

        public async Task DeleteAssetMovement(List<AssetMovement> movements)
        {
            _dbContext.AssetMovements.RemoveRange(movements);
            await _dbContext.SaveChangesAsync();
        }

        public async Task<List<AssetMovement>> GetAssetMovementsByWarehouseId(int warehouseId)
        {
             return await _dbContext.AssetMovements
                    .Where(m => m.FromWarehouseID == warehouseId || m.ToWarehouseID == warehouseId)
                    .ToListAsync();
        }

        public async Task<List<AssetMovement>> GetMovementsByAssetIdAsync(int assetId)
        {
            return await _dbContext.AssetMovements
                                 .Where(m => m.AssetID == assetId)
                                 .ToListAsync();
        }

    }
}
