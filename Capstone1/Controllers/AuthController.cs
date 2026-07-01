using System.Security.Claims;
using Capstone.DTOs;
using Capstone.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Capstone.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly JwtService _jwtService;

        public AuthController(JwtService jwtService)
        {
            _jwtService = jwtService;
        }

        [AllowAnonymous]
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequestDto request)
        {
            if (request == null || string.IsNullOrWhiteSpace(request.Username) || string.IsNullOrWhiteSpace(request.Password))
            {
                return BadRequest(new { success = false, message = "Username and password are required" });
            }

            try
            {
                var result = await _jwtService.Authenticate(request);

                if (result == null)
                {
                    return Unauthorized(new { success = false, message = "Invalid username or password" });
                }

                return Ok(new
                {
                    success = true,
                    token = result.AccessToken,
                    user = new
                    {
                        id = result.User.UserID,
                        email = result.User.Email,
                        username = result.User.Username,
                        fullName = result.User.FullName,
                        avatar = result.User.Avatar ?? "",
                        department = result.User.Department ?? "",
                        position = "",
                        dateOfBirth = result.User.DateOfBirth,
                        phone = result.User.PhoneNumber,
                        roleId = result.User.RoleID
                    },
                    expiresIn = result.ExpiresIn,
                    message = "Login successful"
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = "Internal server error during authentication" });
            }
        }

        [AllowAnonymous]
        [HttpGet("ping")]
        public IActionResult Ping()
        {
            return Ok(new {message = "pong63535"});
        }

    }
}