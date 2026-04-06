using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace ContractFlowAPI.Models
{
    public class TypeContrat
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(20)]
        public string Code { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string Libelle { get; set; } = string.Empty;

        [MaxLength(500)]
        public string? Description { get; set; }

        [Column(TypeName = "decimal(5,2)")]
        public decimal? TauxPrimeMin { get; set; }

        [Column(TypeName = "decimal(5,2)")]
        public decimal? TauxPrimeMax { get; set; }

        public bool Actif { get; set; } = true;

        // Navigation
        public ICollection<Produit> Produits { get; set; } = new List<Produit>();
        public ICollection<Contrat> Contrats { get; set; } = new List<Contrat>();
    }
}
