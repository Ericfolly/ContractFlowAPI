using System.ComponentModel.DataAnnotations;

namespace ContractFlowAPI.FrontServices.DTOs
{
    public class ClientDto
    {
        public int Id { get; set; }

        [Required]
        public string Nom { get; set; } = string.Empty;

        [Required]
        public string Prenom { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        public string? Telephone { get; set; }

        public DateTime DateNaissance { get; set; }

        public string? Adresse { get; set; }

        public string? CodePostal { get; set; }

        public string? Ville { get; set; }

        public string Statut { get; set; } = "ACTIF";
    }

    public class CreateClientDto
    {
        [Required]
        [MaxLength(100)]
        public string Nom { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string Prenom { get; set; } = string.Empty;

        [Required]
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
    }

    public class UpdateClientDto
    {
        [MaxLength(100)]
        public string? Nom { get; set; }

        [MaxLength(100)]
        public string? Prenom { get; set; }

        [EmailAddress]
        public string? Email { get; set; }

        [MaxLength(20)]
        public string? Telephone { get; set; }

        public DateTime? DateNaissance { get; set; }

        [MaxLength(500)]
        public string? Adresse { get; set; }

        [MaxLength(10)]
        public string? CodePostal { get; set; }

        [MaxLength(100)]
        public string? Ville { get; set; }

        [MaxLength(20)]
        public string? Statut { get; set; }
    }
}
