using ContractFlowAPI.Data;
using ContractFlowAPI.FrontServices.Interfaces;
using ContractFlowAPI.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace ContractFlowAPI.FrontServices
{
    public class BatchService : IBatchService
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<BatchService> _logger;

        public BatchService(ApplicationDbContext context, ILogger<BatchService> logger)
        {
            _context = context;
            _logger = logger;
        }

        // ==========================================
        // MÉTHODE 1 : TRAITER LES ÉCHÉANCES
        // ==========================================
        public async Task TraiterEcheancesAsync()
        {
            // 1. Loguer le début du traitement
            _logger.LogInformation("Début du traitement des échéances - {Time}", DateTime.Now);

            // 2. Définir la date limite (échéances de plus de 30 jours)
            var aujourdHui = DateTime.Now.Date;
            var dateLimite = aujourdHui.AddDays(-30);

            // 3. Trouver les contrats concernés
            var contratsEchus = await _context.Contrats
                .Where(c => c.Statut == "ACTIF"
                            && c.DateEcheance != null
                            && c.DateEcheance < dateLimite)
                .ToListAsync();

            // 4. Pour chaque contrat trouvé
            foreach (var contrat in contratsEchus)
            {
                // 4a. Créer un historique
                var historique = new EcheanceHistorique
                {
                    ContratId = contrat.Id,
                    DateEcheancePrevue = contrat.DateEcheance!.Value,
                    StatutAvant = contrat.Statut,
                    StatutApres = "ECHU",
                    MontantDu = contrat.MontantPrime,
                    DateTraitement = DateTime.Now,
                    Observations = "Échéance dépassée - Contrat passé en statut ÉCHU"
                };

                // 4b. Mettre à jour le contrat
                contrat.Statut = "ECHU";
                contrat.DateEcheance = aujourdHui;

                // 4c. Ajouter l'historique
                _context.EcheancesHistorique.Add(historique);

                // 4d. Loguer
                _logger.LogInformation("Contrat {Numero} passé en statut ÉCHU", contrat.NumeroContrat);
            }

            // 5. Sauvegarder toutes les modifications
            await _context.SaveChangesAsync();

            // 6. Loguer la fin
            _logger.LogInformation("Fin du traitement des échéances - {Count} contrats traités", contratsEchus.Count);
        }

        // ==========================================
        // MÉTHODE 2 : ENVOYER DES RELANCES
        // ==========================================
        public async Task EnvoyerRelancesAsync()
        {
            _logger.LogInformation("Début de l'envoi des relances - {Time}", DateTime.Now);

            // 1. Définir la date limite (15 jours)
            var dateLimite = DateTime.Now.AddDays(-15);

            // 2. Trouver les échéances non relancées
            var echeancesNonPayees = await _context.EcheancesHistorique
                .Where(e => e.DateTraitement < dateLimite
                            && e.StatutApres == "ECHU"
                            && !e.Observations.Contains("RELANCE_ENVOYEE"))
                .Include(e => e.Contrat)
                .ThenInclude(c => c!.Client)
                .ToListAsync();

            // 3. Pour chaque échéance
            foreach (var echeance in echeancesNonPayees)
            {
                // 3a. Récupérer le client
                var client = echeance.Contrat?.Client;

                // 3b. Si client existe, simuler l'envoi d'email
                if (client != null)
                {
                    _logger.LogInformation("Relance envoyée à {ClientEmail} pour le contrat {ContratNumero}",
                        client.Email, echeance.Contrat?.NumeroContrat);
                }

                // 3c. Marquer comme relancée
                echeance.Observations = (echeance.Observations ?? "") + " - RELANCE_ENVOYEE";
            }

            // 4. Sauvegarder
            await _context.SaveChangesAsync();

            // 5. Loguer la fin
            _logger.LogInformation("Fin de l'envoi des relances - {Count} relances envoyées", echeancesNonPayees.Count);
        }
    }
}
