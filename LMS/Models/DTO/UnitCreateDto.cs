using System.ComponentModel.DataAnnotations;

namespace LMS.Models.DTOs
{
    public class UnitCreateDto
    {
        [Required, StringLength(200)]
        public string Title { get; set; }

        [Required]
        public int CourseId { get; set; }
        [Required]
        public int Order { get; set; }
    }
}

