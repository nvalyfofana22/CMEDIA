using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace backcore.Models
{
    public class Contactus : Model
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required(ErrorMessage = "Le nom est obligatoire")]
        [MaxLength(255)]
        public string? Name { get; set; }

        [Required(ErrorMessage = "L'email est obligatoire")]
        [MaxLength(255)]
        public string? Email { get; set; }

        public int? Phone { get; set; }

        [Required(ErrorMessage = "Le message est obligatoire")]
        [MaxLength(255)]
        public string? Message { get; set; }


    }
}
