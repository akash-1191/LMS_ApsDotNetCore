namespace LMS.Models.DTO
{
    public class QuizReturnDto
    {
        public int QuizId { get; set; }
        public string Title { get; set; }
        public int Duration { get; set; }
        public int CourseId { get; set; }
        public string Message { get; set; }
    }
}
