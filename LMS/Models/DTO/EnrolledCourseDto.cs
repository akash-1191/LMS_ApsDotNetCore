namespace LMS.Models.DTO
{
    public class EnrolledCourseDto
    {
        public int EnrollmentId { get; set; }
        public DateTime EnrolledDate { get; set; }
        public bool IsCompleted { get; set; }
        public int CourseId { get; set; }
        public string CourseTitle { get; set; } = null!;
        public string CourseDescription { get; set; } = null!;
        public string ThumbnailUrl { get; set; } = null!;
        public string InstructorName { get; set; } = null!;
        public bool IsEnrolled { get; set; } = true;
    }
}
