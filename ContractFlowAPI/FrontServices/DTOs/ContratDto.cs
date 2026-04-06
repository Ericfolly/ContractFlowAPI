using System.ComponentModel.DataAnnotations;

namespace ContractFlowAPI.FrontServices.DTOs
{
    public class ContratDto
    {
        public int Id { get; set; }
        public int ClientId { get; set; }
        public string ClientNom { get; set; } = string.Empty;
        public string NumeroContrat { get; set; } = string.Empty;
        public string TypeContrat { get; set; } = string.Empty;
        public string Produit { get; set; } = string.Empty;
        public decimal MontantPrime { get; set; }
        public string FrequencePaiement { get; set; } = string.Empty;
        public DateTime DateSouscription { get; set; }
        public DateTime DateEffet { get; set; }
        public DateTime? DateEcheance { get; set; }
        public string Statut { get; set; } = string.Empty;
    }

    public class CreateContratDto
    {
        [Required]
        public int ClientId { get; set; }

        [Required]
        public int TypeContratId { get; set; }

        [Required]
        public int ProduitId { get; set; }

        [Required]
        [Range(1, 1000000)]
        public decimal MontantPrime { get; set; }

        [Required]
        public DateTime DateEffet { get; set; }

        [MaxLength(20)]
        public string? FrequencePaiement { get; set; }

        [MaxLength(255)]
        public string? Beneficiaire { get; set; }
    }

    public class UpdateContratDto
    {
        [Range(1, 1000000)]
        public decimal? MontantPrime { get; set; }

        public DateTime? DateEffet { get; set; }

        [MaxLength(20)]
        public string? FrequencePaiement { get; set; }

        [MaxLength(20)]
        public string? Statut { get; set; }

        [MaxLength(255)]
        public string? Beneficiaire { get; set; }
    }
}
