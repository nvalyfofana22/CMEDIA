using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace frontcore.Models
{
    public class Activite : Model
    {
        public Activite()
        {
            this.Organisations = new List<Organisation>();
        }

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required(ErrorMessage = "Le nom est obligatoire")]
        [MaxLength(255)]
        public string? Name { get; set; }

        [JsonIgnore]
        public List<Organisation>? Organisations { get; set; }
    }
}
