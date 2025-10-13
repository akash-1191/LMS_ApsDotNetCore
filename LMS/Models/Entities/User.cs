using System.ComponentModel.DataAnnotations;

namespace LMS.Models.Entities
{
    public class User
    {
        [Key]
        public int UserId { get; set; }

        [Required, StringLength(150)]
        public string FullName { get; set; }

        [Required, StringLength(150)]
        [EmailAddress]
        public string Email { get; set; }

        [Required, StringLength(255)]
        public string Password { get; set; }

        [StringLength(20)]
        public long? PhoneNumber { get; set; }  

        [StringLength(500)]
        public string? ProfilePic { get; set; }


        public int? age { get; set; }

        [StringLength(20)]
        public string? Gender { get; set; }

        [StringLength(500)]
        public string? Address { get; set; } 

        public bool IsActive { get; set; } = true;

        public string ApprovalStatus { get; set; } = "Pending";  // "Pending", "Approved", "Rejected"
        public string? RejectionReason { get; set; }
        public bool IsProfileComplete { get; set; } = false;

        public DateTime CreatedDate { get; set; } = DateTime.Now;


        
        public int RoleId { get; set; }
        public Role Role { get; set; }

        // Navigation
        public ICollection<Enrollment> Enrollments { get; set; }
        public ICollection<Course> Courses { get; set; } // If instructor
        public  ICollection<UserUnitProgress> UserUnitProgresses { get; set; }
        public  ICollection<QuizAttempt> QuizAttempts { get; set; }
    }
}
