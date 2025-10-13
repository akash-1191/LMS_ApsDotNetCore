using System.ComponentModel.DataAnnotations;

namespace LMS.Models.Entities
{
    public class Unit
    {
        [Key]   
        public int UnitId { get; set; }

        [Required, StringLength(200)]
        public string Title { get; set; }

        public int Order { get; set; }

   
        public int CourseId { get; set; }
        public Course Course { get; set; }

        // Navigation
        public ICollection<UnitContent> Contents { get; set; }
        //public ICollection<Quiz> Quizzes { get; set; }
        public  ICollection<UserUnitProgress> UserUnitProgresses { get; set; }

    }
}
