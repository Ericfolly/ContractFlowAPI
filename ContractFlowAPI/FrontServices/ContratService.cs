using ContractFlowAPI.Data;
using ContractFlowAPI.FrontServices.DTOs;
using ContractFlowAPI.FrontServices.Interfaces;
using ContractFlowAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace ContractFlowAPI.FrontServices
{
    public class ContratService : IContratService
    {
        private readonly ApplicationDbContext _context;
        public ContratService(ApplicationDbContext context)
        {
            _context = context;
        }

        // ==========================================
        // MÉTHODE 1 : RÉCUPÉRER TOUS LES CONTRATS
        // ==========================================
        public async Task<IEnumerable<ContratDto>> GetAllContratsAsync()
        {
            var contrats = await _context.Contrats
                .Include(c => c.Client)
                .Include(c => c.TypeContrat)
                .Include(c => c.Produit)
                .OrderByDescending(c => c.DateSouscription)
                .ToListAsync();

            return contrats.Select(c => MapToDto(c));
        }

        // ==========================================
        // MÉTHODE 2 : RÉCUPÉRER UN CONTRAT PAR ID
        // ==========================================
        public async Task<ContratDto?> GetContratByIdAsync(int id)
        {
            var contrat = await _context.Contrats
                .Include(c => c.Client)
                .Include(c => c.TypeContrat)
                .Include(c => c.Produit)
                .FirstOrDefaultAsync(c => c.Id == id);

            return contrat != null ? MapToDto(contrat) : null;
        }

        public async Task<IEnumerable<ContratDto>> GetContratsByClientAsync(int clientId)
        {
            var contrats = await _context.Contrats
                .Include(c => c.Client)
                .Include(c => c.TypeContrat)
                .Include(c => c.Produit)
                .Where(c => c.ClientId == clientId)
                .OrderByDescending(c => c.DateSouscription)
                .ToListAsync();

            return contrats.Select(c => MapToDto(c));
        }

        public async Task<IEnumerable<ContratDto>> GetContratsActifsAsync()
        {
            var contrats = await _context.Contrats
                .Include(c => c.Client)
                .Include(c => c.TypeContrat)
                .Include(c => c.Produit)
                .Where(c => c.Statut == "ACTIF")
                .OrderByDescending(c => c.DateSouscription)
                .ToListAsync();

            return contrats.Select(c => MapToDto(c));
        }

        // ==========================================
        // MÉTHODE 3 : CRÉER UN CONTRAT
        // ==========================================
        public async Task<ContratDto> CreateContratAsync(CreateContratDto createDto)
        {
            // Vérifier que le client existe
            var client = await _context.Clients.FindAsync(createDto.ClientId);
            if (client == null)
                throw new Exception($"Client avec l'ID {createDto.ClientId} non trouvé");

            // Vérifier que le type de contrat existe
            var typeContrat = await _context.TypesContrat.FindAsync(createDto.TypeContratId);
            if (typeContrat == null)
                throw new Exception($"Type de contrat avec l'ID {createDto.TypeContratId} non trouvé");

            // Vérifier que le produit existe
            var produit = await _context.Produits.FindAsync(createDto.ProduitId);
            if (produit == null)
                throw new Exception($"Produit avec l'ID {createDto.ProduitId} non trouvé");

            // Générer un numéro de contrat unique
            var numeroContrat = $"CTR-{DateTime.Now:yyyyMMdd}-{new Random().Next(1000, 9999)}";

            var contrat = new Contrat
            {
                ClientId = createDto.ClientId,
                TypeContratId = createDto.TypeContratId,
                ProduitId = createDto.ProduitId,
                NumeroContrat = numeroContrat,
                MontantPrime = createDto.MontantPrime,
                FrequencePaiement = createDto.FrequencePaiement ?? "ANNUEL",
                DateSouscription = DateTime.Now,
                DateEffet = createDto.DateEffet,
                Statut = "ACTIF",
                Beneficiaire = createDto.Beneficiaire,
                DateCreation = DateTime.Now
            };

            _context.Contrats.Add(contrat);
            await _context.SaveChangesAsync();

            return (await GetContratByIdAsync(contrat.Id))!;
        }

        public async Task<ContratDto?> UpdateContratAsync(int id, UpdateContratDto updateDto)
        {
            var contrat = await _context.Contrats
                .Include(c => c.Client)
                .Include(c => c.TypeContrat)
                .Include(c => c.Produit)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (contrat == null)
                return null;

            if (updateDto.MontantPrime.HasValue)
                contrat.MontantPrime = updateDto.MontantPrime.Value;

            if (updateDto.DateEffet.HasValue)
                contrat.DateEffet = updateDto.DateEffet.Value;

            if (!string.IsNullOrEmpty(updateDto.FrequencePaiement))
                contrat.FrequencePaiement = updateDto.FrequencePaiement;

            if (!string.IsNullOrEmpty(updateDto.Statut))
                contrat.Statut = updateDto.Statut;

            if (!string.IsNullOrEmpty(updateDto.Beneficiaire))
                contrat.Beneficiaire = updateDto.Beneficiaire;

            contrat.DateModification = DateTime.Now;

            await _context.SaveChangesAsync();

            return MapToDto(contrat);
        }

        // ==========================================
        // MÉTHODE 4 : RÉSILIER UN CONTRAT
        // ==========================================
        public async Task<bool> ResilierContratAsync(int id, string motif)
        {
            var contrat = await _context.Contrats.FindAsync(id);
            if (contrat == null)
                return false;

            if (contrat.Statut != "ACTIF")
                return false;

            contrat.Statut = "RESILIE";
            contrat.DateResiliation = DateTime.Now;
            contrat.MotifResiliation = motif;
            contrat.DateEcheance = DateTime.Now;
            contrat.DateModification = DateTime.Now;

            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> DeleteContratAsync(int id)
        {
            var contrat = await _context.Contrats.FindAsync(id);
            if (contrat == null)
                return false;

            _context.Contrats.Remove(contrat);
            await _context.SaveChangesAsync();

            return true;
        }

        // ==========================================
        // MÉTHODE 5 : CALCULER LES PRIMES D'UN CLIENT
        // ==========================================
        public async Task<object> CalculerPrimesClientAsync(int clientId)
        {
            var contrats = await _context.Contrats
                .Where(c => c.ClientId == clientId && c.Statut == "ACTIF")
                .ToListAsync();

            var total = contrats.Sum(c => c.MontantPrime);

            return new
            {
                ClientId = clientId,
                NombreContratsActifs = contrats.Count,
                TotalPrimesAnnuel = total,
                TotalPrimesMensuel = total / 12,
                Details = contrats.Select(c => new
                {
                    c.NumeroContrat,
                    c.MontantPrime,
                    c.TypeContratId
                })
            };
        }

        // ==========================================
        // MÉTHODE PRIVÉE : MAPPING (MODEL → DTO)
        // =========================================
        private ContratDto MapToDto(Contrat contrat)
        {
            return new ContratDto
            {
                Id = contrat.Id,
                ClientId = contrat.ClientId,
                ClientNom = contrat.Client != null ? $"{contrat.Client.Prenom} {contrat.Client.Nom}" : string.Empty,
                NumeroContrat = contrat.NumeroContrat,
                TypeContrat = contrat.TypeContrat?.Libelle ?? string.Empty,
                Produit = contrat.Produit?.Nom ?? string.Empty,
                MontantPrime = contrat.MontantPrime,
                FrequencePaiement = contrat.FrequencePaiement,
                DateSouscription = contrat.DateSouscription,
                DateEffet = contrat.DateEffet,
                DateEcheance = contrat.DateEcheance,
                Statut = contrat.Statut
            };
        }
    }
}
