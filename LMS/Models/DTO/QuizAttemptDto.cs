namespace LMS.Models.DTO
{
    public class QuizAttemptDto
    {
        public int UserId { get; set; }
        public int CourseId { get; set; }
        public int QuizId { get; set; }
        public int Score { get; set; }
        public int TotalMarks { get; set; }
        public bool IsPassed { get; set; }
    }

    public class QuizAttemptResponseDto
    {
        public int AttemptId { get; set; }
        public int UserId { get; set; }
        public int CourseId { get; set; }
        public int QuizId { get; set; }
        public int Score { get; set; }
        public int TotalMarks { get; set; }
        public bool IsPassed { get; set; }
        public string UserName { get; set; }
        public string QuizTitle { get; set; }
        public String coursename { get;  set; }
        public DateTime AttemptDate { get; set; }
    }
}
