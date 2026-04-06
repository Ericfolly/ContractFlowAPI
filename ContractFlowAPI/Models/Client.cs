using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace ContractFlowAPI.Models
{
    public class Client
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Nom { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string Prenom { get; set; } = string.Empty;

        [Required]
        [MaxLength(255)]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [MaxLength(20)]
        public string? Telephone { get; set; }

        [Required]
        public DateTime DateNaissance { get; set; }

        [MaxLength(500)]
        public string? Adresse { get; set; }

        [MaxLength(10)]
        public string? CodePostal { get; set; }

        [MaxLength(100)]
        public string? Ville { get; set; }

        public DateTime DateCreation { get; set; } = DateTime.Now;

        [Required]
        [MaxLength(20)]
        public string Statut { get; set; } = "ACTIF";

        [MaxLength(1000)]
        public string? Observation { get; set; }

        // Navigation properties
        public ICollection<Contrat> Contrats { get; set; } = new List<Contrat>();
        public ICollection<AdresseLivraison> AdressesLivraison { get; set; } = new List<AdresseLivraison>();

    }
}
