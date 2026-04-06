using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace ContractFlowAPI.Models
{
    public class Avenant
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int ContratId { get; set; }

        [Required]
        public DateTime DateAvenant { get; set; } = DateTime.Now;

        [Column(TypeName = "decimal(18,2)")]
        public decimal? NouveauMontantPrime { get; set; }

        public DateTime? NouvelleDateEffet { get; set; }

        [Required]
        [MaxLength(255)]
        public string Motif { get; set; } = string.Empty;

        [MaxLength(500)]
        public string? DocumentUrl { get; set; }

        [Required]
        [MaxLength(20)]
        public string Statut { get; set; } = "EN_ATTENTE";

        public DateTime? DateValidation { get; set; }

        public int? ValidePar { get; set; }

        [MaxLength(1000)]
        public string? Observations { get; set; }

        // Navigation
        [ForeignKey("ContratId")]
        public Contrat? Contrat { get; set; }

        [ForeignKey("ValidePar")]
        public Utilisateur? Valideur { get; set; }
    }
}
