using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using static frontcore.Repositories.Enums;

namespace frontcore.Models
{
    public class Demandeur : Model
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required(ErrorMessage = "Le nom est obligatoire")]
        [MaxLength(255)]
        public string? Name { get; set; }

        [Required(ErrorMessage = "Le login est obligatoire")]
        [MaxLength(255)]
        public string? Login { get; set; }

        [Required(ErrorMessage = "L'email est obligatoire")]
        [MaxLength(255)]
        public string? Email { get; set; }

        //[Required(ErrorMessage = "Le mot de passe est obligatoire")]
        //[MinLength(8, ErrorMessage = "Le mot de passe doit de 8 caractere minimun"), MaxLength(255)]
        public string? Password { get; set; }

        public SexePeople? Sexe { get; set; }

        [MaxLength(255)]
        public string? Address { get; set; }

        [MaxLength(255)]
        public string? Phone { get; set; }

        [MaxLength(255)]
        public string? Others { get; set; }

        [MaxLength(255)]
        public string? Otp { get; set; }

        public DateTime? VerifytAt { get; set; }

        public string? RefreshToken { get; set; } = string.Empty;

        public DateTime? TokenCreated { get; set; } = DateTime.Now;

        public DateTime? TokenExpires { get; set; } = DateTime.Now;

        [JsonIgnore]
        public List<Demande>? Demandes { get; set; }

        public string? ResetToken { get; set; }
        public DateTime? ResetTokenExpiry { get; set; }

    }
}
