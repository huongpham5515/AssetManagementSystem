using Capstone.Models;

namespace Capstone1.Repositories
{
    public interface IAssetMovementRepository
    {
        Task AddMovementAsync(AssetMovement movement);
        Task<List<AssetMovement>> GetMovementsByAssetIdAsync(int id);

        Task DeleteAssetMovement(List<AssetMovement> movements);

        Task<List<AssetMovement>> GetAssetMovementsByWarehouseId(int warehouseId);
    }
}
