namespace LMS.Models.DTO
{
    public class returbCourseDto
    {
        public int CourseId { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string ThumbnailUrl { get; set; }
        public int InstructorId { get; set; }
        public string ApprovalStatus { get; set; }
    }
}
