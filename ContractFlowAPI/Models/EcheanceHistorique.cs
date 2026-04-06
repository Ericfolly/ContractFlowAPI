using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace ContractFlowAPI.Models
{
    public class EcheanceHistorique
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int ContratId { get; set; }

        [Required]
        public DateTime DateEcheancePrevue { get; set; }

        public DateTime? DateEcheanceReelle { get; set; }

        [Required]
        [MaxLength(20)]
        public string StatutAvant { get; set; } = string.Empty;

        [Required]
        [MaxLength(20)]
        public string StatutApres { get; set; } = string.Empty;

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal MontantDu { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal? MontantPaye { get; set; }

        public DateTime DateTraitement { get; set; } = DateTime.Now;

        [MaxLength(500)]
        public string? Observations { get; set; }

        // Navigation
        [ForeignKey("ContratId")]
        public Contrat? Contrat { get; set; }
    }
}
