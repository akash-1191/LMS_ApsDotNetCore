using System.ComponentModel.DataAnnotations;

namespace LMS.Models.Entities
{
    public class UnitContent
    {

        [Key]
        public int ContentId { get; set; }

        [Required, StringLength(500)]
        public string FilePath { get; set; }

        public int Duration { get; set; } // Seconds (for video)

        // Foreign Key
        public int UnitId { get; set; }
        public Unit Unit { get; set; }
    }
}
