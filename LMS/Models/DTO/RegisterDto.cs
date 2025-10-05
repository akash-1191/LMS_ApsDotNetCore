using System.ComponentModel.DataAnnotations;

namespace LMS.Models.DTO
{
    public class RegisterDto
    {
        [Required]
        public string FullName { get; set; }

        [Required, EmailAddress]
        public string Email { get; set; }
      
        public string Password { get; set; }

        [Required]
        public int RoleId { get; set; } // 1,Admin, 2,Instructor, 3,Learner
    }
}
