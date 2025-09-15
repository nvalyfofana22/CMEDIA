using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace backcore.Models
{
    public class Service : Model
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required(ErrorMessage = "Le nom est obligatoire")]
        [MaxLength(255)]
        public string? Name { get; set; }

        public bool IsDefault { get; set; } = false;

        public bool IsPicture { get; set; } = false;

        [JsonIgnore]
        public List<User>? Users { get; set; }
    }
}
