using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace frontcore.Models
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

        public int? DemandeId { get; set; }
        public Demande? Demande { get; set; }
    }
}
