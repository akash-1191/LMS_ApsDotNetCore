using LMS.Models.Entities;

namespace LMS.Repositories
{
    public interface IUserRepository
    {
        Task<User> GetUserByEmailAsync(string email);
        Task<User> GetUserByIdAsync(int userId);
        Task<User> AddUserAsync(User user);
        Task<User> UpdateUserAsync(User user);
        Task<User> GetUserWithRoleByEmailAsync(string email);
        Task<User> GetUserProfileByEmailAsync(string email);
    }
}
