using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LMS.Models.Entities
{
    public class UserUnitProgress
    {
        [Key]
        public int ProgressId { get; set; }

        [Required]
       
        public int UserId { get; set; }

        [Required]
       
        public int CourseId { get; set; }

        [Required]
    
        public int UnitId { get; set; }

        [Required]
        public bool IsCompleted { get; set; }

        public DateTime CompletedDate { get; set; } = DateTime.Now;

        // Navigation Properties
        public virtual User? User { get; set; }
        public virtual Course? Course { get; set; }
        public virtual Unit? Unit { get; set; }
    }
}
