using System;
using System.Security.Claims;
using Capstone.Models;
using Capstone1.DTOs;
using Capstone1.Repositories;

namespace Capstone1.Services
{
    public class WorkService : IWorkService
    {
        private readonly IWorkRepository _workRepo;
        private readonly IUserRepository _userRepo;
        private readonly IAssetRepository _assetRepo;
        private readonly IWarehouseRepository _wareRepo;
        private readonly StoredDbContext _storedDbContext;
        private readonly IWorkAssignmentRepository _workAsRepo;
        private readonly INotificationService _notiService;
        public WorkService(IWorkRepository workRepo, IUserRepository userRepo, IAssetRepository assetRepo, IWarehouseRepository wareRepo, StoredDbContext storedDbContext,IWorkAssignmentRepository workAsRepo, INotificationService notiService)
        {
            _workRepo = workRepo;
            _userRepo = userRepo;
            _assetRepo = assetRepo;
            _wareRepo = wareRepo;
            _storedDbContext = storedDbContext;
            _workAsRepo = workAsRepo;
            _notiService = notiService;
        }
        public async Task<Work> CreateWorkAsync(AddWorkDto dto, ClaimsPrincipal userClaims)
        {
            var userId = int.Parse(userClaims.FindFirst("id")?.Value ?? throw new UnauthorizedAccessException("Invalid user."));
            var user = await _userRepo.GetUserByIdAsync(userId) ?? throw new KeyNotFoundException("User not found.");
            var role = user.Role?.RoleName ?? throw new InvalidOperationException("User role not defined.");

            var asset = await _assetRepo.GetAssetByIdAsync(dto.AssetID)
                ?? throw new KeyNotFoundException("Asset not found.");

            bool isAllowed = false;

            if (role == "GeneralManager")
            {
                isAllowed = true;
            }
            else if (role == "WarehouseManager")
            {
                if (asset.isInWarehouse == true && asset.AvailableQuantity > 0 && asset.WarehouseID.HasValue)
                {
                    var managedWarehouseIds = await _wareRepo.GetManagedWarehouseIdsAsync(userId);
                    if (managedWarehouseIds.Contains(asset.WarehouseID.Value))
                    {
                        isAllowed = true;
                    }
                }
            }
            else if (role == "AssetsManager")
            {
                    var assignments = await _assetRepo.GetAssignmentsByAssetIdAsync(asset.AssetID);

                    if (!dto.AssignedUserID.HasValue)
                    {
                        throw new InvalidOperationException("You need to parse the current owner of this asset");
                    }
                    else
                    {
                            var owner = await _userRepo.GetUserByIdAsync(dto.AssignedUserID.Value);
                            if(owner == null)
                            {
                                throw new KeyNotFoundException($"Cannot found any user with this id {dto.AssignedUserID.Value}");
                            }
                            bool isAssignedToCurrentUser = assignments.Any(a => a.UserID == owner.UserID);
                            if (isAssignedToCurrentUser)
                            {
                                isAllowed = true;
                            }
                            else
                            {
                                throw new InvalidOperationException($"This asset is not assign to this {owner.UserID}");
                            }
                    }
                
            }

            if (!isAllowed)
            {
                throw new UnauthorizedAccessException("You do not have permission to create work with this asset.");
            }
            if (role == "GeneralManager")
            {
                if (dto.AssignedStaffIds != null && dto.AssignedStaffIds.Any())
                {
                    foreach (var staffId in dto.AssignedStaffIds)
                    {
                        var isManaged = await _userRepo.IsManagedByAsync(userId, staffId);
                        if (!isManaged)
                        {
                            throw new UnauthorizedAccessException($"You are not authorized to assign user ID {staffId} or this ID doesn't exist.");
                        }
                        var staff = await _userRepo.GetUserByIdAsync(staffId);
                        if(staff.RoleID == 4)
                        {
                            if (!asset.WarehouseID.HasValue)
                            {
                                throw new InvalidOperationException("Asset is not currently assigned to any warehouse.");
                            }

                            var managedWarehouseIds = await _wareRepo.GetManagedWarehouseIdsAsync(staffId);
                            if (!managedWarehouseIds.Contains(asset.WarehouseID.Value))
                            {
                                throw new InvalidOperationException($"this warehouse manager does not manage this asset inside their warehouse");
                            }
                        }

                    }
                }
            }
            else
            {
                if (dto.AssignedStaffIds != null && dto.AssignedStaffIds.Any())
                {
                    foreach (var staffId in dto.AssignedStaffIds)
                    {
                        var isManaged = await _userRepo.IsManagedByAsync(userId, staffId);
                        if (!isManaged)
                        {
                            throw new UnauthorizedAccessException($"You are not authorized to assign user ID {staffId} or this ID doesn't exist.");
                        }

                    }
                }
            }
           

            var work = new Work
            {
                AssetID = dto.AssetID,
                Name = dto.Name,
                description = dto.Description,
                CreatedDate = DateTime.UtcNow,
                CreateBy = userId,
                Status = WorkStatus.New,
                DueDate = dto.DueDate,
                Assignments = new List<WorkAssigned>()
            };

            await _workRepo.AddWorkAsync(work);

            if (dto.AssignedStaffIds != null && dto.AssignedStaffIds.Any())
            {
                foreach (var staffId in dto.AssignedStaffIds)
                {
                    var assignment = new WorkAssigned
                    {
                        WorkID = work.WorkID,
                        UserID = staffId
                    };
                    await _workAsRepo.AssignUserToWorkAsync(assignment);
                    await _notiService.CreateNotificationOnWorkAssignedAsync(work, staffId);
                }
            }

            return work;
        }


        public async Task<List<Work>> GetAllWorksAsync(ClaimsPrincipal userClaims)
        {
            List<Work> list = null;
            var userId = int.Parse(userClaims.FindFirst("id").Value);
            if (userClaims.IsInRole("GeneralManager"))
            {
                list = await _workRepo.GetAllWorksCreatedAsync();
            }
            if(userClaims.IsInRole("WarehouseManager") || userClaims.IsInRole("AssetsManager"))
            {
                list = await _workRepo.GetWorksCreatedByManagerAsync(userId);
            }
            if(userClaims.IsInRole("Staff")|| userClaims.IsInRole("TechnicalStaff"))
            {
                list = await _workRepo.GetListWorkAssigned(userId);
            }
            if(!list.Any() || list == null)
            {
                throw new KeyNotFoundException("Cannot found any request.");
            }
            return list;
        }

        public async Task<Work> GetWorkByIdAsync(int id,ClaimsPrincipal userClaims)
        {
            var work = await _workRepo.GetWorkByIdAsync(id);
            var userId = int.Parse(userClaims.FindFirst("id").Value);
            if (work == null)
            {
                throw new KeyNotFoundException("Cannot found any work");
            }
            if (userClaims.IsInRole("WarehouseManager") || userClaims.IsInRole("AssetsManager"))
            {
                if(work.CreateBy != userId)
                {
                    throw new UnauthorizedAccessException("You are not allow to view this work");
                }
                return work;
            }
            if (userClaims.IsInRole("Staff") || userClaims.IsInRole("TechnicalStaff"))
            {
                var workId = await _workRepo.GetWorkIdsAssignedToStaff(userId);
                if (!workId.Contains(id))
                {
                    throw new KeyNotFoundException("Cannot found the work");
                }
                return work;
            }
            return work;
        }

        public async Task<Work> UpdateWorkAsync(int workId, UpdateWorkDto dto, ClaimsPrincipal userClaims)
        {
            var userId = int.Parse(userClaims.FindFirst("id")?.Value ?? throw new UnauthorizedAccessException("Invalid user."));
            var user = await _userRepo.GetUserByIdAsync(userId) ?? throw new KeyNotFoundException("User not found.");
            var role = user.Role?.RoleName ?? throw new InvalidOperationException("User role not defined.");

            var work = await _workRepo.GetWorkByIdAsync(workId)
                ?? throw new KeyNotFoundException("Work not found.");
            if (work.Assignments == null)
            {
                throw new Exception("work.Assignments is null");
            }
            if (role == "Staff" || role == "TechnicalStaff")
            {
                bool isAssigned = work.Assignments.Any(a => a.UserID == userId);
                if (!isAssigned)
                {
                    throw new UnauthorizedAccessException("You are not assigned to this work and cannot update it.");
                }
                if (dto.Status.HasValue)
                {
                    work.Status = dto.Status.Value;
                    await _workRepo.UpdateWorkAsync(work);
                    await _workRepo.SaveChangeAsync();
                    return work;
                }
                else
                {
                    throw new UnauthorizedAccessException("Staff can only update the status of the work.");
                }
            }

            if (work.CreateBy != userId)
                throw new UnauthorizedAccessException("You can only update your own work.");

            if (work.Status != WorkStatus.New)
                throw new InvalidOperationException("Only pending works can be updated.");

            var asset = await _assetRepo.GetAssetByIdAsync(work.AssetID)
                ?? throw new KeyNotFoundException("Current asset not found.");
         

            if (dto.AssetID.HasValue && dto.AssetID != work.AssetID)
            {
                asset = await _assetRepo.GetAssetByIdAsync(dto.AssetID.Value)
                    ?? throw new KeyNotFoundException("New asset not found.");

                bool allowed = false;

                if (role == "GeneralManager")
                {
                    allowed = true;
                }
                else if (role == "WarehouseManager")
                {
                    if (asset.isInWarehouse == true && asset.AvailableQuantity > 0 && asset.WarehouseID.HasValue)
                    {
                        var managedWarehouseIds = await _wareRepo.GetManagedWarehouseIdsAsync(userId);
                        if (managedWarehouseIds.Contains(asset.WarehouseID.Value))
                        {
                            allowed = true;
                        }
                    }
                }
                else if (role == "AssetsManager")
                {
                    if (asset.isInWarehouse == false)
                    {
                        var assignments = await _assetRepo.GetAssignmentsByAssetIdAsync(asset.AssetID);

                        if (!dto.AssignedUserID.HasValue)
                        {
                            throw new InvalidOperationException("You need to parse the current owner of this asset");
                        }
                        else
                        {
                            if (dto.AssignedUserID.Value == userId)
                            {
                                throw new InvalidOperationException("You cannot create work with your own asset");
                            }
                            else
                            {
                                var owner = await _userRepo.GetUserByIdAsync(dto.AssignedUserID.Value);
                                if (owner == null)
                                {
                                    throw new KeyNotFoundException($"Cannot found any user with this id {dto.AssignedUserID.Value}");
                                }
                                bool isAssignedToCurrentUser = assignments.Any(a => a.UserID == owner.UserID);
                                if (isAssignedToCurrentUser)
                                {
                                    allowed = true;
                                }
                                else
                                {
                                    throw new InvalidOperationException($"This asset is not assign to this {owner.UserID}");
                                }
                            }
                        }
                    }
                }

                if (!allowed)
                    throw new UnauthorizedAccessException("You cannot assign this new asset based on your role and rules.");

                work.AssetID = dto.AssetID.Value;
            }

            if (!string.IsNullOrWhiteSpace(dto.Name) && dto.Name != work.Name)
                work.Name = dto.Name;

            if (!string.IsNullOrWhiteSpace(dto.Description) && dto.Description != work.description)
                work.description = dto.Description;

            if (dto.DueDate.HasValue && dto.DueDate.Value != work.DueDate)
                work.DueDate = dto.DueDate.Value;

            await _workRepo.UpdateWorkAsync(work);

            if (dto.AssignedStaffIds != null)
            {
                var currentStaffIds = work.Assignments.Select(w => w.UserID).ToList() ?? new List<int>();
                var newStaffIds = dto.AssignedStaffIds;

                var assignmentsToRemove = work.Assignments
                    .Where(a => !newStaffIds.Contains(a.UserID))
                    .ToList();

                var staffIdsToAdd = newStaffIds.Except(currentStaffIds);

              
                foreach (var staffId in staffIdsToAdd)
                {
                 
                    var isManaged = await _userRepo.IsManagedByAsync(userId, staffId);
                    if (!isManaged)
                    {
                        throw new UnauthorizedAccessException($"You are not allowed to assign user ID {staffId} (Not managed by you).");
                    }

                    if (role == "GeneralManager")
                    {
                        var staff = await _userRepo.GetUserByIdAsync(staffId);
                       
                        if (staff != null && staff.RoleID == 4)
                        {
                            if (!asset.WarehouseID.HasValue)
                            {
                                throw new InvalidOperationException("Asset is not currently assigned to any warehouse.");
                            }
                            var managedWarehouseIds = await _wareRepo.GetManagedWarehouseIdsAsync(staffId);
                            if (!managedWarehouseIds.Contains(asset.WarehouseID.Value))
                            {
                                throw new InvalidOperationException($"Warehouse Manager (ID {staffId}) does not manage the warehouse containing this asset.");
                            }
                        }
                    }
                }

                foreach (var assignment in assignmentsToRemove)
                {
                    await _workAsRepo.RemoveUserFromWorkAsync(assignment);
                }

                foreach (var staffId in staffIdsToAdd)
                {
                    var assignment = (new WorkAssigned
                    {
                        WorkID = workId,
                        UserID = staffId
                    });
                    await _workAsRepo.AssignUserToWorkAsync(assignment);
                    await _notiService.CreateNotificationOnWorkAssignedAsync(work, staffId);
                }
            }
            await _workRepo.SaveChangeAsync();
           
            return work;
        }

        public async Task<DeletedWork> DeleteWorkAsync(int workId, ClaimsPrincipal userClaims, string deletedBy)
        {
            var userId = int.Parse(userClaims.FindFirst("id")?.Value ?? "0");

            var work = await _workRepo.GetWorkByIdAsync(workId)
                       ?? throw new KeyNotFoundException("Work not found.");

            if (work.CreateBy != userId)
                throw new UnauthorizedAccessException("You can only delete work you created.");

            if (work.Status != WorkStatus.New)
                throw new InvalidOperationException("Only work with status 'New' can be deleted.");

            if (work.Assignments != null && work.Assignments.Any())
            {
                var deletedAssignments = work.Assignments.Select(a => new DeletedWorkAssigned
                {
                    ID = a.ID,
                    WorkID = a.WorkID,
                    UserID = a.UserID,
                    DeletedAt = DateTime.UtcNow,
                    DeletedBy = deletedBy
                }).ToList();

                await _storedDbContext.DeletedWorkAssigneds.AddRangeAsync(deletedAssignments);
            }

            var deletedWork = new DeletedWork
            {
                WorkID = work.WorkID,
                Name = work.Name,
                description = work.description,
                DueDate = work.DueDate,
                AssetID = work.AssetID,
                CreateBy = work.CreateBy,
                CreatedDate = work.CreatedDate,
                DeletedAt = DateTime.UtcNow,
                DeletedBy = deletedBy
            };
            await _workAsRepo.RemoveAllAssignmentsFromWorkAsync(work.WorkID);
            await _storedDbContext.DeletedWorks.AddAsync(deletedWork);
            await _storedDbContext.SaveChangesAsync();
            await _workRepo.DeleteWorkAsync(work);
            return deletedWork;
        }

        public async Task<List<Work>> GetListWorkAssignedForUser(ClaimsPrincipal userClaims)
        {
            var userId = int.Parse(userClaims.FindFirst("id").Value);
            if(userId == null)
            {
                throw new UnauthorizedAccessException("You do not have access to this");
            }
            var list = await _workRepo.GetWorksAssignedToUserAsync(userId);
            if(list == null || !list.Any())
            {
                throw new KeyNotFoundException("No Tasks was assigned");
            }
            return list;
        }

        public async Task<Work> GetAssignedWorkByIdForUserAsync(int workId, ClaimsPrincipal userClaims)
        {
            var userId = int.Parse(userClaims.FindFirst("id").Value);
            if (userId == null)
            {
                throw new UnauthorizedAccessException("You do not have access to this");
            }
            var work = await _workRepo.GetAssignedWorkByIdForUserAsync(workId, userId);
            if(work == null)
            {
                throw new KeyNotFoundException("No Task was found");
            }
            return work;
        }
    }
}
