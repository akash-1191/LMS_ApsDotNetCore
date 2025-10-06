using LMS.Models.Entities;

namespace LMS.Repositories
{
    public interface IAdminRepository
    {
        Task<List<User>> GetPendingInstructorsAsync();
        Task<bool> ApproveInstructorAsync(int id);
        Task<bool> RejectInstructorAsync(int id, string reason);

        Task<List<User>> GetAllInstructorsAsync();

        Task<bool> SetUserActiveStatusAsync(int userId, bool isActive);

        Task<List<User>> GetAllLearnersAsync();
    }
}
