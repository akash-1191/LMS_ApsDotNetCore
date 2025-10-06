using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace LMS.Models.Entities
{
    public class Role
    {
        [Key]
        public int RoleId { get; set; }

        [Required, StringLength(50)]
        public string RoleName { get; set; }

        [JsonIgnore]
        public ICollection<User> Users { get; set; }


    }
}
