using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace ContractFlowAPI.Models
{
    public class Produit
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int TypeContratId { get; set; }

        [Required]
        [MaxLength(100)]
        public string Nom { get; set; } = string.Empty;

        [MaxLength(500)]
        public string? Description { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal MontantPrimeBase { get; set; }

        [Column(TypeName = "decimal(5,2)")]
        public decimal? TauxFraisGestion { get; set; }

        [MaxLength(4000)]
        public string? Garanties { get; set; } // JSON

        public bool Actif { get; set; } = true;

        // Navigation
        [ForeignKey("TypeContratId")]
        public TypeContrat? TypeContrat { get; set; }

        public ICollection<Contrat> Contrats { get; set; } = new List<Contrat>();
    }
}
