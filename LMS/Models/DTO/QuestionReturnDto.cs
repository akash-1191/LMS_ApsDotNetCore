namespace LMS.Models.DTO
{
    public class QuestionReturnDto
    {
        public int QuestionId { get; set; }
        public string Text { get; set; }
        public string Options { get; set; }
        public string CorrectAnswer { get; set; }
        public int QuizId { get; set; }
    }
}
