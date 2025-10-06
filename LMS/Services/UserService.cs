using System.Data;
using System.Security.Cryptography;
using System.Text;
using LMS.Helpers;
using LMS.Models.DTO;
using LMS.Models.Entities;
using LMS.Repositories;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace LMS.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepo;
        private readonly IWebHostEnvironment _env;
        private readonly JwtTokenGenerator _jwtTokenGenerator;
        
        public UserService(IUserRepository userRepo, IWebHostEnvironment env,JwtTokenGenerator jwtTokenGenerator)
        {
            _userRepo = userRepo;
            _env = env;
            _jwtTokenGenerator=jwtTokenGenerator;
        }

        public async Task<string> RegisterAsync([FromBody] RegisterDto dto)
        {
            if (dto.RoleId == RoleConstants.Admin)
                return "Invalid role Cannot register";


            var existingUser = await _userRepo.GetUserByEmailAsync(dto.Email);
            if (existingUser != null)
                return "Email already registered!";

            // Hash Password
            using var sha256 = SHA256.Create();
            var hashedBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(dto.Password));
            var hashedPassword = BitConverter.ToString(hashedBytes).Replace("-", "").ToLower();


            string approvalStatus = dto.RoleId == RoleConstants.Instructor ? "Pending" : "Approved";

            var newUser = new User
            {
                FullName = dto.FullName,
                Email = dto.Email,
                Password = hashedPassword,
                RoleId = dto.RoleId,
                IsActive = true,
                IsProfileComplete = false,
                CreatedDate = DateTime.Now,
                ApprovalStatus = approvalStatus,
                RejectionReason = null,

            };

            await _userRepo.AddUserAsync(newUser);
            return "Registration successful!";
        }



        //update profile
        public async Task UpdateProfileInfoAsync(int userId, UpdateProfileDto dto)
        {
            var user = await _userRepo.GetUserByIdAsync(userId);
            if (user == null) throw new Exception("User not found");

            user.FullName = dto.FullName ?? user.FullName;
            user.PhoneNumber = dto.PhoneNumber ?? user.PhoneNumber;
            user.age = dto.age ?? user.age;
            user.Gender = dto.Gender ?? user.Gender;
            user.Address = dto.Address ?? user.Address;

            user.IsProfileComplete = CheckProfileComplete(user);

            await _userRepo.UpdateUserAsync(user);
        }

        //Only pic update
        public async Task UpdateProfilePicAsync(int userId, UpdateProfilePicDto dto)
        {
            var user = await _userRepo.GetUserByIdAsync(userId);
            if (user == null) throw new Exception("User not found");
            if (dto.ProfilePicFile == null) throw new Exception("Profile picture is required");

            var uploadsFolder = Path.Combine(
                _env?.WebRootPath ?? throw new Exception("WebRootPath is null"), "public");

            if (!Directory.Exists(uploadsFolder))
                Directory.CreateDirectory(uploadsFolder);

            // delete old pic if exist
            if (!string.IsNullOrEmpty(user.ProfilePic))
            {
                var oldFile = Path.Combine(_env.WebRootPath, user.ProfilePic.TrimStart('/')
                    .Replace('/', Path.DirectorySeparatorChar));

                if (File.Exists(oldFile))
                    File.Delete(oldFile);
            }

            // upload new file
            var fileName = Guid.NewGuid() + Path.GetExtension(dto.ProfilePicFile.FileName);
            var filePath = Path.Combine(uploadsFolder, fileName);
            using var stream = new FileStream(filePath, FileMode.Create);
            await dto.ProfilePicFile.CopyToAsync(stream);

            user.ProfilePic = "/public/" + fileName;
            user.IsProfileComplete = CheckProfileComplete(user);

            await _userRepo.UpdateUserAsync(user);
        }

        private bool CheckProfileComplete(User user)
        {
            return user.PhoneNumber != null
                && user.age.HasValue
                && !string.IsNullOrEmpty(user.Gender)
                && !string.IsNullOrEmpty(user.Address)
                && !string.IsNullOrEmpty(user.ProfilePic);
        }

        
        //login services
        public async Task<AuthResponseDto> LoginAsync(LoginDto dto)
        {
          
            var user = await _userRepo.GetUserWithRoleByEmailAsync(dto.Email);

            if (user == null)
                throw new Exception("Invalid email or password");

           
            using var sha256 = SHA256.Create();
            var hashedBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(dto.Password));
            var hashedPassword = BitConverter.ToString(hashedBytes).Replace("-", "").ToLower();

           
            if (user.Password != hashedPassword)
                throw new Exception("Invalid email or password");

            if (!user.IsActive)
                throw new Exception("Your account is disabled. Contact support.");

           
            var token = _jwtTokenGenerator.GenerateToken(user);

            return new AuthResponseDto
            {
                Token = token,
                User = new UserDto
                {
                    UserId = user.UserId,
                    FullName = user.FullName,
                    Email = user.Email,
                    Role = user.Role.RoleName,
                    ProfilePic = user.ProfilePic
                }
            };
        }

        //get all profile data of the users

        public async Task<UserProfileDto> GetUserProfileAsync(string email)
        {
            var user = await _userRepo.GetUserProfileByEmailAsync(email);

            if (user == null)
                throw new Exception("User not found.");

            return new UserProfileDto
            {
                UserId = user.UserId,
                FullName = user.FullName,
                Email = user.Email,
                Role = user.Role?.RoleName,
                ProfilePic = user.ProfilePic,
                PhoneNumber = user.PhoneNumber ?.ToString(),
                Address = user.Address,
                Age = user.age,
                Gender = user.Gender,
                IsProfileComplete = user.IsProfileComplete,
                ApprovalStatus = user.ApprovalStatus,
                RejectionReason = user.RejectionReason
            };
        }
    }
}

