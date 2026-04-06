using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace ContractFlowAPI.Models
{
    public class Contrat
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required]
        public int ClientId { get; set; }

        [Required]
        [MaxLength(50)]
        public string NumeroContrat { get; set; } = string.Empty;

        [Required]
        public int TypeContratId { get; set; }

        [Required]
        public int ProduitId { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal MontantPrime { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal? MontantCapital { get; set; }

        [Required]
        [MaxLength(20)]
        public string FrequencePaiement { get; set; } = "ANNUEL";

        [Required]
        public DateTime DateSouscription { get; set; }

        [Required]
        public DateTime DateEffet { get; set; }

        public DateTime? DateEcheance { get; set; }

        [Required]
        [MaxLength(20)]
        public string Statut { get; set; } = "ACTIF";

        public DateTime? DateResiliation { get; set; }

        [MaxLength(255)]
        public string? MotifResiliation { get; set; }

        [Column(TypeName = "decimal(5,2)")]
        public decimal? TauxFraisGestion { get; set; }

        [MaxLength(255)]
        public string? Beneficiaire { get; set; }

        [MaxLength(1000)]
        public string? Observations { get; set; }

        public DateTime DateCreation { get; set; } = DateTime.Now;

        public DateTime? DateModification { get; set; }

        // Navigation properties
        [ForeignKey("ClientId")]
        public Client? Client { get; set; }

        [ForeignKey("TypeContratId")]
        public TypeContrat? TypeContrat { get; set; }

        [ForeignKey("ProduitId")]
        public Produit? Produit { get; set; }

        public ICollection<Paiement> Paiements { get; set; } = new List<Paiement>();
        public ICollection<Avenant> Avenants { get; set; } = new List<Avenant>();
    }
}
