using System.ComponentModel.DataAnnotations;

namespace LMS.Models.Entities
{
    public class Result
    {
        [Key]
        public int ResultId { get; set; }

        public int Score { get; set; }
        public bool IsPassed { get; set; }

        public DateTime AttemptedDate { get; set; } = DateTime.Now;

        // Foreign Keys
        public int UserId { get; set; }
        public User User { get; set; }

        public int QuizId { get; set; }
        public Quiz Quiz { get; set; }
    }
}
