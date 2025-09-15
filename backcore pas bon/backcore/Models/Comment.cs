using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using static backcore.Repositories.Enums;

namespace backcore.Models
{
    public class Comment : Model
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        //[Required(ErrorMessage = "L'objet est obligatoire")]
        [MaxLength(255)]
        public string? Subject { get; set; }

        //[Required(ErrorMessage = "La description est obligatoire")]
        [MaxLength(255)]
        public string? Description { get; set; }

        public TypeComments Type { get; set; }

        [Required(ErrorMessage = "La demande est obligatoire")]
        public int DemandeId { get; set; }
        public Demande? Demande { get; set; }

        //[Required(ErrorMessage = "Le motif est obligatoire")]
        public int? MotifId { get; set; }
        public Motif? Motif { get; set; }

        public DateTime? ReportageAt { get; set; }
    }
}
