using System.ComponentModel.DataAnnotations;

namespace LMS.Models.Entities
{
    public class Certificate
    {
        [Key]
        public int CertificateId { get; set; }

        [Required]
        public string CertificateUrl { get; set; }

        public DateTime IssueDate { get; set; } = DateTime.Now;

       
        public int UserId { get; set; }
        public User User { get; set; }

        public int CourseId { get; set; }
        public Course Course { get; set; }
    }
}
