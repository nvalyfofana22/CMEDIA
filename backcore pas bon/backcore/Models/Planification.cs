using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace backcore.Models
{
    public class Planification : Model
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required(ErrorMessage = "Le date de debut est obligatoire")]
        public DateTime StartAt { get; set; }

        [Required(ErrorMessage = "Le date de fin est obligatoire")]
        public DateTime EndAt { get; set; }

        public int? DemandeId { get; set; }
        public Demande? Demande { get; set; }

        public int UserId { get; set; }
        public User? User { get; set; }
    }
}
