using System.Data;
using System.Security.Claims;
using System.Transactions;
using Capstone.Models;
using Capstone1.DTOs;
using Capstone1.Repositories;
using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using Microsoft.Extensions.Configuration;

namespace Capstone1.Services
{
    public class AssetService : IAssetService
    {
        private readonly IAssetRepository _assetRepo;
        private readonly StoredDbContext _storedDbContext;
        private readonly IAssetMovementRepository _movementRepo;
        private readonly IWarehouseRepository _warehouseRepository;
        private readonly IUserRepository _userRepository;
        private readonly IFileRepository _fileRepo;
        private readonly IWebHostEnvironment _environment;
        private readonly IConfiguration _configuration;
        public AssetService(IAssetRepository assetRepo, StoredDbContext storedDbContext, IAssetMovementRepository movementRepo, IWarehouseRepository warehouseRepository, IUserRepository userRepository, IFileRepository fileRepo, IWebHostEnvironment envi, IConfiguration configuration)
        {
            _assetRepo = assetRepo;
            _storedDbContext = storedDbContext;
            _movementRepo = movementRepo;
            _warehouseRepository = warehouseRepository;
            _userRepository = userRepository;
            _fileRepo = fileRepo;
            _environment = envi;
            _configuration = configuration;
        }

        public async Task<List<Files>> AddFilesToExistingAssetAsync(int assetId, List<IFormFile> files, ClaimsPrincipal user)
        {
            var asset = await _assetRepo.GetAssetByIdAsync(assetId)
                        ?? throw new KeyNotFoundException("Asset not found.");

            var uploadedBy = user.FindFirst("fullname")?.Value ?? user.Identity.Name ?? "Unknown";

            var connectionString = _configuration["AzureStorage:ConnectionString"];
            var containerName = _configuration["AzureStorage:ContainerName"];

            var blobServiceClient = new BlobServiceClient(connectionString);
            var containerClient = blobServiceClient.GetBlobContainerClient(containerName);

            var uploadedFiles = new List<Files>();

            foreach (var formFile in files)
            {
                if (formFile.Length > 0)
                {
                    var fileName = $"{Guid.NewGuid()}_{formFile.FileName}";
                    var blobClient = containerClient.GetBlobClient(fileName);

                    using (var stream = formFile.OpenReadStream())
                    {
                        await blobClient.UploadAsync(stream, new BlobHttpHeaders { ContentType = formFile.ContentType });
                    }

                    var fileRecord = new Files
                    {
                        AssetID = assetId,
                        Name = formFile.FileName,
                        Path = blobClient.Uri.ToString(), 
                        FileSize = formFile.Length,
                        CreateDate = DateTime.UtcNow,
                        CreatedBy = uploadedBy
                    };

                    await _fileRepo.AddFileAsync(fileRecord);
                    uploadedFiles.Add(fileRecord);
                }
            }
            return uploadedFiles;
        }

        public async Task<AssetAssigned> AssignAssetToStaffAsync(AssetAssignedDto dto, ClaimsPrincipal userClaims)
        {
            var asset = await _assetRepo.GetAssetByIdAsync(dto.AssetID)
                        ?? throw new KeyNotFoundException("Asset not found.");

            var userId = int.Parse(userClaims.FindFirst("id").Value);
            var role = userClaims.FindFirst(ClaimTypes.Role)?.Value;

            if (dto.UserID == userId && role != "GeneralManager")
            {
                throw new UnauthorizedAccessException("Only General Manager can assign assets to themselves.");
            }

            if (asset.isInWarehouse == true)
                throw new InvalidOperationException("Asset is still in warehouse. Move it out before assignment.");

            if (asset.AvailableQuantity <= 0)
                throw new InvalidOperationException("No available quantity for this asset.");

            var staff = await _userRepository.GetUserByIdAsync(dto.UserID)
                ?? throw new KeyNotFoundException("Staff not found.");

            var assignment = new AssetAssigned
            {
                AssetID = dto.AssetID,
                UserID = dto.UserID,
                Unit = dto.Unit,
                AssignedDate = DateTime.Now
            };

            assignment.Status = AssetStatus.In_use;
            assignment.AssignedByID = userId;
            await _assetRepo.AddAssignmentAsync(assignment);

            asset.AvailableQuantity -= dto.Unit;
            await _assetRepo.UpdateAssetAsync(asset);

            return assignment;
        }

        //public async Task<Asset> CreateAssetAndUploadFilesAsync(AddAssetDto dto, List<IFormFile> files, ClaimsPrincipal userClaims)
        //{
        //    var asset = await this.CreateAssetAsync(dto);

        //    //Files

        //    if (files != null && files.Count > 0)
        //    {
        //        await this.AddFilesToExistingAssetAsync(asset.AssetID, files, userClaims);
        //    }
        //    return asset;

        //}

        public async Task<Asset> CreateAssetAsync(AddAssetDto assetDto)
        {
            var asset = new Asset
            {
                Name = assetDto.Name,
                Code = assetDto.Code,
                Position = assetDto.Position,
                DateOfPurchase = assetDto.DateOfPurchase,
                Price = assetDto.Price,
                Unit = assetDto.Unit,
                Purpose = assetDto.Purpose,
                Currency = assetDto.Currency,
                Supplier = assetDto.Supplier,
                WarrantyDepartment = assetDto.WarrantyDepartment,
                WarrantyDuration = assetDto.WarrantyDuration,
                Latitude = assetDto.Latitude,
                Longitude = assetDto.Longitude,
                quantity = assetDto.Quantity
            };
            asset.Status = AssetStatus.Normal;
            asset.Owner = "No";
            asset.AvailableQuantity = assetDto.Quantity;
            asset.isInWarehouse = false;
            await _assetRepo.AddAssetAsync(asset);
            return asset;
        }

        public async Task<DeletedAsset> DeleteAssetAsync(int id, string deletedBy, ClaimsPrincipal userClaims)
        {
            var asset = await _assetRepo.GetAssetByIdAsync(id);
            if (asset == null) throw new KeyNotFoundException("Asset not found.");

            if (asset.Status != AssetStatus.Normal)
                throw new UnauthorizedAccessException("Only assets with 'Normal' status can be deleted.");

            var assignedRecords = await _assetRepo.GetAssignmentsByAssetIdAsync(id);
            if (assignedRecords.Any(a => a.Status == AssetStatus.In_use))
                throw new InvalidOperationException("Asset is currently assigned and in use. Cannot delete.");

            var userId = int.Parse(userClaims.FindFirst("id")?.Value ?? "0");
            var userRole = userClaims.FindFirst(ClaimTypes.Role)?.Value;
            bool canDelete = false;

            if (userRole == "GeneralManager") canDelete = true;
            else if (userRole == "AssetsManager")
            {
                if (asset.isInWarehouse == false) canDelete = true;
            }
            else if (userRole == "WarehouseManager" && asset.WarehouseID.HasValue)
            {
                var managedWarehouseIds = await _warehouseRepository.GetManagedWarehouseIdsAsync(userId);
                if (managedWarehouseIds.Contains(asset.WarehouseID.Value)) canDelete = true;
            }

            if (!canDelete) throw new UnauthorizedAccessException("You do not have permission to delete this asset.");

         
            //var filesToDelete = await _fileRepo.GetFilesByAssetIdAsync(asset.AssetID);
            //if (filesToDelete != null && filesToDelete.Any())
            //{
            //    foreach (var file in filesToDelete)
            //    {
                    
            //        await _fileRepo.ArchiveAndDeleteFileAsync(file, deletedBy);
            //    }
            //}

            var movements = await _movementRepo.GetMovementsByAssetIdAsync(asset.AssetID);
            if (movements != null && movements.Any())
            {
                var deletedMovements = movements.Select(m => new DeletedAssetMovement
                {
                    AssetID = m.AssetID,
                    FromWarehouseID = m.FromWarehouseID,
                    ToWarehouseID = m.ToWarehouseID,
                    MoveDate = m.MoveDate,
                    DeletedAt = DateTime.UtcNow,
                    DeletedBy = deletedBy
                }).ToList();

                await _storedDbContext.DeletedAssetMovements.AddRangeAsync(deletedMovements);

                await _movementRepo.DeleteAssetMovement(movements);
            }

           
            var deletedAsset = new DeletedAsset
            {
                WarehouseID = asset.WarehouseID,
                AssetID = asset.AssetID,
                Code = asset.Code,
                Currency = asset.Currency,
                DateOfPurchase = asset.DateOfPurchase,
                Price = asset.Price,
                Unit = asset.Unit,
                DeletedAt = DateTime.UtcNow,
                Supplier = asset.Supplier,
                DeletedBy = deletedBy,
                Latitude = asset.Latitude,
                Longitude = asset.Longitude,
                Name = asset.Name,
                Owner = asset.Owner,
                Position = asset.Position,
                Purpose = asset.Purpose,
                Status = asset.Status,
                Note = asset.Note,
                WarrantyDepartment = asset.WarrantyDepartment,
                WarrantyDuration = asset.WarrantyDuration
            };

            await _storedDbContext.DeletedAssets.AddAsync(deletedAsset);

            await _storedDbContext.SaveChangesAsync();

           
            await _assetRepo.DeleteAssetAsync(asset);


            //if (filesToDelete != null && filesToDelete.Any())
            //{
            //    foreach (var file in filesToDelete)
            //    {
            //        try
            //        {
            //            var physicalPath = Path.Combine(_environment.WebRootPath, file.Path.TrimStart('/'));
            //            if (File.Exists(physicalPath))
            //            {
            //                File.Delete(physicalPath);
            //            }
            //        }
            //        catch
            //        {

            //        }
            //    }
            //}
            // 1. Lấy danh sách các file liên quan đến Asset từ Repository
            var filesToDelete = await _fileRepo.GetFilesByAssetIdAsync(asset.AssetID);

            if (filesToDelete != null && filesToDelete.Any())
            {
                var connectionString = _configuration["AzureStorage:ConnectionString"];
                var containerName = _configuration["AzureStorage:ContainerName"];
                var blobServiceClient = new BlobServiceClient(connectionString);
                var containerClient = blobServiceClient.GetBlobContainerClient(containerName);

                foreach (var file in filesToDelete)
                {
                    try
                    {
                        var uri = new Uri(file.Path);
                        string blobName = Path.GetFileName(uri.LocalPath);
                        var blobClient = containerClient.GetBlobClient(blobName);

                        await blobClient.DeleteIfExistsAsync();

                        await _fileRepo.ArchiveAndDeleteFileAsync(file, deletedBy);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error deleting blob: {ex.Message}");
                    }
                }
            }

            return deletedAsset;
        }

        public async Task<bool> DeleteFileFromAssetAsync(int assetId, int fileId, ClaimsPrincipal user)
        {
            var fileRecord = await _fileRepo.GetFileByIdAsync(fileId)
                   ?? throw new KeyNotFoundException($"File with ID {fileId} not found.");

            var connectionString = _configuration["AzureStorage:ConnectionString"];
            var blobClient = new BlobClient(connectionString, _configuration["AzureStorage:ContainerName"], Path.GetFileName(fileRecord.Path));

            await blobClient.DeleteIfExistsAsync();

            var deletedBy = user.FindFirst("fullname")?.Value ?? user.Identity.Name ?? "Unknown";
            await _fileRepo.ArchiveAndDeleteFileAsync(fileRecord, deletedBy);

            return true;
        }
        public async Task<List<Asset>> GetAllAssetsAsync(ClaimsPrincipal userClaims)
        {
            if (userClaims.IsInRole("WarehouseManager"))
            {
                var currentIDClaims = userClaims.FindFirst("id")?.Value;
                if (currentIDClaims == null)
                {
                    throw new UnauthorizedAccessException();
                }
                var currentID = int.Parse(currentIDClaims);
                return await _assetRepo.GetAllAssetsInWarehouseAsync(currentID);

            }
            else if (userClaims.IsInRole("AssetsManager"))
            {
                return await _assetRepo.GetAssetListforAssetManager();
            }
            return await _assetRepo.GetAllAssetsAsync();
        }

        public async Task<Asset> GetAssetByIdAsync(int id, ClaimsPrincipal userClaims)
        {
            var asset = await _assetRepo.GetAssetByIdAsync(id);
            if (asset == null) throw new KeyNotFoundException();
            if (userClaims.IsInRole("WarehouseManager"))
            {
                var currentID = int.Parse(userClaims.FindFirst("id")?.Value);
                var managedWarehouseIds = await _assetRepo.GetManagedWarehouseIdsAsync(currentID);
                if (!asset.WarehouseID.HasValue)
                    throw new UnauthorizedAccessException("Asset is not assigned to a warehouse.");
                if (!managedWarehouseIds.Contains((int)asset.WarehouseID)) throw new UnauthorizedAccessException("You do not have access to this asset.");
                return asset;
            }
            else if (userClaims.IsInRole("AssetsManager") && asset.isInWarehouse == false || userClaims.IsInRole("GeneralManager"))
            {
                return asset;
            }
            return null;
        }

        public async Task<List<Asset>> GetMyAssignedAssetsAsync(ClaimsPrincipal userClaims)
        {
            var userIdClaim = userClaims.FindFirst("id")?.Value;
            if (string.IsNullOrEmpty(userIdClaim))
            {
                throw new UnauthorizedAccessException("User ID not found in token.");
            }

            int userId = int.Parse(userIdClaim);

            return await _assetRepo.GetAssetAssignedList(userId);
        }

        public async Task<Asset> UpdateAssetAsync(int id, UpdateAssetDto assetDto, ClaimsPrincipal userClaims)
        {
            var asset = await _assetRepo.GetAssetByIdAsync(id);
            if (asset == null) throw new KeyNotFoundException("Cannot found asset");

            bool isWarehouse = userClaims.IsInRole("WarehouseManager");
            bool isGeneral = userClaims.IsInRole("GeneralManager");
            bool isAsset = userClaims.IsInRole("AssetsManager");

            int userId = int.Parse(userClaims.FindFirst("id")?.Value ?? "0");

            // Warehouse Manager: Only update if asset is inside a warehouse they manage
            if (isWarehouse)
            {
                if (asset.WarehouseID == null || asset.isInWarehouse == false)
                {
                    throw new InvalidOperationException("This asset is not currently inside any warehouse.");
                }

                var managedWarehouses = await _warehouseRepository.GetManagedWarehouseIdsAsync(userId);
                if (!managedWarehouses.Contains(asset.WarehouseID.Value))
                {
                    throw new UnauthorizedAccessException("You are not authorized to update assets in this warehouse.");
                }
            }
            if (asset.Status != AssetStatus.Normal)
            {
                if (!(isWarehouse || isGeneral || isAsset))
                    throw new UnauthorizedAccessException("You are not authorized to update asset status.");

                if (!assetDto.Status.HasValue)
                    throw new InvalidOperationException("Only asset status can be updated when asset is not Normal.");

                // Only allow status field to be updated
                asset.Status = assetDto.Status.Value;
                await _assetRepo.UpdateAssetAsync(asset);
                return asset;
            }

            // Allowed to update only if status is Normal
            if ((isWarehouse && asset.isInWarehouse == true && asset.Status == AssetStatus.Normal) ||
                ((isAsset && asset.Status == AssetStatus.Normal && asset.isInWarehouse == false) || (isGeneral && asset.Status == AssetStatus.Normal)))
            {
                if (assetDto.WarehouseID.HasValue)
                {
                    var newWarehouse = await _warehouseRepository.GetWarehouseByIdAsync(assetDto.WarehouseID.Value);
                    if (newWarehouse == null)
                    {
                        throw new Exception("No such warehouse exists.");
                    }

                    if (asset.WarehouseID != null && asset.WarehouseID != assetDto.WarehouseID)
                    {
                        // Record movement
                        var movement = new AssetMovement
                        {
                            AssetID = asset.AssetID,
                            FromWarehouseID = asset.WarehouseID,
                            ToWarehouseID = assetDto.WarehouseID.Value,
                            MoveDate = DateTime.Now
                        };
                        await _movementRepo.AddMovementAsync(movement);
                    }
                    else if (asset.WarehouseID == assetDto.WarehouseID)
                    {
                        throw new Exception("Asset is already inside the target warehouse.");
                    }

                    asset.WarehouseID = assetDto.WarehouseID;
                    asset.isInWarehouse = true;
                }

                if (!string.IsNullOrEmpty(assetDto.Name)) asset.Name = assetDto.Name;
                if (assetDto.Code.HasValue) asset.Code = assetDto.Code.Value;
                if (!string.IsNullOrEmpty(assetDto.Owner)) asset.Owner = assetDto.Owner;
                if (!string.IsNullOrEmpty(assetDto.Position)) asset.Position = assetDto.Position;
                if (assetDto.DateOfPurchase.HasValue) asset.DateOfPurchase = assetDto.DateOfPurchase.Value;
                if (assetDto.Price.HasValue) asset.Price = assetDto.Price.Value;
                if (!string.IsNullOrEmpty(assetDto.Unit)) asset.Unit = assetDto.Unit;
                if (!string.IsNullOrEmpty(assetDto.Currency)) asset.Currency = assetDto.Currency;
                if (!string.IsNullOrEmpty(assetDto.Note)) asset.Note = assetDto.Note;
                if (!string.IsNullOrEmpty(assetDto.Purpose)) asset.Purpose = assetDto.Purpose;
                if (!string.IsNullOrEmpty(assetDto.Supplier)) asset.Supplier = assetDto.Supplier;
                if (assetDto.WarrantyDuration.HasValue) asset.WarrantyDuration = assetDto.WarrantyDuration.Value;
                if (!string.IsNullOrEmpty(assetDto.WarrantyDepartment)) asset.WarrantyDepartment = assetDto.WarrantyDepartment;
                if (assetDto.Latitude.HasValue) asset.Latitude = assetDto.Latitude;
                if (assetDto.Longitude.HasValue) asset.Longitude = assetDto.Longitude;

                if (assetDto.isInWarehouse.HasValue)
                {
                    asset.isInWarehouse = assetDto.isInWarehouse.Value;
                   
                }
                await _assetRepo.UpdateAssetAsync(asset);
                return asset;
            }

            throw new UnauthorizedAccessException("You are not allowed to update this asset.");
        }

    }
}
