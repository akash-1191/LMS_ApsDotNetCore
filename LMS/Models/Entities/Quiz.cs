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



        public int CourseId { get; set; }
        public Course Course { get; set; }

        // Navigation
        public ICollection<Question> Questions { get; set; }
        public  ICollection<QuizAttempt> QuizAttempts { get; set; }
    }
}
