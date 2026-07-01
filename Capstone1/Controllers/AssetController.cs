using Capstone.Models;
using Capstone1.DTOs;
using Capstone1.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Capstone1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AssetController : ControllerBase
    {
        private readonly IAssetService _assetService;

        public AssetController(IAssetService assetService)
        {
            _assetService = assetService;
        }

        [HttpGet]
        [Authorize(Roles = "GeneralManager, AssetsManager, WarehouseManager")]
        public async Task<IActionResult> GetAssetList()
        {
            try { 
            var list = await _assetService.GetAllAssetsAsync(User);
            if (list == null || !list.Any()) return Ok(new
            {
                success = true,
                data = new List<object>(),
                message = "No assets found",
                total = 0
            });

            var formattedAssets = list.Select(asset => new
            {
                assetID = asset.AssetID,
                warehouseID = asset.WarehouseID,
                name = asset.Name,
                code = asset.Code,
                owner = asset.Owner ?? "",
                position = asset.Position ?? "",
                dateOfPurchase = asset.DateOfPurchase,
                price = asset.Price,
                unit = asset.Unit,
                currency = asset.Currency,
                note = asset.Note ?? "",
                status = asset.Status.ToString(),
                purpose = asset.Purpose,
                supplier = asset.Supplier,
                warrantyDuration = asset.WarrantyDuration,
                warrantyDepartment = asset.WarrantyDepartment,
                totalQuantity = asset.quantity,
                availableQuantity = asset.AvailableQuantity,
                latitude = asset.Latitude,
                longitude = asset.Longitude,
                files = (asset.Files ?? Enumerable.Empty<Files>()).Select(file => new
                {
                    fileID = file.FileID,
                    fileName = file.Name,
                    filePath = file.Path
                }).ToList(),
                isInWarehouse = asset.isInWarehouse,


            }).ToList();

                return Ok(new
                {
                    success = true,
                    data = formattedAssets,
                    total = formattedAssets.Count,
                    message = $"Retrieved {formattedAssets.Count} assets successfully"
                });
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new
                {
                    success = false,
                    message = "Access denied"
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = ex.Message
                });
            }

        }
        [HttpGet("{id}")]
        [Authorize(Roles = "GeneralManager, AssetsManager, WarehouseManager")]
        public async Task<IActionResult> GetAssetById(int id)
        {
            try
            {
                var asset = await _assetService.GetAssetByIdAsync(id, User);
                if (asset == null) return NotFound();
                var fileDtos = (asset.Files?.Select(file => new
                {
                    fileID = file.FileID,
                    fileName = file.Name,
                    filePath = file.Path,
                    fileSize = file.FileSize,
                    createdBy = file.CreatedBy,
                    createDate = file.CreateDate
                }) ?? Enumerable.Empty<object>()).ToList();

                var formattedAsset = new
                {
                    assetID = asset.AssetID,
                    warehouseID = asset.WarehouseID,
                    name = asset.Name,
                    code = asset.Code,
                    owner = asset.Owner ?? "",
                    position = asset.Position ?? "",
                    dateOfPurchase = asset.DateOfPurchase,
                    price = asset.Price,
                    unit = asset.Unit,
                    currency = asset.Currency,
                    note = asset.Note ?? "",
                    status = asset.Status,
                    purpose = asset.Purpose,
                    supplier = asset.Supplier,
                    warrantyDuration = asset.WarrantyDuration,
                    warrantyDepartment = asset.WarrantyDepartment,
                    totalQuantity = asset.quantity,
                    availableQuantity = asset.AvailableQuantity,
                    latitude = asset.Latitude,
                    longitude = asset.Longitude,
                    isInWarehouse = asset.isInWarehouse,
                    files = fileDtos,
                };
                return Ok(new
                {
                    success = true,
                    data = formattedAsset,
                    message = "Get asset successfully"
                });
            }
            catch (UnauthorizedAccessException u)
            {
                return Unauthorized(new
                {
                    success = false,
                    message = u.Message
                });
            }
            catch (KeyNotFoundException)
            {
                return NotFound(new
                {
                    success = false,
                    message = "Asset not found"
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = "Internal server error"
                });
            }
        }

        [HttpPost]
        [Authorize(Roles = "GeneralManager, AssetsManager")]
        public async Task<IActionResult> CreateAsset([FromBody] AddAssetDto assetDto)
        {
            try
            { 
                //validation
                if (assetDto == null)
                    return BadRequest(new { success = false, message = "Asset data is required" });

                if (string.IsNullOrWhiteSpace(assetDto.Name))
                    return BadRequest(new { success = false, message = "Asset name is required" });

                if (assetDto.Quantity <= 0)
                    return BadRequest(new { success = false, message = "Quantity must be greater than 0" });

                var asset = await _assetService.CreateAssetAsync(assetDto);

                var formattedAsset = new
                {
                    assetID = asset.AssetID,
                    warehouseID = asset.WarehouseID,
                    name = asset.Name,
                    code = asset.Code,
                    owner = asset.Owner ?? "",
                    position = asset.Position ?? "",
                    dateOfPurchase = asset.DateOfPurchase,
                    price = asset.Price,
                    unit = asset.Unit,
                    currency = asset.Currency,
                    note = asset.Note ?? "",
                    status = asset.Status.ToString(),
                    purpose = asset.Purpose,
                    supplier = asset.Supplier,
                    warrantyDuration = asset.WarrantyDuration,
                    warrantyDepartment = asset.WarrantyDepartment,
                    totalQuantity = asset.quantity,
                    availableQuantity = asset.AvailableQuantity,
                    latitude = asset.Latitude,
                    longitude = asset.Longitude,
                    files = (asset.Files ?? Enumerable.Empty<Files>()).Select(file => new
                    {
                        fileID = file.FileID,
                        fileName = file.Name,
                        filePath = file.Path
                    }).ToList(),
                    isInWarehouse = asset.isInWarehouse,
                };
                return Ok(new
                {
                    success = true,
                    formattedAsset,
                    message = "Save asset successfully"
                });

            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = "Failed to create asset",
                    error = ex.Message
                });
            }
        }
        [HttpPut("{id}")]
        [Authorize(Roles = "GeneralManager, AssetsManager, WarehouseManager")]
        public async Task<IActionResult> UpdateAsset(int id, [FromBody] UpdateAssetDto updateAssetDto)
        {
            try
            {
                var asset = await _assetService.UpdateAssetAsync(id, updateAssetDto, User);

                var response = new
                {
                    success = true,
                    data = new
                    {
                        assetID = asset.AssetID,
                        name = asset.Name,
                        code = asset.Code,
                        status = asset.Status.ToString(),
                        price = asset.Price,
                        currency = asset.Currency,
                        unit = asset.Unit,
                        totalQuantity = asset.quantity,
                        availableQuantity = asset.AvailableQuantity,
                        isInWarehouse = asset.isInWarehouse,
                        position = asset.Position,
                        owner = asset.Owner,
                        purchaseDate = asset.DateOfPurchase,
                        supplier = asset.Supplier,
                        purpose = asset.Purpose,
                        warranty = new
                        {
                            duration = asset.WarrantyDuration,
                            department = asset.WarrantyDepartment
                        },
                        location = new
                        {
                            latitude = asset.Latitude,
                            longitude = asset.Longitude
                        },
                        note = asset.Note ?? "",
                        warehouseID = asset.WarehouseID,
                        files = (asset.Files ?? Enumerable.Empty<Files>()).Select(file => new
                        {
                            fileID = file.FileID,
                            fileName = file.Name,
                            filePath = file.Path
                        }).ToList(),
                    },
                    message = "Asset updated successfully"
                };

                return Ok(response);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new
                {
                    success = false,
                    message = ex.Message
                });
            }
            catch (UnauthorizedAccessException ex)
            {
                return Forbid();
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new
                {
                    success = false,
                    message = ex.Message
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = "Internal server error during update"
                });
            }
        }

        [HttpPost("assign")]
        [Authorize(Roles ="GeneralManager, AssetsManager")]
        public async Task<IActionResult> AssignAsset([FromBody] AssetAssignedDto dto)
        {
            try
            {
                var assignment = await _assetService.AssignAssetToStaffAsync(dto, User);
                var response = new
                {
                    success = true,
                    data = new
                    {
                        assignedID = assignment.AssignedID,
                        assetID = assignment.AssetID,
                        userID = assignment.UserID,
                        assignedByID = assignment.AssignedByID,
                        unit = assignment.Unit,
                        assignedDate = assignment.AssignedDate,
                        returnDate = assignment.ReturnDate,
                        status = assignment.Status.ToString()
                    },
                    message = "Asset assigned successfully"
                };

                return Ok(response);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new
                {
                    success = false,
                    message = ex.Message
                });
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new
                {
                    success = false,
                    message = ex.Message
                });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new
                {
                    success = false,
                    message = ex.Message
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = ex.Message
                });
            }
        }


        [HttpDelete("{id}")]
        [Authorize(Roles = "GeneralManager, WarehouseManager, AssetsManager")]
        public async Task<IActionResult> DeleteAsset(int id)
        {
            var deletedBy = User.FindFirst("id")?.Value;
            if (deletedBy == null)
                return Unauthorized(new
                {
                    success = false,
                    message = "Unauthorized"
                });

            try
            {
                var result = await _assetService.DeleteAssetAsync(id, deletedBy, User);

                if (result == null)
                    return NotFound(new
                    {
                        success = false,
                        message = "Asset not found"
                    });

                var response = new
                {
                    success = true,
                    data = new
                    {
                        deletedID = result.DeletedID,
                        assetID = result.AssetID,
                        name = result.Name,
                        code = result.Code,
                        owner = result.Owner ?? "",
                        position = result.Position ?? "",
                        dateOfPurchase = result.DateOfPurchase,
                        price = result.Price,
                        unit = result.Unit,
                        currency = result.Currency,
                        note = result.Note ?? "",
                        status = result.Status.ToString(),
                        purpose = result.Purpose,
                        supplier = result.Supplier,
                        warrantyDuration = result.WarrantyDuration,
                        warrantyDepartment = result.WarrantyDepartment,
                        totalQuantity = result.quantity,
                        availableQuantity = result.AvailableQuantity,
                        latitude = result.Latitude,
                        longitude = result.Longitude,
                        warehouseID = result.WarehouseID,
                        deletedAt = result.DeletedAt,
                        deletedBy = result.DeletedBy
                    },
                    message = "Asset deleted successfully"
                };

                return Ok(response);
            }
            catch (UnauthorizedAccessException ex)
            {
                return StatusCode(403, new
                {
                    success = false,
                    message = ex.Message
                });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new
                {
                    success = false,
                    message = ex.Message
                });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new
                {
                    success = false,
                    message = ex.Message
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = "Internal server error during deletion"
                });
            }
        }

        [HttpPost("{id}/files")]
        [Authorize(Roles = "GeneralManager, AssetsManager, WarehouseManager")]
        public async Task<IActionResult> UploadFilesForAsset(int id, [FromForm] List<IFormFile> files)
        {
            if (files == null || files.Count == 0)
            {
                return BadRequest(new { message = "No files uploaded." });
            }

            try
            {
                var uploadedFiles = await _assetService.AddFilesToExistingAssetAsync(id, files, User);
                return Ok(new { message = "Files uploaded successfully.", data = uploadedFiles });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred.", error = ex.Message });
            }
        }

        [HttpDelete("{id}/files/{fileId}")]
        [Authorize(Roles = "GeneralManager, AssetsManager, WarehouseManager")]
        public async Task<IActionResult> DeleteFileFromAsset(int id, int fileId)
        {
            try
            {
                var success = await _assetService.DeleteFileFromAssetAsync(id ,fileId, User);
                if (success)
                {
                    //Xóa thành công trả No Content
                    return Ok();
                }

                return BadRequest(new { success = false, message = "Failed to delete file." });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { success = false, message = ex.Message });
            }
            catch (UnauthorizedAccessException ex)
            {
                return Forbid(ex.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = "An internal server error occurred." });
            }
        }

        [HttpGet("my-assets")]
        [Authorize]
        public async Task<IActionResult> GetMyAssignedAssets()
        {
            try
            {
                var list = await _assetService.GetMyAssignedAssetsAsync(User);

                if (list == null || !list.Any())
                    return Ok(new { success = true, data = new List<object>(), message = "No assigned assets found." });

                var formattedAssets = list.Select(asset => new
                {
                    assetID = asset.AssetID,
                    warehouseID = asset.WarehouseID,
                    name = asset.Name,
                    code = asset.Code,
                    owner = asset.Owner ?? "",
                    position = asset.Position ?? "",
                    dateOfPurchase = asset.DateOfPurchase,
                    price = asset.Price,
                    unit = asset.Unit,
                    currency = asset.Currency,
                    note = asset.Note ?? "",
                    status = asset.Status.ToString(),
                    purpose = asset.Purpose,
                    supplier = asset.Supplier,
                    warrantyDuration = asset.WarrantyDuration,
                    warrantyDepartment = asset.WarrantyDepartment,
                    totalQuantity = asset.quantity,
                    availableQuantity = asset.AvailableQuantity,
                    latitude = asset.Latitude,
                    longitude = asset.Longitude,
                    isInWarehouse = asset.isInWarehouse,
                    files = (asset.Files ?? Enumerable.Empty<Files>()).Select(file => new
                    {
                        fileID = file.FileID,
                        fileName = file.Name,
                        filePath = file.Path
                    }).ToList(),

                }).ToList();

                return Ok(new
                {
                    success = true,
                    data = formattedAssets,
                    total = formattedAssets.Count,
                    message = "Retrieved assigned assets successfully"
                });
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new { success = false, message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = "Internal server error" });
            }
        }

    }

}
