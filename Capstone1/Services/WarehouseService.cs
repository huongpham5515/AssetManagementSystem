using System.Security.Claims;
using Capstone.Models;
using Capstone1.DTOs;
using Capstone1.Repositories;
using Microsoft.AspNetCore.Http.HttpResults;

namespace Capstone1.Services
{
    public class WarehouseService : IWarehouseService
    {
        private readonly IWarehouseRepository _wareRepo;
        private readonly IUserRepository _userRepo;
        private readonly StoredDbContext _storedDbContext;
        private readonly IAssetRepository _assetRepo;
        private readonly IAssetMovementRepository _assetMovementRepository;
        private readonly IWarehouseManagerRepository _warehouseManagerRepository;
        public WarehouseService(IWarehouseRepository wareRepo, StoredDbContext storedDbContext, IUserRepository userRepo, IAssetRepository assetRepo, IAssetMovementRepository assetMovementRepository, IWarehouseManagerRepository warehouseManagerRepository)
        {
            _wareRepo = wareRepo;
            _storedDbContext = storedDbContext;
            _userRepo = userRepo;
            _assetRepo = assetRepo;
            _assetMovementRepository = assetMovementRepository;
            _warehouseManagerRepository = warehouseManagerRepository;
        }
        public async Task<Warehouse> AddWarehouseAsync(AddWarehouseDto addWarehouseDto)
        {
          var warehouse = new Warehouse
          {
              Address = addWarehouseDto.Address,
              CreatedDate = addWarehouseDto.CreatedDate,
              Description = addWarehouseDto.Description,
              Latitude = addWarehouseDto.Latitude,
              Longitude = addWarehouseDto.Longitude,
              Name = addWarehouseDto.Name,
              Managers = new List<WarehouseManager>()
          };

            if (addWarehouseDto.ManagerUserIds != null && addWarehouseDto.ManagerUserIds.Any())
            {
                foreach (var managerId in addWarehouseDto.ManagerUserIds)
                {
                    var manager = await _userRepo.GetUserByIdAsync(managerId);
                    if (manager == null || manager.RoleID != 4)
                    {
                        throw new InvalidOperationException($"User ID {managerId} is not a valid warehouse manager.");
                    }

                }
            }
            await _wareRepo.AddWarehouseAsync(warehouse);
            if (addWarehouseDto.ManagerUserIds != null && addWarehouseDto.ManagerUserIds.Any())
            {
                foreach (var managerId in addWarehouseDto.ManagerUserIds)
                {
                    var warehouseManager = new WarehouseManager
                    {
                        UserID = managerId,
                        WarehouseID = warehouse.WarehouseID
                    };
                    await _warehouseManagerRepository.AssignManagerToWarehouseAsync(warehouseManager);
                }
            }

            return warehouse;
        }

        public async Task<DeletedWarehouse> DeleteWarehouseByIdAsync(int warehouseId, ClaimsPrincipal userClaims, string deletedBy)
        {

            if (userClaims.IsInRole("WarehouseManager"))
                throw new UnauthorizedAccessException("You need to create a request for this action");

            var warehouse = await _wareRepo.GetWarehouseByIdAsync(warehouseId);
            if (warehouse == null)
                throw new KeyNotFoundException("Warehouse not found.");

            var assetsInWarehouse = await _assetRepo.GetAssetsByWarehouseIdAsync(warehouseId);
            if (assetsInWarehouse != null && assetsInWarehouse.Any())
                throw new InvalidOperationException("Cannot delete warehouse because it contains assets.");

            var relatedMovements = await _assetMovementRepository.GetAssetMovementsByWarehouseId(warehouseId);

            if (relatedMovements != null && relatedMovements.Any())
            {
                var archivedMovements = relatedMovements.Select(m => new DeletedAssetMovement
                {
                    AssetID = m.AssetID,
                    FromWarehouseID = m.FromWarehouseID,
                    ToWarehouseID = m.ToWarehouseID,
                    MoveDate = m.MoveDate,
                    DeletedAt = DateTime.UtcNow,
                    DeletedBy = deletedBy
                }).ToList();

                await _storedDbContext.DeletedAssetMovements.AddRangeAsync(archivedMovements);
                await _storedDbContext.SaveChangesAsync();
                await _assetMovementRepository.DeleteAssetMovement(relatedMovements);
            }

            var managers = await _warehouseManagerRepository.GetWarehouseManagerByWarehouseId(warehouseId);
            if (managers != null && managers.Any())
            {
                var deletedManagers = managers.Select(m => new DeletedWarehouseManager
                {
                    WarehouseID = m.WarehouseID,
                    UserID = m.UserID,
                    DeletedAt = DateTime.UtcNow,
                    DeletedBy = deletedBy
                }).ToList();

                await _storedDbContext.DeletedWarehouseManagers.AddRangeAsync(deletedManagers);
                await _storedDbContext.SaveChangesAsync();
                await _warehouseManagerRepository.DeleteListWarehouseManager(managers);
            }

            // Archive the warehouse
            var deletedWarehouse = new DeletedWarehouse
            {
                Address = warehouse.Address,
                CreatedDate = warehouse.CreatedDate,
                Description = warehouse.Description,
                DeletedAt = DateTime.UtcNow,
                DeletedBy = deletedBy,
                Latitude = warehouse.Latitude,
                Longitude = warehouse.Longitude,
                Name = warehouse.Name,
                WarehouseID = warehouse.WarehouseID
            };

            await _storedDbContext.DeletedWarehouses.AddAsync(deletedWarehouse);
            await _storedDbContext.SaveChangesAsync();

            await _wareRepo.DeleteWarehouseAsync(warehouse);

            return deletedWarehouse;
        }


        public Task<List<Warehouse>> GetAllWarehousesAsync(ClaimsPrincipal userClaims)
        {
            if (userClaims.IsInRole("GeneralManager"))
            {
                return _wareRepo.GetAllWarehousesAsync();
            }else if(userClaims.IsInRole("WarehouseManager"))
            {
                var currentId = int.Parse(userClaims.FindFirst("id")?.Value);
                return _wareRepo.GetWarehousesForManagerAsync(currentId);
            }
            throw new KeyNotFoundException("You are not authorize to do this");
        }

        public async Task<Warehouse> GetWarehouseByIdAsync(int id, ClaimsPrincipal userClaims)
        {
            var warehouse =  await _wareRepo.GetWarehouseByIdAsync(id);
            if (warehouse == null)
            {
                throw new KeyNotFoundException("No warehouse exist");
            }
            bool isGeneral = userClaims.IsInRole("GeneralManager");
            if (isGeneral)
            {
                return warehouse;
            }
            else
            {
                var currentID = int.Parse(userClaims.FindFirst("id")?.Value);
                var managedWarehouseIds = await _wareRepo.GetManagedWarehouseIdsAsync(currentID);
                if (!managedWarehouseIds.Contains(warehouse.WarehouseID)) throw new UnauthorizedAccessException("You do not have access to this asset.");
                return warehouse;
            }
        }

        public async Task<Warehouse> UpdateWarehouseAsync(int id, UpdateWarehouseDto dto, ClaimsPrincipal userClaims)
        {
            var warehouse = await _wareRepo.GetWarehouseByIdAsync(id);
            if (warehouse == null)
                throw new KeyNotFoundException();

            bool isGM = userClaims.IsInRole("GeneralManager");
            bool isWM = userClaims.IsInRole("WarehouseManager");

            if (isWM &&
                (dto.Latitude != warehouse.Latitude || dto.Longitude != warehouse.Longitude))
            {
                throw new UnauthorizedAccessException("Warehouse Managers must request location change.");
            }
            else if (isGM)
            {
                if (dto.Latitude.HasValue)
                    warehouse.Latitude = dto.Latitude.Value;

                if (dto.Longitude.HasValue)
                    warehouse.Longitude = dto.Longitude.Value;
                if (dto.ManagerUserIds != null)
                {
                    var currentManagerIds = warehouse.Managers?.Select(m => m.UserID).ToList() ?? new List<int>();
                    var newManagerIds = dto.ManagerUserIds.Distinct().ToList();

                    var toRemove = currentManagerIds.Except(newManagerIds).ToList();
                    var toAdd = newManagerIds.Except(currentManagerIds).ToList();

                    foreach (var userId in toAdd)
                    {
                        var user = await _userRepo.GetUserByIdAsync(userId);
                        if (user == null)
                            throw new Exception($"User with ID {userId} does not exist.");
                        if (user.RoleID != 4)
                            throw new Exception($"User '{user.FullName}' (ID {userId}) is not a warehouse manager.");
                    }

                    foreach (var userId in toRemove)
                    {
                        await _warehouseManagerRepository.DeleteWarehouseManager(id, userId);
                    }

                    foreach (var userId in toAdd)
                    {
                        var alreadyExists = warehouse.Managers?.Any(m => m.UserID == userId) ?? false;
                        if (!alreadyExists)
                        {
                            var newManager = new WarehouseManager
                            {
                                WarehouseID = id,
                                UserID = userId
                            };
                            await _warehouseManagerRepository.AssignManagerToWarehouseAsync(newManager);
                        }
                    }
                }
    
            }

            if (!string.IsNullOrWhiteSpace(dto.Name))
                warehouse.Name = dto.Name;

            if (!string.IsNullOrWhiteSpace(dto.Description))
                warehouse.Description = dto.Description;

            if (!string.IsNullOrWhiteSpace(dto.Address))
                warehouse.Address = dto.Address;


            await _wareRepo.UpdateWarehouseAsync(warehouse);
            return warehouse;
        }
        public async Task<IEnumerable<object>> GetWarehousesForDropdownAsync(ClaimsPrincipal userClaims)
        {
            var list = await GetAllWarehousesAsync(userClaims);
            return list.Select(w => new
            {
                value = w.WarehouseID,
                label = w.Name 
            });
        }

    }
}
