using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Capstone.DTOs;
using Capstone.Handler;
using Capstone.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

namespace Capstone.Services
{
    public class JwtService
    {
        private readonly APIDbContext _context;
        private readonly IConfiguration _configuration;

        public JwtService(APIDbContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        public class AuthResultDto
        {
            public string AccessToken { get; set; }
            public string Username { get; set; }
            public int ExpiresIn { get; set; }
            public User User { get; set; }
        }

        public async Task<AuthResultDto?> Authenticate(LoginRequestDto request)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(request.Username) || string.IsNullOrWhiteSpace(request.Password))
                {
                    return null;
                }

                var user = await _context.Users.Include(u => u.Role).FirstOrDefaultAsync(u => u.Username == request.Username);
                if (user == null || !PasswordHandler.VerifyPassword(user.Password, request.Password))
                {
                    return null;
                }

                var issuer = _configuration["JwtConfig:Issuer"];
                var audience = _configuration["JwtConfig:Audience"];
                var key = _configuration["JwtConfig:Key"];
                var tokenValidityMins = _configuration.GetValue<int>("JwtConfig:TokenValidityMins");
                var tokenExpiryTimeStamp = DateTime.UtcNow.AddMinutes(tokenValidityMins);

                if (string.IsNullOrEmpty(key))
                {
                    throw new Exception("JWT Key is not configured in appsettings.json");
                }

                var tokenDescriptor = new SecurityTokenDescriptor
                {
                    Subject = new ClaimsIdentity(new[]
                    {
                    new Claim(JwtRegisteredClaimNames.Name, request.Username),
                    new Claim(ClaimTypes.Role, user.Role.RoleName),
                    new Claim("fullname", user.FullName ?? ""),
                    new Claim("id", user.UserID.ToString())
                }),
                    Expires = tokenExpiryTimeStamp,
                    Issuer = issuer,
                    Audience = audience,
                    SigningCredentials = new SigningCredentials(
                        new SymmetricSecurityKey(Encoding.ASCII.GetBytes(key)),
                        SecurityAlgorithms.HmacSha256Signature),
                };

                var tokenHandler = new JwtSecurityTokenHandler();
                var securityToken = tokenHandler.CreateToken(tokenDescriptor);
                var accessToken = tokenHandler.WriteToken(securityToken);

                // Trả về cả token và user data
                return new AuthResultDto
                {
                    AccessToken = accessToken,
                    Username = request.Username,
                    ExpiresIn = (int)tokenExpiryTimeStamp.Subtract(DateTime.UtcNow).TotalSeconds,
                    User = user
                };
            }
            catch (Exception ex)
            {
                return null;
            }
        }
    }
}