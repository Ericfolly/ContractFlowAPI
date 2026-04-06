using ContractFlowAPI.Data;
using ContractFlowAPI.FrontServices;
using ContractFlowAPI.Models;
using ContractFlowAPI.Tests.Helpers;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Moq;

namespace ContractFlowAPI.Tests.Services
{
    public class BatchServiceTests : IDisposable
    {
        private readonly ApplicationDbContext _context;
        private readonly BatchService _batchService;
        private readonly Mock<ILogger<BatchService>> _loggerMock;

        public BatchServiceTests()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            _context = new ApplicationDbContext(options);
            _loggerMock = new Mock<ILogger<BatchService>>();

            SeedData();

            _batchService = new BatchService(_context, _loggerMock.Object);
        }

        private void SeedData()
        {
            // Client
            var client = TestDataFactory.CreateClient(1, "client@test.com");
            _context.Clients.Add(client);

            // Contrats avec échéances dépassées
            var contrat1 = TestDataFactory.CreateContrat(1, 1, "ACTIF");
            contrat1.DateEcheance = DateTime.Now.AddDays(-45); // Échéance dépassée

            var contrat2 = TestDataFactory.CreateContrat(2, 1, "ACTIF");
            contrat2.DateEcheance = DateTime.Now.AddDays(-15); // Échéance récente

            var contrat3 = TestDataFactory.CreateContrat(3, 1, "RESILIE");
            contrat3.DateEcheance = DateTime.Now.AddDays(-60); // Déjà résilié

            _context.Contrats.AddRange(contrat1, contrat2, contrat3);
            _context.SaveChanges();
        }

        [Fact]
        public async Task TraiterEcheancesAsync_ContratsAvecEcheanceDepassee_PassentEnStatutECHU()
        {
            // Act
            await _batchService.TraiterEcheancesAsync();

            // Assert
            var contratEchu = await _context.Contrats.FindAsync(1);
            contratEchu!.Statut.Should().Be("ECHU");

            var contratRecent = await _context.Contrats.FindAsync(2);
            contratRecent!.Statut.Should().Be("ACTIF");

            var contratResilie = await _context.Contrats.FindAsync(3);
            contratResilie!.Statut.Should().Be("RESILIE");
        }

        [Fact]
        public async Task TraiterEcheancesAsync_CreeHistoriqueEcheances()
        {
            // Act
            await _batchService.TraiterEcheancesAsync();

            // Assert
            var historiques = await _context.EcheancesHistorique.ToListAsync();
            historiques.Should().HaveCount(1);

            var historique = historiques[0];
            historique.ContratId.Should().Be(1);
            historique.StatutAvant.Should().Be("ACTIF");
            historique.StatutApres.Should().Be("ECHU");
            historique.MontantDu.Should().Be(1000);
        }

        [Fact]
        public async Task EnvoyerRelancesAsync_EnvoieRelancesPourEcheancesAnciennes()
        {
            // Arrange
            // Créer une échéance historique non relancée
            var echeance = new EcheanceHistorique
            {
                ContratId = 1,
                DateEcheancePrevue = DateTime.Now.AddDays(-20),
                StatutAvant = "ACTIF",
                StatutApres = "ECHU",
                MontantDu = 1000,
                DateTraitement = DateTime.Now.AddDays(-20),
                Observations = ""
            };
            _context.EcheancesHistorique.Add(echeance);
            await _context.SaveChangesAsync();

            // Act
            await _batchService.EnvoyerRelancesAsync();

            // Assert
            var echeanceRelancee = await _context.EcheancesHistorique.FirstAsync();
            echeanceRelancee.Observations.Should().Contain("RELANCE_ENVOYEE");

            // Vérifier que le logger a été appelé
            _loggerMock.Verify(
                x => x.Log(
                    LogLevel.Information,
                    It.IsAny<EventId>(),
                    It.Is<It.IsAnyType>((v, t) => v.ToString()!.Contains("Relance envoyée")),
                    It.IsAny<Exception>(),
                    It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
                Times.Once);
        }

        [Fact]
        public async Task EnvoyerRelancesAsync_NeRelancePasEcheancesDejaRelancees()
        {
            // Arrange
            var echeance = new EcheanceHistorique
            {
                ContratId = 1,
                DateEcheancePrevue = DateTime.Now.AddDays(-20),
                StatutAvant = "ACTIF",
                StatutApres = "ECHU",
                MontantDu = 1000,
                DateTraitement = DateTime.Now.AddDays(-20),
                Observations = "RELANCE_ENVOYEE"
            };
            _context.EcheancesHistorique.Add(echeance);
            await _context.SaveChangesAsync();

            // Act
            await _batchService.EnvoyerRelancesAsync();

            // Assert
            var echeanceRelancee = await _context.EcheancesHistorique.FirstAsync();
            // L'observation ne doit pas contenir une deuxième mention de relance
            echeanceRelancee.Observations.Should().Contain("RELANCE_ENVOYEE");
            echeanceRelancee.Observations.Should().NotContain("RELANCE_ENVOYEE - RELANCE_ENVOYEE");
        }

        public void Dispose()
        {
            _context.Dispose();
        }
    }
}
