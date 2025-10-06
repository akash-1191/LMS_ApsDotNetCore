using LMS.Models.Entities;
using LMS.Repositories;

namespace LMS.Services
{
    public class AdminService : IAdminService
    {


        private readonly IAdminRepository _adminRepository;

        public AdminService(IAdminRepository adminRepository)
        {
            _adminRepository = adminRepository;
        }

        public Task<List<User>> GetPendingInstructorsAsync()
        {
            return _adminRepository.GetPendingInstructorsAsync();
        }

        public Task<bool> ApproveInstructorAsync(int id)
        {
            return _adminRepository.ApproveInstructorAsync(id);
        }

        public Task<bool> RejectInstructorAsync(int id, string reason)
        {
            return _adminRepository.RejectInstructorAsync(id, reason);
        }


        public Task<List<User>> GetAllInstructorsAsync()
        {
            return _adminRepository.GetAllInstructorsAsync();
        }

        //actice and diactive acount
        public Task<bool> SetUserActiveStatusAsync(int userId, bool isActive)
        {
            return _adminRepository.SetUserActiveStatusAsync(userId, isActive);
        }

        //get aal learner
        public Task<List<User>> GetAllLearnersAsync()
        {
            return _adminRepository.GetAllLearnersAsync();
        }
    }

}
