using System.ComponentModel.DataAnnotations;

namespace LMS.Models.DTOs
{
    public class CourseCreateDto
    {
        [Required, StringLength(200)]
        public string Title { get; set; }

        [Required]
        public string Description { get; set; }

        [Required]
        public IFormFile ThumbnailUrl { get; set; }
       
    }
}

