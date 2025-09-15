using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using static frontcore.Repositories.Enums;

namespace frontcore.Models
{
    public class Comment : Model
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required(ErrorMessage = "L'objet est obligatoire")]
        [MaxLength(255)]
        public string? Subject { get; set; }

        [Required(ErrorMessage = "La description est obligatoire")]
        [MaxLength(255)]
        public string? Description { get; set; }

        public TypeComments Type { get; set; }

        [JsonIgnore]
        [Required(ErrorMessage = "La demande est obligatoire")]
        public int DemandeId { get; set; }
        [JsonIgnore]
        public Demande? Demande { get; set; }

        public DateTime? ReportageAt { get; set; }
    }
}
