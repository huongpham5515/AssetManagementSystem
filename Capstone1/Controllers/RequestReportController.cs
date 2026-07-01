using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Capstone1.Services;
using Capstone1.DTOs;
using Microsoft.AspNetCore.Authorization;
using Capstone.Models;
using Azure.Core;

namespace Capstone1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RequestReportController : ControllerBase
    {
        private readonly IRequestReportService _requestReportService;
        //private readonly INotificationService _notiService;

        public RequestReportController(IRequestReportService requestReportService, INotificationService noti)
        {
            _requestReportService = requestReportService;
            //_notiService = noti;
        }


        [HttpPost("request-asset")]
        [Authorize]
        public async Task<IActionResult> CreateRequestForAsset([FromBody] AddRequestReportDto requestReportDto)
        {
            try
            {
                var request = await _requestReportService.CreateRequestReport(requestReportDto, User);
                //await _notiService.CreateNotificationOnNewRequestAsync(request);
                var response = new
                {
                    success = true,
                    data = new
                    {
                        id = request.RequestID,
                        createdBy = request.CreatedBy, 
                        createdDate = request.CreatedDate,
                        type = request.Type
                    },
                    message = "Request created successfully"
                };
                return Ok(response);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = ex.Message });

            }
        }

        [HttpPost("request-asset-warehouse")]
        [Authorize(Roles = "Staff, TechnicalStaff")]
        public async Task<IActionResult> CreateRequestForAssetInWarehouse([FromBody] AddRequestReportDto requestReportDto)
        {
            try
            {
                var request = await _requestReportService.CreateRequestReportForAssetInWarehouse(requestReportDto, User);
                var response = new
                {
                    success = true,
                    data = new
                    {
                        id = request.RequestID,
                        createdBy = request.CreatedBy,
                        createdDate = request.CreatedDate,
                        type = request.Type
                    },
                    message = "Request created successfully"
                };
                return Ok(response);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = "Internal server error during deleting user" });

            }
        }

        [HttpPost("request-delete")]
        [Authorize(Roles = "WarehouseManager")]
        public async Task<IActionResult> RequestWarehouseDeletion([FromBody] WarehouseDeleteRequestDto dto)
        {
            try
            {
                var request = await _requestReportService.RequestWarehouseDeletionAsync(dto, User);
                var response = new
                {
                    success = true,
                    data = new
                    {
                        id = request.RequestID,
                        createdBy = request.CreatedBy,
                        createdDate = request.CreatedDate,
                        type = request.Type
                    },
                    message = "Create request Warehouse deletion successfully"
                };
                return Ok(response);
            }
            catch (Exception ex)
            {
               return StatusCode(500, new { success = false, message = "Internal server error during creating request" });
            }
        }


        [HttpPost("request-location")]
        [Authorize(Roles = "WarehouseManager")]
        public async Task<IActionResult> RequestWarehouseChangeLocation([FromBody] WarehouseLocationRequestChangeDto dto)
        {
            try
            {
                var request = await _requestReportService.RequestWarehouseLocationChangeAsync(dto, User);
                var response = new
                {
                    success = true,
                    data = new
                    {
                        id = request.RequestID,
                        createdBy = request.CreatedBy,
                        createdDate = request.CreatedDate,
                        type = request.Type
                    },
                    message = "Create request Warehouse Location change successfully"
                };
                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = ex.Message });
            }
        }

        [HttpPut("update-delete/{id}")]
        [Authorize(Roles = "WarehouseManager")]
        public async Task<IActionResult> UpdateWarehouseDeleteRequest(int id, [FromBody] UpdateWarehouseDeleteDto dto)
        {
            try
            {
                var updated = await _requestReportService.UpdateWarehouseDeleteRequestAsync(id, dto, User);
                var response = new
                {
                    success = true,
                    data = new
                    {
                        id = updated.RequestID,
                        createdBy = updated.CreatedBy,
                        createdDate = updated.CreatedDate,
                        type = updated.Type,
                        
                    },
                    message = "Create request Warehouse Location change successfully"
                };
                return Ok(updated);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = ex.Message });
            }
        }

        [HttpPut("update-location/{id}")]
        [Authorize(Roles = "WarehouseManager")]
        public async Task<IActionResult> UpdateWarehouseLocationChangeRequest(int id, [FromBody] UpdateWarehouseLocationRequestDto dto)
        {
            try
            {
                var updated = await _requestReportService.UpdateWarehouseLocationRequestAsync(id, dto, User);
                var response = new
                {
                    success = true,
                    data = new
                    {
                        id = updated.RequestID,
                        createdBy = updated.CreatedBy,
                        createdDate = updated.CreatedDate,
                        type = updated.Type,
                    },
                    message = "Update request Warehouse Location change successfully"
                };
                return Ok(updated);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = ex.Message});
            }
        }

        [HttpPut("update/{id}")]
        [Authorize]
        public async Task<IActionResult> UpdateRequestReport(int id, [FromBody] UpdateRequestReportDto dto)
        {
            try
            {
                var updated = await _requestReportService.UpdateNormalRequestAsync(id, dto, User);
                var response = new
                {
                    success = true,
                    data = new
                    {
                        id = updated.RequestID,
                        createdBy = updated.CreatedBy,
                        createdDate = updated.CreatedDate,
                        type = updated.Type,
                    },
                    message = "Update request successfully"
                };
                return Ok(updated);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = ex.Message });
            }
        }

        [HttpGet("staff-requestList")]
        [Authorize(Roles ="GeneralManager, WarehouseManager, AssetsManager")]
        public async Task<IActionResult> GetStaffRequestReportList()
        {
            try
            {
                var list = await _requestReportService.GetStaffRequestList(User);
                var response = new
                {
                    success = true,
                    data = list.Select(request => new
                    {
                        id = request.RequestID,
                        createdBy = request.Creator?.FullName,
                        createdDate = request.CreatedDate,
                        type = request.Type,
                        status = request.CurrentStatus,
                        description = request.Description
                    }),
                    message = "Request list fetched successfully"
                };
                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = ex.Message });
            }
        }

        [HttpGet("created-list-request")]
        [Authorize]
        public async Task<IActionResult> GetCreatedListRequest()
        {
            try
            {
                var userId = int.Parse(User.FindFirst("id").Value);
                var list = await _requestReportService.GetCreatedRequestList(userId);
                var response = new
                {
                    success = true,
                    data = list.Select(request => new
                    {
                        id = request.RequestID,
                        createdBy = request.CreatedBy,
                        createdDate = request.CreatedDate,
                        type = request.Type,
                        status = request.CurrentStatus,
                        description = request.Description,
                    }),
                    message = "Request list fetched successfully"
                };
                return Ok(response);
            }catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = ex.Message});
            }
        }

        [HttpGet("{id}")]
        [Authorize]
        public async Task<IActionResult> GetRequestReportById(int id)
        {
            try
            {
                var request = await _requestReportService.GetRequestReportById(id,User);
                return Ok(new
                {
                    success = true,
                    data = request,
                    message = "Request fetched successfully"
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = ex.Message });
            }
        }

        [HttpDelete("{id}")]
        [Authorize]
        public async Task<IActionResult> DeleteRequest(int id)
        {
            var deletedBy = User.FindFirst("id")?.Value;
            if (deletedBy == null) if (deletedBy == null)
                    return Unauthorized(new
                    {
                        success = false,
                        message = "Unauthorized"
                    });
            var userId = int.Parse(deletedBy);

            try
            {
               var deleted =  await _requestReportService.DeleteRequestIfSubmittedByUserAsync(id, userId, deletedBy);
                var response = new
                {
                    success = true,
                    data = new
                    {
                        deletedId = deleted.DeletedID,
                        requestId = deleted.RequestID,
                        createdBy = deleted.CreatedBy,
                        deletedAt = deleted.DeletedAt,
                        type = deleted.Type
                    },
                    message = "Request deleted successfully"
                };
                return Ok(response);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { success = false, error = ex.Message });
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new
                {
                    success = false,
                    message = "Unauthorized"
                });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { error = ex.Message });
            }
            catch(Exception ex)
            {
                return StatusCode(500, new { success = false, message = ex.Message });
            }
        }

        [HttpGet("pending-approvals")]
        [Authorize(Roles = "GeneralManager, AssetsManager, WarehouseManager")]
        public async Task<IActionResult> GetPendingApprovals()
        {
            try
            {
                var list = await _requestReportService.GetPendingApprovalsForManagerAsync(User);

                var response = new
                {
                    success = true,
                    data = list.Select(request => new
                    {
                        id = request.RequestID,
                        creator = request.Creator?.FullName,
                        createdDate = request.CreatedDate,
                        type = request.Type.ToString(),
                        status = request.CurrentStatus.ToString(),
                        description = request.Description
                    }),
                    message = "Pending approval list fetched successfully"
                };
                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = ex.Message});
            }
        }
        //Approval
        [HttpPost("process-approval")]
        [Authorize(Roles = "GeneralManager, AssetsManager, WarehouseManager")]
        public async Task<IActionResult> ProcessApproval([FromBody] ProcessApprovalDto dto)
        {
            try
            {
                if (dto.NewStatus != RequestStatus.Approved && dto.NewStatus != RequestStatus.Rejected)
                {
                    return BadRequest(new { success = false, message = "Invalid status." });
                }

                var approval = await _requestReportService.ProcessApprovalAsync(dto, User);
                return Ok(new
                {
                    success = true,
                    data = approval,
                    message = $"Request has been {dto.NewStatus} successfully."
                });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { success = false, message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = ex.Message});
            }
        }
        
    }
}
