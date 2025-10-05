using LMS.Models.DTO;

namespace LMS.Interfaces
{
        public interface IUserService
        {
        Task<string> RegisterAsync(RegisterDto dto);
        Task UpdateProfileAsync(int userId, UpdateProfileDto dto);

        Task<AuthResponseDto> LoginAsync(LoginDto dto);
        Task<UserProfileDto> GetUserProfileAsync(string email);
    }

}
