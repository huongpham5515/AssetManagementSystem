using Capstone1.DTOs;
using Capstone1.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Capstone1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class WarehouseController : ControllerBase
    {
        private readonly IWarehouseService _wareService;
        public WarehouseController(IWarehouseService wareService)
        {
            _wareService = wareService;
        }

        [HttpPost]
        [Authorize(Roles = "GeneralManager")]
        public async Task<IActionResult> CreateWarehouse([FromBody] AddWarehouseDto warehouseDto)
        {
            try
            {
                var warehouse = await _wareService.AddWarehouseAsync(warehouseDto);
                if (warehouse == null)
                {
                    return Unauthorized(new {message = "Unauthorized account"});
                }
                var response = new
                {
                    success = true,
                    data = warehouse,
                    message = "Warehouse created successfully"
                };
                return Ok(response);
            }
            catch (UnauthorizedAccessException ex)
            {
                return Forbid(ex.Message);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { error = ex.Message});
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { error = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = "Internal server error during creating warehouse" });
            }
        }

        [HttpGet]
        [Authorize(Roles = "GeneralManager, WarehouseManager")]
        public async Task<IActionResult> GetListWarehouse()
        {
            try
            {
                var list = await _wareService.GetAllWarehousesAsync(User);
                var resposne = new
                {
                    success = true,
                    data = list,
                    message = "Warehouse list fetched successfully"
                };
                return Ok(resposne);
            }
            catch (KeyNotFoundException x)
            {
                return NotFound(new {message = x.Message});
            }

        }

        [HttpGet("{id}")]
        [Authorize(Roles = "GeneralManager, WarehouseManager")]
        public async Task<IActionResult> GetWarehouseById(int id)
        {
            try
            {
                var warehouse = await _wareService.GetWarehouseByIdAsync(id, User);
                var response = new
                {
                    success = true,
                    data = warehouse,
                    message = "Warehouse fetched successfully"
                };
                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = ex.Message });
            }
            
        }

        [HttpPut("{warehouseId}")]
        [Authorize(Roles = "GeneralManager, WarehouseManager")]
        public async Task<IActionResult> UpdateWarehouse(int warehouseId, [FromBody] UpdateWarehouseDto dto)
        {
            try
            {
                var warehouse = await _wareService.UpdateWarehouseAsync(warehouseId, dto, User);
                var response = new
                {
                    success = true,
                    data = warehouse,
                    message = "Warehouse update successfully"
                };
                return Ok(warehouse);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message); 
            }
        }


        [HttpDelete("{id}")]
        [Authorize(Roles = "GeneralManager, WarehouseManager")]
        public async Task<IActionResult> DeleteWarehouse(int id)
        {
            var deletedBy = User.FindFirst("id")?.Value;
            if (deletedBy == null) return Unauthorized(new {message = "Unauthorize account"});

            try
            {
               var deleted = await _wareService.DeleteWarehouseByIdAsync(id, User, deletedBy);
                var response = new
                {
                    success = true,
                    data = new
                    {
                        deletedId = deleted.DeletedID,
                        warehouseId = deleted.WarehouseID,
                        deletedBy = deleted.DeletedBy,
                    },
                    message = "Warehouse deleted successfully"
                };
                return Ok(deleted);
            }
            catch (UnauthorizedAccessException ex)
            {
                return Forbid(ex.Message);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { error = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { error = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = "An unexpected error occurred.", detail = ex.Message });
            }
        }

        [HttpGet("dropdown-warehouse")]
        [Authorize(Roles = "GeneralManager, WarehouseManager")]
        public async Task<IActionResult> GetDropdown()
        {
            try
            {
                var data = await _wareService.GetWarehousesForDropdownAsync(User);
                return Ok(new { success = true, data });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = ex.Message });
            }
        }

    }
}
