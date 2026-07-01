using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using Azure.Core;
using Capstone.Models;
using Capstone1.DTOs;
using Capstone1.Repositories;
using Microsoft.IdentityModel.Tokens;

namespace Capstone1.Services
{
    public class RequestReportService : IRequestReportService
    {
        private readonly IRequestReportRepository _requestReportRepo;
        private readonly IAssetRepository _assetRepository;
        private readonly IWarehouseRepository _wareRepo;
        private readonly IUserRepository _userRepository;
        private readonly StoredDbContext _storedDbContext;
        private readonly IRequestApprovalRepository _approvalRepo;
        private readonly INotificationService _notiService;

        public RequestReportService(IRequestReportRepository requestReportRepo, IAssetRepository assetRepository, IWarehouseRepository wareRepo, IUserRepository userRepository, StoredDbContext storedDbContext, IRequestApprovalRepository approval, INotificationService noti)
        {
            _requestReportRepo = requestReportRepo;
            _assetRepository = assetRepository;
            _wareRepo = wareRepo;
            _userRepository = userRepository;
            _storedDbContext = storedDbContext;
            _approvalRepo = approval;
            _notiService = noti;
        }

        public async Task<RequestReportForm> CreateRequestReportForAssetInWarehouse(AddRequestReportDto requestDto, ClaimsPrincipal userClaims)
        {
            var asset = await _assetRepository.GetAssetByIdAsync(requestDto.AssetID)
               ?? throw new KeyNotFoundException("Asset not found.");

            var userId = int.Parse(userClaims.FindFirst("id").Value);
            var user = await _userRepository.GetUserByIdAsync(userId)
                ?? throw new KeyNotFoundException("User not found.");

            if (asset.isInWarehouse == false || !asset.WarehouseID.HasValue)
                throw new InvalidOperationException("Asset is not in warehouse.");
            if (!user.ManagerID.HasValue)
                throw new UnauthorizedAccessException("You are not manage by any warehouse manager");
            
            var manager = await _userRepository.GetUserByIdAsync(user.ManagerID.Value)
            ?? throw new UnauthorizedAccessException("Cannot found your manager");

            if (manager.Role?.RoleName != "WarehouseManager")
                throw new UnauthorizedAccessException("Your manager is not a warehouse manager.");

            var managedWarehouseIds = await _wareRepo.GetManagedWarehouseIdsAsync(manager.UserID);
            if (!managedWarehouseIds.Contains(asset.WarehouseID.Value))
                throw new UnauthorizedAccessException("Your manager do not manage this warehouse.");

            if(asset.AvailableQuantity <= 0)
            {
                throw new InvalidOperationException("There isn't any asset left in warehouse.");
            }

            var request = new RequestReportForm
            {
                AssetID = requestDto.AssetID,
                CreatedBy = userId,
                CreatedDate = DateTime.UtcNow,
                Type = requestDto.Type,
                Description = requestDto.Description,
                CurrentStatus = RequestStatus.Submitted,
                CurrentStage = requestDto.Type != RequestType.Report ? "Awaiting for Approval" : "null",
                WarehouseID = asset.WarehouseID
            };

            asset.Status = MapRequestTypeToAssetStatus(requestDto.Type);
            await _assetRepository.UpdateAssetAsync(asset);
            await _requestReportRepo.AddRequestReportAsync(request);
            await _notiService.CreateNotificationOnNewRequestAsync(request);

            return request;

        }
        public async Task<RequestReportForm> CreateRequestReport(AddRequestReportDto requestDto, ClaimsPrincipal userClaims)
        {
            var userId = int.Parse(userClaims.FindFirst("id")?.Value ?? "0");
            var asset = await _assetRepository.GetAssetByIdAsync(requestDto.AssetID)
                ?? throw new KeyNotFoundException("Asset not found.");

            var assignedAssets = await _assetRepository.GetAssignmentsByAssetIdAsync(requestDto.AssetID);
            var userAssignment = assignedAssets.FirstOrDefault(a => a.UserID == userId && a.Status == AssetStatus.In_use);

            if (userAssignment == null)
                throw new UnauthorizedAccessException("You do not own this asset.");

            bool isGM = userClaims.IsInRole("GeneralManager");

            var request = new RequestReportForm
            {
                AssetID = requestDto.AssetID,
                CreatedBy = userId,
                CreatedDate = DateTime.UtcNow,
                Type = requestDto.Type,
                Description = requestDto.Description,
                WarehouseID = null
            };

            if (isGM && requestDto.Type != RequestType.Report)
            {
                request.CurrentStatus = RequestStatus.Submitted;
                request.CurrentStage = "Awaiting for Approval";
            }
            else
            {
                request.CurrentStatus = RequestStatus.Submitted;
                request.CurrentStage = (requestDto.Type != RequestType.Report) ? "Awaiting for Approval" : "null";
            }

            await _requestReportRepo.AddRequestReportAsync(request);
            await _notiService.CreateNotificationOnNewRequestAsync(request);
            return request;
        }

        public async Task<RequestReportForm> RequestWarehouseDeletionAsync(WarehouseDeleteRequestDto dto, ClaimsPrincipal userClaims)
        {
            var userId = int.Parse(userClaims.FindFirst("id")?.Value ?? "0");

            var warehouse = await _wareRepo.GetWarehouseByIdAsync(dto.WarehouseID);
            if (warehouse == null)
                throw new KeyNotFoundException("Warehouse not found");

            var managedIds = await _wareRepo.GetManagedWarehouseIdsAsync(userId);
            if (!managedIds.Contains(dto.WarehouseID))
                throw new UnauthorizedAccessException("You do not manage this warehouse");


            var request = new RequestReportForm
            {
                WarehouseID = dto.WarehouseID,
                CreatedBy = userId,
                CreatedDate = DateTime.UtcNow,
                Type = RequestType.WarehouseDelete,
                CurrentStatus = RequestStatus.Submitted,
                CurrentStage = "Awaiting GM Approval",
                Description = dto.Reason
            };

            await _requestReportRepo.AddRequestReportAsync(request);
            await _notiService.CreateNotificationOnNewRequestAsync(request);
            return request;
        }

        //public async Task<RequestReportForm> UpdateNormalRequestAsync(int id, UpdateRequestReportDto dto, ClaimsPrincipal userClaims)
        //{
        //    var userId = int.Parse(userClaims.FindFirst("id")?.Value);
        //    var request = await _requestReportRepo.GetRequestReportFromIdAsync(id)
        //            ?? throw new KeyNotFoundException("Request not found.");

        //    if (request.CreatedBy != userId)
        //        throw new UnauthorizedAccessException("You are not allowed to update this request.");

        //    if (request == null)
        //        throw new KeyNotFoundException("Request not found.");

        //    if (request.CurrentStatus != RequestStatus.Submitted)
        //        throw new InvalidOperationException("Only requests with status 'Submitted' can be updated.");

        //    int assetIdToUse = (int)(dto.AssetID ?? request.AssetID);
        //    var asset = await _assetRepository.GetAssetByIdAsync(assetIdToUse)
        //               ?? throw new KeyNotFoundException("Asset not found.");

        //    if (request.WarehouseID != null)
        //    {

        //        if (dto.AssetID.HasValue && dto.AssetID != request.AssetID)
        //        {
        //            asset = await _assetRepository.GetAssetByIdAsync(dto.AssetID.Value)
        //                       ?? throw new KeyNotFoundException("Asset not found.");
        //            var user = await _userRepository.GetUserByIdAsync(userId)
        //            ?? throw new KeyNotFoundException("User not found.");

        //            if (asset.isInWarehouse == false || !asset.WarehouseID.HasValue)
        //                throw new InvalidOperationException("Asset is not in warehouse.");
        //            if (!user.ManagerID.HasValue)
        //                throw new UnauthorizedAccessException("You are not manage by any warehouse manager");

        //            var manager = await _userRepository.GetUserByIdAsync(user.ManagerID.Value)
        //            ?? throw new UnauthorizedAccessException("Cannot found your manager");

        //            if (manager.Role?.RoleName != "WarehouseManager")
        //                throw new UnauthorizedAccessException("Your manager is not a warehouse manager.");

        //            var managedWarehouseIds = await _wareRepo.GetManagedWarehouseIdsAsync(manager.UserID);
        //            if (!managedWarehouseIds.Contains(asset.WarehouseID.Value))
        //                throw new UnauthorizedAccessException("Your manager do not manage this warehouse.");
        //            if (asset.AvailableQuantity <= 0)
        //            {
        //                throw new InvalidOperationException("There isn't any asset left in warehouse.");
        //            }

        //            request.AssetID = dto.AssetID.Value;
        //            request.WarehouseID = asset.WarehouseID;
        //        }

        //        if (dto.Type.HasValue && dto.Type != request.Type)
        //        {
        //            request.Type = dto.Type.Value;
        //            asset.Status = MapRequestTypeToAssetStatus(dto.Type.Value);
        //        }
        //        if (!string.IsNullOrWhiteSpace(dto.Description) && dto.Description != request.Description)
        //            request.Description = dto.Description;


        //    }
        //    else
        //    {
        //        if (dto.AssetID.HasValue && dto.AssetID != request.AssetID)
        //        {
        //            var assignedAssets = await _assetRepository.GetAssignmentsByAssetIdAsync(dto.AssetID.Value);
        //            var userAssignment = assignedAssets.FirstOrDefault(a => a.UserID == userId && a.Status == AssetStatus.In_use);

        //            if (userAssignment == null)
        //                throw new UnauthorizedAccessException("You do not own this asset.");

        //            request.AssetID = dto.AssetID.Value;
        //        }

        //        if (dto.Type.HasValue && dto.Type != request.Type)
        //        {
        //            request.Type = dto.Type.Value;
        //            asset.Status = MapRequestTypeToAssetStatus(dto.Type.Value);
        //        }
        //        if (!string.IsNullOrWhiteSpace(dto.Description) && dto.Description != request.Description)
        //            request.Description = dto.Description;
        //    }

        //    await _requestReportRepo.UpdateRequestReportAsync(request);
        //    return request;
        //}

        public async Task<RequestReportForm> UpdateNormalRequestAsync(int id, UpdateRequestReportDto dto, ClaimsPrincipal userClaims)
        {
            var userId = int.Parse(userClaims.FindFirst("id")?.Value);
            var request = await _requestReportRepo.GetRequestReportFromIdAsync(id)
                    ?? throw new KeyNotFoundException("Request not found.");

            if (request.CreatedBy != userId)
                throw new UnauthorizedAccessException("You are not allowed to update this request.");

            if (request.CurrentStatus != RequestStatus.Submitted)
                throw new InvalidOperationException("Only requests with status 'Submitted' can be updated.");

            int assetIdToUse = (int)(dto.AssetID ?? request.AssetID);
            var asset = await _assetRepository.GetAssetByIdAsync(assetIdToUse)
                        ?? throw new KeyNotFoundException("Asset not found.");

            if (request.WarehouseID != null)
            {
                if (dto.AssetID.HasValue && dto.AssetID != request.AssetID)
                {
                    var user = await _userRepository.GetUserByIdAsync(userId)
                               ?? throw new KeyNotFoundException("User not found.");

                    if (asset.isInWarehouse == false || !asset.WarehouseID.HasValue)
                        throw new InvalidOperationException("Asset is not in warehouse.");

                    if (!user.ManagerID.HasValue)
                        throw new UnauthorizedAccessException("You are not managed by any warehouse manager.");

                    var manager = await _userRepository.GetUserByIdAsync(user.ManagerID.Value)
                                  ?? throw new UnauthorizedAccessException("Cannot find your manager.");

                    if (manager.Role?.RoleName != "WarehouseManager")
                        throw new UnauthorizedAccessException("Your manager is not a warehouse manager.");

                    var managedWarehouseIds = await _wareRepo.GetManagedWarehouseIdsAsync(manager.UserID);
                    if (!managedWarehouseIds.Contains(asset.WarehouseID.Value))
                        throw new UnauthorizedAccessException("Your manager does not manage this warehouse.");

                    if (asset.AvailableQuantity <= 0)
                        throw new InvalidOperationException("There isn't any asset left in warehouse.");

                    request.AssetID = dto.AssetID.Value;
                    request.WarehouseID = asset.WarehouseID;
                }
            }
            else
            {
                if (dto.AssetID.HasValue && dto.AssetID != request.AssetID)
                {
                    var assignedAssets = await _assetRepository.GetAssignmentsByAssetIdAsync(dto.AssetID.Value);
                    var userAssignment = assignedAssets.FirstOrDefault(a => a.UserID == userId && a.Status == AssetStatus.In_use);

                    if (userAssignment == null)
                        throw new UnauthorizedAccessException("You do not own this asset.");

                    request.AssetID = dto.AssetID.Value;
                }
            }

            bool isAssetStatusChanged = false;
            if (dto.Type.HasValue && dto.Type != request.Type)
            {
                request.Type = dto.Type.Value;
                asset.Status = MapRequestTypeToAssetStatus(dto.Type.Value);
                isAssetStatusChanged = true;
            }

            if (!string.IsNullOrWhiteSpace(dto.Description) && dto.Description != request.Description)
            {
                request.Description = dto.Description;
            }

            await _requestReportRepo.UpdateRequestReportAsync(request);

            if (isAssetStatusChanged)
            {
                await _assetRepository.UpdateAssetAsync(asset);
            }

            return request;
        }


        public async Task<RequestReportForm> UpdateWarehouseLocationRequestAsync(int requestId, UpdateWarehouseLocationRequestDto dto, ClaimsPrincipal userClaims)
        {
            var userId = int.Parse(userClaims.FindFirst("id")?.Value);
            var request = await _requestReportRepo.GetRequestReportFromIdAsync(requestId);
            if (request.CreatedBy != userId)
            {
                throw new UnauthorizedAccessException("You are not allowed to update this request.");
            }
            if (request == null)
                throw new KeyNotFoundException("Request not found.");

            if (request.Type != RequestType.WarehouseLocationChange)
                throw new InvalidOperationException("This request is not for warehouse location change.");

            if (request.CurrentStatus != RequestStatus.Submitted)
                throw new InvalidOperationException("Only requests with status 'Submitted' can be updated.");

            Warehouse warehouse = null;
            if (dto.WarehouseID.HasValue && dto.WarehouseID != request.WarehouseID) {
                 warehouse = await _wareRepo.GetWarehouseByIdAsync(dto.WarehouseID.Value);
                if(warehouse == null)
                {
                    throw new InvalidOperationException("Warehouse not found");
                }

                var managedIds = await _wareRepo.GetManagedWarehouseIdsAsync(userId);
                if (!managedIds.Contains(dto.WarehouseID.Value))
                    throw new UnauthorizedAccessException("You do not manage this warehouse");

                request.WarehouseID = dto.WarehouseID.Value;
            }

            var newLat = dto.NewLatitude ?? request.NewLatitude;
            var newLong = dto.NewLongitude ?? request.NewLongitude;
            var fromLat = request.Warehouse?.Latitude ?? 0;
            var fromLong = request.Warehouse?.Longitude ?? 0;
            string reason;
           
            if (!string.IsNullOrWhiteSpace(dto.Reason))
            {
                reason = dto.Reason;
            }
            else
            {
                var desc = request.Description;
                var reasonIndex = desc?.IndexOf("Reason: ");
                if (reasonIndex != null && reasonIndex >= 0)
                {
                    reason = desc.Substring(reasonIndex.Value + 8).Trim();
                }
                else
                {
                    reason = "No reason provided";
                }
            }
            request.NewLatitude = newLat;
            request.NewLongitude = newLong;
            request.Description = $"Request to change location from Lat {fromLat}, Long {fromLong} " +
                                $"to: Lat {newLat}, Long {newLong}. Reason: {dto.Reason}";

            await _requestReportRepo.UpdateRequestReportAsync(request);
            return request;
        }

        public async Task<RequestReportForm> UpdateWarehouseDeleteRequestAsync(int id, UpdateWarehouseDeleteDto dto, ClaimsPrincipal userClaims)
        {
            var userId = int.Parse(userClaims.FindFirst("id").Value);
            var request = await _requestReportRepo.GetRequestReportFromIdAsync(id);
            if (request.CreatedBy != userId)
            {
                throw new UnauthorizedAccessException($"You are not allowed to update this request.");
            }
            if (request == null || request.Type != RequestType.WarehouseDelete)
                throw new InvalidOperationException("Request not found or type mismatch.");

            if (request.CurrentStatus != RequestStatus.Submitted)
                throw new InvalidOperationException("Only requests with status 'Submitted' can be updated.");

           if(dto.WarehouseID.HasValue && dto.WarehouseID != request.WarehouseID)
            {
                var warehouse = await _wareRepo.GetWarehouseByIdAsync(dto.WarehouseID.Value);

                var managedIds = await _wareRepo.GetManagedWarehouseIdsAsync(userId);
                if (!managedIds.Contains(dto.WarehouseID.Value))
                    throw new UnauthorizedAccessException("You do not manage this warehouse");

                if (warehouse == null) {
                    throw new InvalidOperationException("Warehouse not found");
                }
                request.WarehouseID = dto.WarehouseID;
            }
            if (!string.IsNullOrEmpty(dto.Reason))
            {
                request.Description = dto.Reason;
            }

            await _requestReportRepo.UpdateRequestReportAsync(request);
            return request;
        }

        public async Task<List<RequestReportForm>> GetStaffRequestList(ClaimsPrincipal userClaims)
        {
            var userId = int.Parse(userClaims.FindFirst("id")?.Value ?? throw new KeyNotFoundException("User ID claim not found."));

            List<RequestReportForm> list = null;

            if (userClaims.IsInRole("GeneralManager"))
            {
                list = await _requestReportRepo.GetListRequestforManager(userId, "GeneralManager");
            }
            else if (userClaims.IsInRole("WarehouseManager"))
            {
                list = await _requestReportRepo.GetListRequestforManager(userId, "WarehouseManager");
            }
            else if (userClaims.IsInRole("AssetsManager"))
            {
                list = await _requestReportRepo.GetListRequestforManager(userId, "AssetsManager");
            }

            if (list == null || !list.Any())
            {
                throw new KeyNotFoundException("No request found.");
            }

            return list;
        }


        public async Task<RequestReportForm> GetRequestReportById(int requestId, ClaimsPrincipal userClaims)
        {
            var request = await _requestReportRepo.GetRequestReportFromIdAsync(requestId);
            if (request == null)
                throw new KeyNotFoundException("Request not found.");

            var userId = int.Parse(userClaims.FindFirst("id")?.Value ?? throw new KeyNotFoundException("User ID claim not found."));
            var user = await _userRepository.GetUserByIdAsync(userId) ?? throw new KeyNotFoundException("User not found.");
            var role = user.Role?.RoleName;

            switch (role)
            {
                case "GeneralManager":
                    var rqe = await _userRepository.GetUserByIdAsync(request.CreatedBy);
                    if (request.CreatedBy != userId)
                    {
                        if (rqe.ManagerID != userId)
                        {
                            throw new UnauthorizedAccessException("You cannot view this request");
                        }
                    }
                    return request;

                case "WarehouseManager":
                    if (request.CreatedBy == userId)
                    {
                        return request;
                    }
                    if (request.WarehouseID != null)
                    {
                        var managedStaffIds = await _requestReportRepo.GetStaffManageByManagerId(userId);
                        if (managedStaffIds.Contains(request.CreatedBy))
                            return request;
                    }
                    throw new UnauthorizedAccessException("You are not allowed to view this request.");

                case "AssetsManager":
                    if (request.CreatedBy == userId)
                    {
                        return request;
                    }
                        if (request.WarehouseID == null)
                    {
                        var creator = await _userRepository.GetUserByIdAsync(request.CreatedBy);
                        if (creator.RoleID != 2 && creator.RoleID != 4)
                        {
                            return request;
                        }
                    }
                    throw new UnauthorizedAccessException("You are not allowed to view this request.");

                case "Staff":
                case "TechnicalStaff":
                    if (request.CreatedBy == userId)
                        return request;
                    throw new UnauthorizedAccessException("You are not allowed to view this request.");

                default:
                    throw new UnauthorizedAccessException("Invalid role.");
            }
        }


        public async Task<List<RequestReportForm>> GetCreatedRequestList(int id)
        {
            var list = await _requestReportRepo.GetListReportRequestForRequestorAsync(id);
            if (!list.Any() || list == null)
            {
                throw new KeyNotFoundException("No request found");
            }
            return list;
        }

        public async Task<DeletedRequestReportForm> DeleteRequestIfSubmittedByUserAsync(int requestId, int userId, string deletedBy)
        {
            var request = await _requestReportRepo.GetRequestReportFromIdAsync(requestId);
            if (request == null)
                throw new KeyNotFoundException("Request not found.");

            if (request.CreatedBy != userId)
                throw new UnauthorizedAccessException("You can only delete your own requests.");

            if (request.CurrentStatus != RequestStatus.Submitted)
                throw new InvalidOperationException("Only 'Submitted' requests can be deleted.");

            var deletedRequest = new DeletedRequestReportForm
            {
                RequestID = request.RequestID,
                AssetID = request.AssetID,
                WarehouseID = request.WarehouseID,
                NewLatitude = request.NewLatitude,
                NewLongitude = request.NewLongitude,
                CreatedBy = request.CreatedBy,
                CreatedDate = request.CreatedDate,
                CurrentStatus = request.CurrentStatus,
                CurrentStage = request.CurrentStage,
                Type = request.Type,
                Description = request.Description,
                DeletedAt = DateTime.UtcNow,
                DeletedBy = deletedBy
            };

            await _storedDbContext.DeletedRequestReportForms.AddAsync(deletedRequest);
            await _storedDbContext.SaveChangesAsync();

            await _requestReportRepo.RemoveRequestReportAsync(request);
            return deletedRequest;
        }


        private AssetStatus MapRequestTypeToAssetStatus(RequestType type)
        {
            return type switch
            {
                RequestType.Broken => AssetStatus.Broken,
                RequestType.Recall => AssetStatus.Recall,
                RequestType.Lost => AssetStatus.Lost,
                _ => AssetStatus.Normal
            };
        }

        public async Task<RequestReportForm> RequestWarehouseLocationChangeAsync(WarehouseLocationRequestChangeDto dto, ClaimsPrincipal userClaims)
        {
            var userId = int.Parse(userClaims.FindFirst("id")?.Value);

            var warehouse = await _wareRepo.GetWarehouseByIdAsync(dto.WarehouseID);
            if (warehouse == null)
                throw new KeyNotFoundException("Warehouse not found.");

            var managedIds = await _wareRepo.GetManagedWarehouseIdsAsync(userId);

            if (!managedIds.Contains(dto.WarehouseID))
                throw new UnauthorizedAccessException("You do not manage this warehouse");

            var newLat = dto.NewLatitude;
            var newLong = dto.NewLongitude;

            var description = $"Request to change location from Lat {warehouse.Latitude}, Long {warehouse.Longitude} " +
                              $"to Lat {newLat}, Long {newLong}. Reason: {dto.Reason ?? "No reason provided"}";

            var request = new RequestReportForm
            {
                WarehouseID = dto.WarehouseID,
                CreatedBy = userId,
                CreatedDate = DateTime.UtcNow,
                Type = RequestType.WarehouseLocationChange,
                CurrentStatus = RequestStatus.Submitted,
                CurrentStage = "Awaiting GM Approval",
                NewLatitude = newLat,
                NewLongitude = newLong,
                Description = description
            };

            await _requestReportRepo.AddRequestReportAsync(request);
            await _notiService.CreateNotificationOnNewRequestAsync(request);

            return request;
        }

        //Get pending request list for manager
        public async Task<List<RequestReportForm>> GetPendingApprovalsForManagerAsync(ClaimsPrincipal user)
        {
            var userId = int.Parse(user.FindFirst("id").Value);
            var role = user.FindFirst(ClaimTypes.Role).Value;

            var allManagedRequests = await _requestReportRepo.GetListRequestforManager(userId, role);

            var pendingRequests = allManagedRequests
                .Where(r => r.Type != RequestType.Report && r.CurrentStatus == RequestStatus.Submitted)
                .ToList();

            return pendingRequests;
        }

        public async Task<RequestApproval> ProcessApprovalAsync(ProcessApprovalDto dto, ClaimsPrincipal user)
        {
            var approverId = int.Parse(user.FindFirst("id").Value);
            var approverRole = user.FindFirst(ClaimTypes.Role).Value;

            var request = await _requestReportRepo.GetRequestReportFromIdAsync(dto.RequestID)
                ?? throw new KeyNotFoundException("Request not found.");

            if (request.CurrentStatus != RequestStatus.Submitted)
            {
                throw new InvalidOperationException("This request has already been processed.");
            }

            //do manager manage the requestor?? (tu tu tinh)
            //Chi General manager moi duoc phep duyet tat ca yeu cau
            //Con lai chi duoc duyet nhan vien ma ho quan ly truc tiep
            if (approverRole != "GeneralManager")
            {
                var isManagedByThisManager = await _userRepository.IsManagedByAsync(approverId, request.CreatedBy);

                if (!isManagedByThisManager)
                {
                    throw new UnauthorizedAccessException("You can only approve requests from staff you directly manage.");
                }
            }
            var approvalRecord = new RequestApproval
            {
                RequestID = dto.RequestID,
                ApproveBy = approverId,
                Role = approverRole,
                Status = dto.NewStatus,
                Comment = dto.Comment,
                ApprovedRejectedDate = DateTime.UtcNow
            };

            await _approvalRepo.AddApprovalAsync(approvalRecord); 

            request.CurrentStatus = dto.NewStatus;
            request.CurrentStage = $"Processed by {approverRole}";
            await _requestReportRepo.UpdateRequestReportAsync(request);
            await _notiService.CreateNotificationOnRequestProcessedAsync(approvalRecord);

            return approvalRecord;
        }
    }
}
