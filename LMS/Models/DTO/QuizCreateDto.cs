using System.ComponentModel.DataAnnotations;

namespace LMS.Models.DTO
{
    public class QuizCreateDto
    {
        [Required, StringLength(200)]
        public string Title { get; set; }

        [Required]
        public int Duration { get; set; } // minutes
        [Required]
        public int CourseId { get; set; }
    }
}
