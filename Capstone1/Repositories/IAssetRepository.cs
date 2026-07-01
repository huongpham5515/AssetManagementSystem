using System.Security.Claims;
using Capstone.Models;
using Microsoft.EntityFrameworkCore;

namespace Capstone1.Repositories
{
    public interface IAssetRepository
    {
        Task<List<Asset>> GetAllAssetsAsync();
        Task<List<Asset>> GetAllAssetsInWarehouseAsync(int userID);
        Task<List<Asset>> GetAssetListforAssetManager();
        Task<List<Asset>> GetAssetAssignedList(int userID);
        Task<List<int>> GetManagedWarehouseIdsAsync(int userID);
        Task<List<Asset>> GetAssetsByWarehouseIdAsync(int warehouseId);
        Task<Asset> GetAssetByIdAsync(int id);
        Task AddAssetAsync(Asset asset);
        Task UpdateAssetAsync(Asset asset);
        Task DeleteAssetAsync(Asset asset);

        Task AddAssignmentAsync(AssetAssigned assignment);
        Task<List<AssetAssigned>> GetAssignmentsByAssetIdAsync(int assetId);


    }
}
