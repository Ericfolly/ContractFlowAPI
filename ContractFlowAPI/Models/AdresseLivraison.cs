using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace ContractFlowAPI.Models
{
    public class AdresseLivraison
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int ClientId { get; set; }

        [Required]
        [MaxLength(500)]
        public string Adresse { get; set; } = string.Empty;

        [Required]
        [MaxLength(10)]
        public string CodePostal { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string Ville { get; set; } = string.Empty;

        [Required]
        [MaxLength(20)]
        public string Type { get; set; } = "PRINCIPALE";

        public bool Actif { get; set; } = true;

        // Navigation
        [ForeignKey("ClientId")]
        public Client? Client { get; set; }
    }
}
