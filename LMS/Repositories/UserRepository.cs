using LMS.Data;
using LMS.Interfaces;
using LMS.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace LMS.Repositories
{
    public class UserRepository:IUserRepository
    {
        private readonly LmsDbContext _context;

        public UserRepository(LmsDbContext context)
        {
            _context = context;
        }

            public async Task<User> GetUserByEmailAsync(string email)
               => await _context.Users.FirstOrDefaultAsync(u => u.Email == email);


        public async Task<User> GetUserByIdAsync(int userId)
            => await _context.Users.FirstOrDefaultAsync(u => u.UserId == userId);

        public async Task<User> AddUserAsync(User user)
        {
            _context.Users.Add(user);
            await _context.SaveChangesAsync();
            return user;
        }

        //update ka code
        public async Task<User> UpdateUserAsync(User user)
        {
            _context.Users.Update(user);
            await _context.SaveChangesAsync();
            return user;
        }


        //login repo
        public async Task<User> GetUserWithRoleByEmailAsync(string email)
        {
            return await _context.Users
                .Include(u => u.Role)
                .FirstOrDefaultAsync(u => u.Email == email);
        }

        //get profile data

        public async Task<User> GetUserProfileByEmailAsync(string email)
        {
            return await _context.Users
                .Include(u => u.Role)
                .FirstOrDefaultAsync(u => u.Email == email);
        }
    }
}
