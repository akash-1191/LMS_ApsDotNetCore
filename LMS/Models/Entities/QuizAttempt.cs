using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LMS.Models.Entities
{
    public class QuizAttempt
    {

        [Key]
        public int AttemptId { get; set; }

        [Required]
        
        public int UserId { get; set; }

        [Required]
       
        public int CourseId { get; set; }

        [Required]
       
        public int QuizId { get; set; }

        public int Score { get; set; }

        public int TotalMarks { get; set; }

        public bool IsPassed { get; set; }

        public bool IsAttempted { get; set; } = true;

        public DateTime AttemptDate { get; set; } = DateTime.UtcNow;

      
        public  User User { get; set; }   
        public  Course Course { get; set; } 
        public  Quiz Quiz { get; set; }
    }
}
