using System.ComponentModel.DataAnnotations;

namespace LMS.Models.DTOs
{
    public class UnitContentCreateDto
    {
        [Required(ErrorMessage = "Video file is required.")]
        public IFormFile File { get; set; }


        [Required(ErrorMessage = "Duration is required.")]
        [Range(1, 14400, ErrorMessage = "Duration must be between 1 second and 4 hours.")]
        public int Duration { get; set; } // seconds

        [Required(ErrorMessage = "UnitId is required.")]
        public int UnitId { get; set; }    
    }

}
