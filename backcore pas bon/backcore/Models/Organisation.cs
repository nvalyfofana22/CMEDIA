using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using System.Diagnostics;

namespace backcore.Models
{
    public class Organisation : Model
    {
        public Organisation()
        {
            this.Activites = new List<Activite>();
        }

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required(ErrorMessage = "Le nom est obligatoire")]
        [MaxLength(255)]
        public string? Name { get; set; }

        [Required(ErrorMessage = "L'email est obligatoire")]
        [MaxLength(255)]
        public string? Email { get; set; }

        public string? Address { get; set; }

        public string? Phone { get; set; }

        public List<Activite> Activites { get; set; }

        [JsonIgnore]
        public List<Demande>? Demandes { get; set; }
    }
}
