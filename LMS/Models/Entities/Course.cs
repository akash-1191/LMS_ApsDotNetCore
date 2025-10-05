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


        public int InstructorId { get; set; }
        public User Instructor { get; set; }

        public ICollection<Unit> Units { get; set; }
        public ICollection<Enrollment> Enrollments { get; set; }
    }
}
