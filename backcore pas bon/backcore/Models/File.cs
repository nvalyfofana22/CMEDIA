using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace backcore.Models
{
    public class File : Model
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required(ErrorMessage = "Le nom est obligatoire")]
        [MaxLength(250)]
        public string? Name { get; set; }

        [Required(ErrorMessage = "Le chemin est obligatoire")]
        [MaxLength(250)]
        public string? Path { get; set; }

        public int? Page { get; set; }

        public DateTime? ParutionAt { get; set; }

        public int? UserAttachId { get; set; }

        public string? UserAttachType { get; set; }

        public int? ModelAttachId { get; set; }

        public string? ModelAttachType { get; set; }

        public int? DemandeId { get; set; }
        public Demande? Demande { get; set; }
    }
}
