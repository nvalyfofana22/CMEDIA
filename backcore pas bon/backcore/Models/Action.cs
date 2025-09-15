using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using static backcore.Repositories.Enums;

namespace backcore.Models
{
    public class Action : Model
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        public TypeActions Type { get; set; }

        [Required(ErrorMessage = "Le description est obligatoire")]
        [MaxLength(255)]
        public string? Description { get; set; }

        public int? AttachId { get; set; }

        public string? AttachType { get; set; }

        public int? UserAttachId { get; set; }

        public string? UserAttachType { get; set; }
    }
}
