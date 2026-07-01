using Capstone.Models;
using Capstone1.DTOs;
using Capstone1.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Capstone1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class WorkController : ControllerBase
    {
        private readonly IWorkService _workService;

        public WorkController(IWorkService workService)
        {
            _workService = workService;
        }


        private object FormatWork(Work work)
        {
            return new
            {
                workID = work.WorkID,
                assetID = work.AssetID,
                name = work.Name,
                description = work.description,
                dueDate = work.DueDate,
                status = work.Status.ToString(),
                createdBy = work.CreateBy,
                createdDate = work.CreatedDate,

                assignments = work.Assignments?.Select(a => (object)new
                {
                    assignmentID = a.ID,
                    userID = a.UserID
                }).ToList() ?? new List<object>()
            };
        }

        [HttpPost]
        [Authorize(Roles = "GeneralManager, AssetsManager, WarehouseManager")]
        public async Task<IActionResult> CreateWork([FromBody] AddWorkDto dto)
        {
            try
            {
                var result = await _workService.CreateWorkAsync(dto, User);
                return Ok(new
                {
                    success = true,
                    data = FormatWork(result), 
                    message = "Work created successfully"
                });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
            catch (UnauthorizedAccessException ex)
            {
                return StatusCode(403, new { success = false, message = ex.Message });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { success = false, message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = "Internal server error: " + ex.Message });
            }
        }

        [HttpPut("{id}")]
        [Authorize]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateWorkDto dto)
        {
            try
            {
                var updatedWork = await _workService.UpdateWorkAsync(id, dto, User);
                return Ok(new
                {
                    success = true,
                    data = FormatWork(updatedWork), 
                    message = "Work updated successfully"
                });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
            catch (UnauthorizedAccessException ex)
            {
                return StatusCode(403, new { success = false, message = ex.Message });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { success = false, message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = "Internal server error: " + ex.Message });
            }
        }

        [HttpGet("get-work-createdlist")]
        [Authorize(Roles = "GeneralManager, WarehouseManager, AssetsManager")]
        public async Task<IActionResult> GetWorkList()
        {
            try
            {
                List<Work> list = await _workService.GetAllWorksAsync(User);

                var formattedList = list.Select(w => FormatWork(w)).ToList();

                return Ok(new
                {
                    success = true,
                    data = formattedList,
                    message = "Work list fetched successfully"
                });
            }
            catch (UnauthorizedAccessException ex)
            {
                return StatusCode(403, new { success = false, message = ex.Message });
            }
            catch (KeyNotFoundException ex) 
            {
                return Ok(new { success = true, data = new List<object>(), message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = "Internal server error: " + ex.Message });
            }
        }

        [HttpGet("get-work-created/{id}")]
        [Authorize(Roles = "GeneralManager, WarehouseManager, AssetsManager")]
        public async Task<IActionResult> GetWorkById(int id)
        {
            try
            {
                var work = await _workService.GetWorkByIdAsync(id, User);
                return Ok(new
                {
                    success = true,
                    data = FormatWork(work),
                    message = "Work fetched successfully"
                });
            }
            catch (UnauthorizedAccessException ex)
            {
                return StatusCode(403, new { success = false, message = ex.Message });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { success = false, message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = "Internal server error: " + ex.Message });
            }
        }

        [HttpGet("get-assigned-work/{workId}")]
        [Authorize]
        public async Task<IActionResult> GetMyAssignedWork(int workId)
        {
            try
            {
                var work = await _workService.GetAssignedWorkByIdForUserAsync(workId, User);
                return Ok(new
                {
                    success = true,
                    data = FormatWork(work),
                    message = "My work fetched successfully"
                });
            }
            catch (UnauthorizedAccessException ex)
            {
                return StatusCode(403, new { success = false, message = ex.Message });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { success = false, message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = "Internal server error: " + ex.Message });
            }
        }

        [HttpGet("get-assigned-worklist")]
        [Authorize]
        public async Task<IActionResult> GetMyListAssignedWork()
        {
            try
            {
                var list = await _workService.GetListWorkAssignedForUser(User);
                var formattedList = list.Select(w => FormatWork(w)).ToList();

                return Ok(new
                {
                    success = true,
                    data = formattedList,
                    message = "My Work list fetched successfully"
                });
            }
            catch (UnauthorizedAccessException ex)
            {
                return StatusCode(403, new { success = false, message = ex.Message });
            }
            catch (KeyNotFoundException ex)
            {
                return Ok(new { success = true, data = new List<object>(), message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = "Internal server error: " + ex.Message });
            }
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "GeneralManager, WarehouseManager, AssetsManager")]
        public async Task<IActionResult> DeleteWork(int id)
        {
            var deletedBy = User.FindFirst("id")?.Value;
            if (deletedBy == null) return Unauthorized(new { message = "You are unauthorized" });

            try
            {
                var deleted = await _workService.DeleteWorkAsync(id, User, deletedBy);

                var response = new
                {
                    success = true,
                    data = new
                    {
                        deletedId = deleted.DeletedID,
                        workId = deleted.WorkID,
                        deletedBy = deleted.DeletedBy,
                        deletedAt = deleted.DeletedAt,
                    },
                    message = "Work deleted successfully"
                };
                return Ok(response); 
            }
            catch (UnauthorizedAccessException ex)
            {
                return StatusCode(403, new { success = false, message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { success = false, message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = "Internal server error: " + ex.Message });
            }
        }
    }
}