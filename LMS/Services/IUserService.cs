using LMS.Models.DTO;

namespace LMS.Services
{
        public interface IUserService
        {
        Task<string> RegisterAsync(RegisterDto dto);
        Task<AuthResponseDto> LoginAsync(LoginDto dto);
        Task<UserProfileDto> GetUserProfileAsync(string email);

        Task UpdateProfileInfoAsync(int userId, UpdateProfileDto dto);
        Task UpdateProfilePicAsync(int userId, UpdateProfilePicDto dto);
    }

}
