using System.ComponentModel.DataAnnotations;

namespace LMS.Models.DTO
{
    public class UpdateProfileDto
    {
        public string? FullName { get; set; }
        [Range(1000000000, 9999999999, ErrorMessage = "Phone number must be exactly 10 digits.")]
        public long? PhoneNumber { get; set; }
        public int? age { get; set; }
        public string? Gender { get; set; }
        public string? Address { get; set; }
  
    }
    public class UpdateProfilePicDto
    {
        public IFormFile? ProfilePicFile { get; set; }
    }
}
