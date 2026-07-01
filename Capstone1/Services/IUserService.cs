using Capstone.Models;
using Capstone1.DTOs;
using System.Security.Claims;

namespace Capstone1.Services
{
    public interface IUserService
    {
        Task<List<User>> GetAllAccountsAsync();
        Task<User> GetAccountByIdAsync(int id);
        Task<User> CreateAccountAsync(AddUserDto userDto);
        Task<User> UpdateAccountAsync(int id, UpdateUserDto userDto, ClaimsPrincipal userClaims);
        Task<DeletedUser> DeleteAccountAsync(int id, string deletedBy);
        Task<bool> ResetPasswordAsync(ResetPasswordDto resetDto);
        Task RequestPasswordResetAsync(ForgotPasswordDto forgotDto);

        Task<string> UpdateAvatarAsync(int userId, IFormFile imageFile, ClaimsPrincipal userClaims);
        Task<bool> VerifyOtpAsync(string username, string otp);

    }
}
