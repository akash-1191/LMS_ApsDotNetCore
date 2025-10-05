using System.ComponentModel.DataAnnotations;

namespace LMS.Models.Entities
{
    public class Quiz
    {
        [Key]
        public int QuizId { get; set; }

        [Required, StringLength(200)]
        public string Title { get; set; }

        public int Duration { get; set; } 

       
        public int UnitId { get; set; }
        public Unit Unit { get; set; }

        // Navigation
        public ICollection<Question> Questions { get; set; }
    }
}
