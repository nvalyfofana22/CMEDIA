using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace frontcore.Models
{
    public class Demande : Model
    {
        public Demande()
        {
            this.Comments = new List<Comment>();
        }

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [MaxLength(255)]
        public string? Identifiant { get; set; }

        [Required(ErrorMessage = "Le date de debut est obligatoire")]
        public DateTime StartAt { get; set; }

        [Required(ErrorMessage = "Le date de fin est obligatoire")]
        public DateTime EndAt { get; set; }

        [Required(ErrorMessage = "Le lieu est obligatoire")]
        [MaxLength(255)]
        public string? Place { get; set; }

        [MaxLength(255)]
        public string? Description { get; set; }

        [MaxLength(255)]
        public string? Task { get; set; }

        public bool IsConforme { get; set; } = true;

        public bool IsPlanifier { get; set; } = false;

        // public bool? IsPicture { get; set; } = null;

        public bool? IsRealiser { get; set; } = null;

        public string? ProcessId { get; set; }

        public bool? IsPubliReportage { get; set; } = null;

        public int? UserAttachId { get; set; }

        public string? UserAttachType { get; set; }

        public DateTime? ClotureAt { get; set; }

        [Required(ErrorMessage = "Le cannal est obligatoire")]
        public int ChannelId { get; set; }
        public Channel? Channel { get; set; }

        public List<Comment>? Comments { get; set; }

        public int DemandeurId { get; set; }
        public Demandeur? Demandeur { get; set; }

        public int? UserId { get; set; }
        public User? User { get; set; }

        public int? UserPhotoId { get; set; }

        public List<File>? Files { get; set; }

        [JsonIgnore]
        public List<Facturation>? Facturations { get; set; }

        public int? OrganisationId { get; set; }
        public Organisation? Organisation { get; set; }

        [JsonIgnore]
        public List<Planification>? Planifications { get; set; }

        public bool IsReaffectation { get; set; } = false;
    }
}
