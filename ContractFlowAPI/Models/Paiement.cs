using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace ContractFlowAPI.Models
{
    public class Paiement
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required]
        public int ContratId { get; set; }

        [Required]
        public DateTime DatePaiement { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Montant { get; set; }

        [Required]
        [MaxLength(50)]
        public string ModePaiement { get; set; } = string.Empty;

        [MaxLength(100)]
        public string? Reference { get; set; }

        [Required]
        [MaxLength(20)]
        public string Statut { get; set; } = "VALIDE";

        public DateTime? DateValidation { get; set; }

        [MaxLength(500)]
        public string? Observations { get; set; }

        // Navigation
        [ForeignKey("ContratId")]
        public Contrat? Contrat { get; set; }
    }
}
