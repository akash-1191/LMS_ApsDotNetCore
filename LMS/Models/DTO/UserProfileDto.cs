namespace LMS.Models.DTO
{
    public class UserProfileDto
    {
        public int UserId { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Role { get; set; }
        public string ProfilePic { get; set; }
        public string PhoneNumber { get; set; }
        public string Address { get; set; }
        public int? Age { get; set; }
        public string Gender { get; set; }
        public bool IsProfileComplete { get; set; }
        public string ApprovalStatus { get; set; }
        public string RejectionReason { get; set; }
    }
}
