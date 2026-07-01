using System.Security.Claims;
using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using Capstone.Handler;
using Capstone.Models;
using Capstone1.DTOs;
using Capstone1.Repositories;

namespace Capstone1.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepo;
        private readonly IEmailService _emailService;
        private readonly StoredDbContext _storedContext;
        private readonly IWebHostEnvironment _environment;
        private readonly IRoleRepository _roleRepo;
        private readonly IConfiguration _configuration;
        public UserService(IUserRepository userRepo, StoredDbContext storedContext, IEmailService emailService, IWebHostEnvironment envi, IRoleRepository role, IConfiguration configuration)
        {
            _userRepo = userRepo;
            _storedContext = storedContext;
            _emailService = emailService;
            _environment = envi;
            _roleRepo = role;
            _configuration = configuration;
        }
        public async Task<User> CreateAccountAsync(AddUserDto userDto)
        {
            var existingUser = await _userRepo.GetUserByUsernameAsync(userDto.Username);
            if (existingUser != null)
            {
                throw new InvalidOperationException("Username already exists.");
            }

            var existingEmail = await _userRepo.GetUserByEmailAsync(userDto.Email);
            if (existingEmail != null)
            {
                throw new InvalidOperationException("Email already exists.");
            }

            var role = await _roleRepo.GetRoleByIdAsync(userDto.RoleID);
            if (role == null)
            {
                throw new KeyNotFoundException($"Role with ID {userDto.RoleID} does not exist.");
            }

            if (userDto.DateOfBirth.HasValue && userDto.DateOfBirth.Value > DateTime.UtcNow)
            {
                throw new ArgumentException("Date of birth cannot be in the future.");
            }
            var account = new User
            {
                Username = userDto.Username,
                Password = PasswordHandler.HashPassword(userDto.Password),
                FullName = userDto.FullName,
                Email = userDto.Email,
                PhoneNumber = userDto.PhoneNumber,
                Gender = userDto.Gender,
                Department = userDto.Department,
                DateOfBirth = userDto.DateOfBirth,
                RoleID = userDto.RoleID,
                Status = UserStatus.Active,
            };
            await _userRepo.AddUserAsync(account);
            return account;
        }

        public async Task<DeletedUser> DeleteAccountAsync(int id, string deletedBy)
        {
            try
            {
                var user = await _userRepo.GetUserByIdAsync(id);
                if (user == null) throw new KeyNotFoundException("User not found");

                var deletedAccount = new DeletedUser
                {
                    UserID = user.UserID,
                    FullName = user.FullName,
                    Email = user.Email,
                    Username = user.Username,
                    Password = user.Password,
                    RoleID = user.RoleID,
                    ManagerID = user.ManagerID,
                    Department = user.Department,
                    DateOfBirth = user.DateOfBirth,
                    PhoneNumber = user.PhoneNumber,
                    Gender = user.Gender,
                    Status = user.Status,
                    DeletedAt = DateTime.UtcNow,
                    DeletedBy = deletedBy
                };

                await _storedContext.DeletedUsers.AddAsync(deletedAccount);
                await _storedContext.SaveChangesAsync();

                await _userRepo.DeleteUserAsync(user);

                return deletedAccount;
            }
            catch (Exception ex)
            {
                throw new Exception($"Lỗi khi xóa: {ex.Message}. Chi tiết: {ex.InnerException?.Message}");
            }
        }

        public async Task<User> GetAccountByIdAsync(int id)
        {
            return await _userRepo.GetUserByIdAsync(id);
        }

        public async Task<List<User>> GetAllAccountsAsync()
        {
            return await _userRepo.GetAllUsersAsync();
        }

        public async Task RequestPasswordResetAsync(ForgotPasswordDto forgotDto)
        {
            var user = await _userRepo.GetUserByUsernameAsync(forgotDto.Username);

            var otp = new Random().Next(100000, 999999).ToString();
            user.OtpCode = otp;
            user.OtpExpiry = DateTime.UtcNow.AddMinutes(6);

            await _userRepo.UpdateUserAsync(user);

            await _emailService.SendEmailAsync(user.Email, "Password Reset OTP", $"Your OTP code is: {otp}. It will expire in 6 minutes.");
        }

        public async Task<bool> ResetPasswordAsync(ResetPasswordDto resetDto)
        {
            var user = await _userRepo.GetUserByUsernameAsync(resetDto.Username);
            if (user == null || user.OtpCode != resetDto.Otp)
            {
                throw new Exception("OTP is incorrect");
            }
            if (user.OtpExpiry <= DateTime.UtcNow)
            {
                throw new Exception("OTP has expired");
            }
            user.Password = PasswordHandler.HashPassword(resetDto.NewPassword);
            user.OtpCode = null;
            user.OtpExpiry = null;
            await _userRepo.UpdateUserAsync(user);
            return true;
        }

        public async Task<User> UpdateAccountAsync(int id, UpdateUserDto userDto, ClaimsPrincipal userClaims)
        {
            var currentUserIdClaim = userClaims.FindFirst("id")?.Value;
            if (currentUserIdClaim == null) throw new UnauthorizedAccessException();

            var currentUserId = int.Parse(currentUserIdClaim);

            var user = await _userRepo.GetUserByIdAsync(id);
            if (user == null) throw new KeyNotFoundException("User not found");

            bool isAdmin = userClaims.IsInRole("Admin");
            bool isOwner = currentUserId == id;

            if (isOwner)
            {
                if (!string.IsNullOrEmpty(userDto.Email)) user.Email = userDto.Email;
                if (!string.IsNullOrEmpty(userDto.Username)) user.Username = userDto.Username;
                if (!string.IsNullOrEmpty(userDto.PhoneNumber)) user.PhoneNumber = userDto.PhoneNumber;
                if (!string.IsNullOrEmpty(userDto.FullName)) user.FullName = userDto.FullName;
                if (!string.IsNullOrEmpty(userDto.Department)) user.Department = userDto.Department;
                if (userDto.DateOfBirth != null) user.DateOfBirth = userDto.DateOfBirth;
                if (!string.IsNullOrEmpty(userDto.Gender)) user.Gender = userDto.Gender;
                if (!string.IsNullOrEmpty(userDto.Password)) user.Password = PasswordHandler.HashPassword(userDto.Password);
                if (!string.IsNullOrEmpty(userDto.Avatar)) user.Avatar = userDto.Avatar;
            }
         
            else if (isAdmin)
            {
               
                bool isAttemptingToUpdatePersonalInfo =
                    !string.IsNullOrEmpty(userDto.Email) ||
                    !string.IsNullOrEmpty(userDto.Username) ||
                    !string.IsNullOrEmpty(userDto.PhoneNumber) ||
                    !string.IsNullOrEmpty(userDto.FullName) ||
                    !string.IsNullOrEmpty(userDto.Department) ||
                    userDto.DateOfBirth != null ||
                    !string.IsNullOrEmpty(userDto.Gender) ||
                    !string.IsNullOrEmpty(userDto.Password) ||
                    !string.IsNullOrEmpty(userDto.Avatar);

                if (isAttemptingToUpdatePersonalInfo)
                {
                    throw new InvalidOperationException("Admin cannot change information like name, email,... of other accounts.");
                }

                if (userDto.Status != null) user.Status = (UserStatus)userDto.Status;
                if (userDto.RoleID != null) user.RoleID = (int)userDto.RoleID;

                if (userDto.ManagerID != null)
                {
                    var manager = await _userRepo.GetUserByIdAsync((int)userDto.ManagerID);
                    if (manager == null)
                    {
                        throw new KeyNotFoundException("Cannot find any user to assign manager role");
                    }
                    user.ManagerID = (int)userDto.ManagerID;
                }
            }
            else
            {
                throw new UnauthorizedAccessException("You are not allowed to update this account.");
            }

            await _userRepo.UpdateUserAsync(user);
            return user;
        }

        //public async Task<string> UpdateAvatarAsync(int userId, IFormFile imageFile, ClaimsPrincipal userClaims)
        //{
        //    var currentUserId = int.Parse(userClaims.FindFirst("id").Value);
        //    var isAdmin = userClaims.IsInRole("Admin");
        //    if (currentUserId != userId)
        //    {
        //        throw new UnauthorizedAccessException("You can only update your own avatar.");
        //    }

        //    var user = await _userRepo.GetUserByIdAsync(userId)
        //        ?? throw new KeyNotFoundException("User not found.");

        //    if (!string.IsNullOrEmpty(user.Avatar))
        //    {
        //        var oldAvatarPath = Path.Combine(_environment.WebRootPath, user.Avatar.TrimStart('/'));
        //        if (File.Exists(oldAvatarPath))
        //        {
        //            File.Delete(oldAvatarPath);
        //        }
        //    }

        //    var uniqueFileName = $"{Guid.NewGuid()}_{imageFile.FileName}";
        //    var uploadsFolder = Path.Combine(_environment.WebRootPath, "uploads", "avatars");
        //    if (!Directory.Exists(uploadsFolder))
        //    {
        //        Directory.CreateDirectory(uploadsFolder);
        //    }
        //    var filePath = Path.Combine(uploadsFolder, uniqueFileName);

        //    using (var stream = new FileStream(filePath, FileMode.Create))
        //    {
        //        await imageFile.CopyToAsync(stream);
        //    }

        //    var relativePath = $"/uploads/avatars/{uniqueFileName}";
        //    user.Avatar = relativePath;

        //    await _userRepo.UpdateUserAsync(user);

        //    return relativePath;
        //}

        public async Task<string> UpdateAvatarAsync(int userId, IFormFile imageFile, ClaimsPrincipal userClaims)
        {
            var currentUserIdStr = userClaims.FindFirst("id")?.Value;
            if (string.IsNullOrEmpty(currentUserIdStr) || int.Parse(currentUserIdStr) != userId)
            {
                throw new UnauthorizedAccessException("You can only update your own avatar.");
            }

            var user = await _userRepo.GetUserByIdAsync(userId)
                ?? throw new KeyNotFoundException("User not found.");

            string connectionString = _configuration["AzureStorage:ConnectionString"];
            string containerName = _configuration["AzureStorage:ContainerName"] ?? "avatars";

            var blobServiceClient = new BlobServiceClient(connectionString);
            var containerClient = blobServiceClient.GetBlobContainerClient(containerName);

            await containerClient.CreateIfNotExistsAsync(PublicAccessType.Blob);

            if (!string.IsNullOrEmpty(user.Avatar) && user.Avatar.Contains("blob.core.windows.net"))
            {
                try
                {
                    var uri = new Uri(user.Avatar);
                    var oldBlobName = Path.GetFileName(uri.LocalPath);
                    var oldBlobClient = containerClient.GetBlobClient(oldBlobName);
                    await oldBlobClient.DeleteIfExistsAsync();
                }
                catch { }
            }

            var uniqueFileName = $"{Guid.NewGuid()}{Path.GetExtension(imageFile.FileName)}";
            var blobClient = containerClient.GetBlobClient(uniqueFileName);

            using (var stream = imageFile.OpenReadStream())
            {
                var uploadOptions = new BlobUploadOptions
                {
                    HttpHeaders = new BlobHttpHeaders { ContentType = imageFile.ContentType }
                };
                await blobClient.UploadAsync(stream, uploadOptions);
            }

            var relativePath = blobClient.Uri.ToString();
            user.Avatar = relativePath;

            await _userRepo.UpdateUserAsync(user);

            return relativePath;
        }

        public async Task<bool> VerifyOtpAsync(string username, string otp)
        {
            var user = await _userRepo.GetUserByUsernameAsync(username);

            if (user == null)
            {
                throw new KeyNotFoundException("Username is not exist");
            }

            if (string.IsNullOrEmpty(user.OtpCode) || user.OtpCode != otp)
            {
                throw new Exception("OTP is incorrect");
            }

            if (user.OtpExpiry <= DateTime.UtcNow)
            {
                throw new Exception("OTP has expired.");
            }

            return true;
        }
    }
}
