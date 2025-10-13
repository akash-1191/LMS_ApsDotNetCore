using System.ComponentModel.DataAnnotations;

namespace LMS.Models.Entities
{
    public class Course
    {
        [Key]
        public int CourseId { get; set; }

        [Required, StringLength(200)]
        public string Title { get; set; }

        [Required]
        public string Description { get; set; }

        [StringLength(500)]
        public string ThumbnailUrl { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.Now;

        public string ApprovalStatus { get; set; } = "Pending"; //"Pending", "Approved", "Rejected"

        public string? RejectionReason { get; set; }
        public int InstructorId { get; set; }
        public User Instructor { get; set; }

        public ICollection<Unit> Units { get; set; }
        public ICollection<Enrollment> Enrollments { get; set; }
        public ICollection<Quiz> Quizzes { get; set; }
        public  ICollection<UserUnitProgress> UserUnitProgresses { get; set; }
        public  ICollection<QuizAttempt> QuizAttempts { get; set; }
    }
}
