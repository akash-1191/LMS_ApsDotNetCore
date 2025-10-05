using System.ComponentModel.DataAnnotations;

namespace LMS.Models.Entities
{
    public class Enrollment
    {
        [Key]
        public int EnrollmentId { get; set; }

        public DateTime EnrolledDate { get; set; } = DateTime.Now;
        public bool IsCompleted { get; set; }

        // Foreign Keys
        public int UserId { get; set; }
        public User User { get; set; }

        public int CourseId { get; set; }
        public Course Course { get; set; }
    }
}
