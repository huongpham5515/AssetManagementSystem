
using System.Security.Claims;
using Capstone.Models;
using Microsoft.EntityFrameworkCore;

namespace Capstone1.Repositories
{
    public class AssetRepository : IAssetRepository
    {
        private readonly APIDbContext _dbContext;

        public AssetRepository(APIDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task AddAssetAsync(Asset asset)
        {
            await _dbContext.Assets.AddAsync(asset);  
            await _dbContext.SaveChangesAsync();
        }

        public async Task DeleteAssetAsync(Asset asset)
        {
            _dbContext.Assets.Remove(asset);
            await _dbContext.SaveChangesAsync();
        }

        public async Task<List<Asset>> GetAllAssetsAsync()
        {
            return await _dbContext.Assets
                .Include(a => a.Files)
                .ToListAsync();
        }
        public async Task<List<Asset>> GetAssetListforAssetManager()
        {
            return await _dbContext.Assets
                .Include(a => a.Files)
                .Where(a => a.isInWarehouse == false).ToListAsync();
        }

        public async Task<List<Asset>> GetAllAssetsInWarehouseAsync(int userID)
        {
            var manageWarehouseID = await GetManagedWarehouseIdsAsync(userID);
             return await _dbContext.Assets
                .Include(a => a.Files).
                Where(a => manageWarehouseID.Contains((int)a.WarehouseID) && a.isInWarehouse == true).ToListAsync();
        }

        public async Task<List<int>> GetManagedWarehouseIdsAsync(int userID)
        {
            return await _dbContext.WarehouseManagers
                .Where(wm => wm.UserID == userID)
                .Select(wm => wm.WarehouseID)
                .ToListAsync();
        }

        public async Task<Asset> GetAssetByIdAsync(int id)
        {
            return await _dbContext.Assets
                .Include(a => a.Files)
                .FirstOrDefaultAsync(a => a.AssetID == id);
        }

        public async Task UpdateAssetAsync(Asset asset)
        {
            _dbContext.Assets.Update(asset);
            await _dbContext.SaveChangesAsync();
        }

        public async Task<List<Asset>> GetAssetAssignedList(int userID)
        {

            return await _dbContext.AssetAssigneds
                .Where(a => a.UserID == userID)
                .Join(_dbContext.Assets,
                      assigned => assigned.AssetID,
                      asset => asset.AssetID,
                      (assigned, asset) => asset)
                .ToListAsync();
        }

        public async Task<List<Asset>> GetAssetsByWarehouseIdAsync(int warehouseId)
        {
            return await _dbContext.Assets
            .Where(a => a.WarehouseID == warehouseId && a.isInWarehouse == true)
            .ToListAsync();
        }

        public async Task AddAssignmentAsync(AssetAssigned assignment)
        {
           await  _dbContext.AssetAssigneds.AddAsync(assignment);
            await _dbContext.SaveChangesAsync();
        }

        public async Task<List<AssetAssigned>> GetAssignmentsByAssetIdAsync(int assetId)
        {
            return await _dbContext.AssetAssigneds
                        .Where(a => a.AssetID == assetId)
                        .ToListAsync();
        }
    }
}
