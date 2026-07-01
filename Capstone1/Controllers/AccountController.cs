using Capstone.Handler;
using Capstone.Models;
using Capstone1.DTOs;
using Capstone1.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Capstone.Controllers
{
    [Route("api/[controller]")]
    [ApiController]

    public class AccountController : ControllerBase
    {
        private readonly IUserService _userService;
        public AccountController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpGet]
        [Authorize]
        public async Task<IActionResult> GetAccountList()
        {
            try
            {
                List<User> list = await _userService.GetAllAccountsAsync();
                var formattedUser = list.Select(user => new
                {
                    userID = user.UserID,
                    email = user.Email,
                    username = user.Username,
                    fullName = user.FullName,
                    avatar = user.Avatar ?? "",
                    department = user.Department ?? "",
                    position = "",
                    dateOfBirth = user.DateOfBirth,
                    phone = user.PhoneNumber ?? "",
                    gender = user.Gender ?? "",
                    role = user.Role?.RoleName

                }).ToList();

                return Ok(
                    new
                    {
                        success = true,
                        data = formattedUser,
                        message = "User list fetched successfully"
                    });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = "Internal server error during fetching user list" });
            }
        }

        [HttpGet("{id}")]
        [Authorize]
        public async Task<IActionResult> GetAccountById(int id)
        {
            try
            {
                var user = await _userService.GetAccountByIdAsync(id);
                if (user == null)
                {
                    return NotFound(new { success = false, message = "User not found" });
                }
                var account = new
                {
                    userID = user.UserID,
                    email = user.Email,
                    username = user.Username,
                    fullName = user.FullName,
                    avatar = user.Avatar ?? "",
                    department = user.Department ?? "",
                    position = "",
                    dateOfBirth = user.DateOfBirth,
                    phone = user.PhoneNumber ?? "",
                    gender = user.Gender ?? "",
                    role = user.Role?.RoleName
                };
                return Ok(new
                {
                    success = true,
                    data = account,
                    message = "User fetched successfully"
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = "Internal server error during fetching user" });

            }
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> CreateAccount([FromBody] AddUserDto userDto)
        {
            try
            {
                var user = await _userService.CreateAccountAsync(userDto);
                var newAccount = new
                {
                    userID = user.UserID,
                    email = user.Email,
                    username = user.Username,
                    fullName = user.FullName,
                    avatar = user.Avatar ?? "",
                    department = user.Department ?? "",
                    position = "",
                    dateOfBirth = user.DateOfBirth,
                    phone = user.PhoneNumber ?? "",
                    gender = user.Gender ?? "",
                    role = user.Role?.RoleName
                };

                return Ok(new
                {
                    success = true,
                    data = newAccount,
                    message = "User created successfully"
                });
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { success = false, message = ex.Message });
            }
            catch (KeyNotFoundException ex) 
            {
                return NotFound(new { success = false, message = ex.Message });
            }
            catch (ArgumentException ex) 
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = "Internal server error during fetching user" });
            }

        }

        [HttpPut("{id}")]
        [Authorize]
        public async Task<IActionResult> UpdateUser(int id, [FromBody] UpdateUserDto userDto)
        {
            try
            {
                var updatedUser = await _userService.UpdateAccountAsync(id, userDto, User);
                var updateAccount = new
                {
                    userID = updatedUser.UserID,
                    email = updatedUser.Email,
                    username = updatedUser.Username,
                    fullName = updatedUser.FullName,
                    avatar = updatedUser.Avatar ?? "",
                    department = updatedUser.Department ?? "",
                    position = "",
                    dateOfBirth = updatedUser.DateOfBirth,
                    phone = updatedUser.PhoneNumber ?? "",
                    gender = updatedUser.Gender ?? "",
                    role = updatedUser.Role?.RoleName
                };

                return Ok(new
                {
                    success = true,
                    data = updatedUser,
                    message = "User update successfully"
                });
            }
            catch (UnauthorizedAccessException ex)
            {
                return Forbid();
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
                return BadRequest(new { success = false, message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = "Internal server error during updating user" });
            }
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteUser(int id)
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
                var result = await _userService.DeleteAccountAsync(id, deletedBy);
                if (result == null)
                    return NotFound(new
                    {
                        success = false,
                        message = "Account not found"
                    });
                var response = new
                {
                    success = true,
                    data = new
                    {
                        deletedId = result.DeletedID,
                        userId = result.UserID,
                        deletedBy = result.DeletedBy,
                        deletedAt = result.DeletedAt,
                    },
                    message = "User deleted successfully"
                };
                return Ok(response);

            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = "Internal server error during deleting user" });
            }

        }

        [HttpPost("forgot-password")]
        public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordDto forgot)
        {
            try
            {

                await _userService.RequestPasswordResetAsync(forgot);
              
                return Ok(new
                {
                    success = true,
                    message = "An email contain OTP code has been sent to your email."
                });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { success = false, message = "Username not found" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = ex.Message });
            }
           
        }

        [HttpPost("reset-password")]
        public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordDto reset)
        {
            try
            {
                var result = await _userService.ResetPasswordAsync(reset);
                if (!result)
                {
                    return BadRequest(new { success = false, message = "Invalid Request" });
                }
                return Ok(new
                {
                    success = true,
                    message = "Password has been reset successfully"
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = ex.Message});
            }
        }

        [HttpPost("{id}/avatar")]
        [Authorize]
        public async Task<IActionResult> UploadAvatar(int id, IFormFile file)
        {
            if (file == null || file.Length == 0)
                return BadRequest(new { success = false, message = "No file uploaded." });

            if (!file.ContentType.StartsWith("image/"))
                return BadRequest(new { success = false, message = "Invalid file type. Only images are allowed." });

            try
            {
                var newAvatarPath = await _userService.UpdateAvatarAsync(id, file, User);
                return Ok(new
                {
                    success = true,
                    message = "Avatar updated successfully.",
                    data = new { avatarUrl = newAvatarPath }
                });
            }
            catch (UnauthorizedAccessException ex)
            {
                return Forbid(ex.Message);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { success = false, message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = "An internal server error occurred." });
            }
        }

        //[HttpPost("{id}/avatar")]
        //[Authorize]
        //public async Task<IActionResult> UpdateAvatar(int id, IFormFile file)
        //{
        //    try
        //    {
        //        var newAvatarUrl = await _userService.UpdateAvatarAsync(id, file, User);

        //        return Ok(new
        //        {
        //            success = true,
        //            message = "Avatar updated successfully.",
        //            data = new { avatarUrl = newAvatarUrl }
        //        });
        //    }
        //    catch (UnauthorizedAccessException ex)
        //    {
        //        return Forbid(ex.Message);
        //    }
        //    catch (KeyNotFoundException ex)
        //    {
        //        return NotFound(new { success = false, message = ex.Message });
        //    }
        //    catch (Exception ex)
        //    {
        //        return StatusCode(500, new { success = false, message = "An error occurred: " + ex.Message });
        //    }
        //}

        [HttpPost("verify-otp")]
        public async Task<IActionResult> VerifyOtp([FromBody] VerifyOtpDto verifyDto)
        {
            try
            {
                var isValid = await _userService.VerifyOtpAsync(verifyDto.Username, verifyDto.Otp);

                return Ok(new
                {
                    success = true,
                    message = "OTP is correct. You can change password now."
                });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { success = false, message = ex.Message });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }
    }
}
