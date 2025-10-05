using System.ComponentModel.DataAnnotations;

namespace LMS.Models.Entities
{
    public class Question
    {
        [Key]
        public int QuestionId { get; set; }

        [Required]
        public string Text { get; set; }

        [Required]
        public string Options { get; set; } // JSON string for options

        [Required]
        public string CorrectAnswer { get; set; }

        // Foreign Key
        public int QuizId { get; set; }
        public Quiz Quiz { get; set; }
    }
}
