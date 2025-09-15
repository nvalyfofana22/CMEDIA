using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace frontcore.Models
{
    public class Role : Model
    {
        public Role()
        {
            this.Permissions = new List<Permission>();
        }

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required(ErrorMessage = "Le nom est obligatoire")]
        [MaxLength(255)]
        public string? Name { get; set; }

        public List<Permission>? Permissions { get; set; }

        [JsonIgnore]
        public List<User>? Users { get; set; }
    }
}
