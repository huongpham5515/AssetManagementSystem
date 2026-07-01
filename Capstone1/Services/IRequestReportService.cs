using System.Security.Claims;
using Capstone.Models;
using Capstone1.DTOs;

namespace Capstone1.Services
{
    public interface IRequestReportService
    {
        Task<RequestReportForm> CreateRequestReport(AddRequestReportDto requestDto, ClaimsPrincipal userClaims);
        Task<RequestReportForm> RequestWarehouseDeletionAsync(WarehouseDeleteRequestDto dto, ClaimsPrincipal userClaims);
        Task<RequestReportForm> RequestWarehouseLocationChangeAsync(WarehouseLocationRequestChangeDto dto, ClaimsPrincipal userClaims);
        Task<RequestReportForm> UpdateNormalRequestAsync(int id, UpdateRequestReportDto dto, ClaimsPrincipal userClaims);
        Task<RequestReportForm> UpdateWarehouseLocationRequestAsync(int id, UpdateWarehouseLocationRequestDto dto, ClaimsPrincipal userClaims);
        Task<RequestReportForm> UpdateWarehouseDeleteRequestAsync(int id, UpdateWarehouseDeleteDto dto, ClaimsPrincipal userClaims);
        Task<List<RequestReportForm>> GetStaffRequestList(ClaimsPrincipal userClaims);

        Task<RequestReportForm> GetRequestReportById(int id, ClaimsPrincipal userClaims);

        Task<List<RequestReportForm>> GetCreatedRequestList(int id);
        Task<DeletedRequestReportForm> DeleteRequestIfSubmittedByUserAsync(int requestId, int userId, string deletedBy);

        Task<RequestReportForm> CreateRequestReportForAssetInWarehouse(AddRequestReportDto requestDto, ClaimsPrincipal userClaims);

        Task<List<RequestReportForm>> GetPendingApprovalsForManagerAsync(ClaimsPrincipal user);

        Task<RequestApproval> ProcessApprovalAsync(ProcessApprovalDto dto, ClaimsPrincipal user);

    }
}
