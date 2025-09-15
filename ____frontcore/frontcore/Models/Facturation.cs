using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace frontcore.Models
{
    public class Facturation : Model
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required(ErrorMessage = "Le reference est obligatoire")]
        [MaxLength(250)]
        public string? Reference { get; set; }

        [Required(ErrorMessage = "Le montant est obligatoire")]
        public int Montant { get; set; }

        [MaxLength(250)]
        public string? Observation { get; set; }

        [MaxLength(50)]
        public string? State { get; set; }

        public int? DemandeId { get; set; }
        public Demande? Demande { get; set; }
    }
}
