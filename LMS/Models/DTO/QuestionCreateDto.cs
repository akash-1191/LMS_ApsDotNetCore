using System.ComponentModel.DataAnnotations;

namespace LMS.Models.DTO
{
    public class QuestionCreateDto
    {
        [Required(ErrorMessage = "Question text is required.")]
        public string Text { get; set; }

        [Required(ErrorMessage = "Options are required.")]
        public string Options { get; set; } // JSON string

        [Required(ErrorMessage = "Correct answer is required.")]
        public string CorrectAnswer { get; set; }

        [Required(ErrorMessage = "QuizId is required.")]
        public int QuizId { get; set; }
    }
}
