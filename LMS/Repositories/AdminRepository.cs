using LMS.Data;
using LMS.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace LMS.Repositories
{
    public class AdminRepository:IAdminRepository
    {
        private readonly LmsDbContext _context;

        public AdminRepository(LmsDbContext context)
        {
            _context = context;
        }

        public async Task<List<User>> GetPendingInstructorsAsync()
        {
            return await _context.Users
                .Include(u => u.Role)
                .Where(u => u.Role.RoleName == "Instructor" && u.ApprovalStatus == "Pending")
                .ToListAsync();
        }

        public async Task<bool> ApproveInstructorAsync(int id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null) return false;

            user.ApprovalStatus = "Approved";
            user.RejectionReason = null;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> RejectInstructorAsync(int id, string reason)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null) return false;

            user.ApprovalStatus = "Rejected";
            user.RejectionReason = reason;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<List<User>> GetAllInstructorsAsync()
        {
            return await _context.Users
                .Include(u => u.Role)
                .Where(u => u.Role.RoleName == "Instructor")
                .ToListAsync();
        }

        //active account or not
        public async Task<bool> SetUserActiveStatusAsync(int userId, bool isActive)
        {
            var user = await _context.Users.FindAsync(userId);
            if (user == null) return false;

            user.IsActive = isActive;

            //  Update ApprovalStatus automatically
            if (isActive)
                user.ApprovalStatus = "Approved";
            else
                user.ApprovalStatus = "Pending";

            await _context.SaveChangesAsync();
            return true;
        }

        //gets aall learner

        public async Task<List<User>> GetAllLearnersAsync()
        {
            return await _context.Users
                .Where(u => u.Role.RoleName == "Learner")
                .ToListAsync();
        }
    }
}
