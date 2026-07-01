using Capstone.Models;
using Capstone1.DTOs;
using System.Security.Claims;

namespace Capstone1.Services
{
    public interface IAssetService
    {
        Task<List<Asset>> GetAllAssetsAsync(ClaimsPrincipal userClaims);
        Task<Asset> GetAssetByIdAsync(int id, ClaimsPrincipal userClaims);
        
        Task<Asset> CreateAssetAsync(AddAssetDto assetDto);
        Task<Asset> UpdateAssetAsync(int id, UpdateAssetDto assetDto, ClaimsPrincipal userClaims);
        Task<DeletedAsset> DeleteAssetAsync(int id, string deletedBy, ClaimsPrincipal userClaims);

        Task<AssetAssigned> AssignAssetToStaffAsync(AssetAssignedDto dto, ClaimsPrincipal userClaims);

        Task<List<Asset>> GetMyAssignedAssetsAsync(ClaimsPrincipal userClaims);

        //Task<Asset> CreateAssetAndUploadFilesAsync(AddAssetDto dto, List<IFormFile> files, ClaimsPrincipal userClaims);
        Task<List<Files>> AddFilesToExistingAssetAsync(int assetId, List<IFormFile> files, ClaimsPrincipal user);
        Task<bool> DeleteFileFromAssetAsync(int assetId, int fileId, ClaimsPrincipal user);
    }

}
