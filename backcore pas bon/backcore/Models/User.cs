using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using static backcore.Repositories.Enums;

namespace backcore.Models
{
    public class User : Model
    {
        public User()
        {
            this.Roles = new List<Role>();
        }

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
        //[MinLength(8, ErrorMessage = "Le mot de passe doit contenir 8 caracteres au minimun"), MaxLength(255)]
        public string? Password { get; set; }

        public SexePeople? Sexe { get; set; }

        [MaxLength(255)]
        public string? Address { get; set; }

        [MaxLength(255)]
        public string? Phone { get; set; }

        public string? RefreshToken { get; set; } = string.Empty;

        public DateTime? TokenCreated { get; set; } = DateTime.Now;

        public DateTime? TokenExpires { get; set; } = DateTime.Now;

        public List<Role> Roles { get; set; }

        public int FonctionId { get; set; }
        public Fonction? Fonction { get; set; }

        public int ServiceId { get; set; }
        public Service? Service { get; set; }

        public List<Planification>? Planifications { get; set; }

        public List<Demande>? Demandes { get; set; }

        public bool isChef { get; set; } = false;

        public bool isSuperviseur { get; set; } = false;
    }
}
