using ContractFlowAPI.Data;
using ContractFlowAPI.FrontServices.DTOs;
using ContractFlowAPI.FrontServices;
using ContractFlowAPI.Models;
using ContractFlowAPI.Tests.Helpers;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;

namespace ContractFlowAPI.Tests.Services
{
    public class ContratServiceTests : IDisposable
    {
        private readonly ApplicationDbContext _context;
        private readonly ContratService _contratService;

        public ContratServiceTests()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            _context = new ApplicationDbContext(options);

            // Ajouter des données de test
            SeedData();

            _contratService = new ContratService(_context);
        }

        private void SeedData()
        {
            // Types de contrat
            var types = new[]
            {
                new TypeContrat { Id = 1, Code = "VIE", Libelle = "Assurance Vie", Actif = true },
                new TypeContrat { Id = 2, Code = "SANTE", Libelle = "Assurance Santé", Actif = true }
            };
            _context.TypesContrat.AddRange(types);

            // Produits
            var produits = new[]
            {
                new Produit { Id = 1, TypeContratId = 1, Nom = "Épargne Sérénité", MontantPrimeBase = 500, Actif = true },
                new Produit { Id = 2, TypeContratId = 2, Nom = "Santé Confort", MontantPrimeBase = 600, Actif = true }
            };
            _context.Produits.AddRange(produits);

            // Clients
            var clients = new[]
            {
                TestDataFactory.CreateClient(1, "client1@test.com"),
                TestDataFactory.CreateClient(2, "client2@test.com")
            };
            _context.Clients.AddRange(clients);

            // Contrats
            var contrats = new[]
            {
                TestDataFactory.CreateContrat(1, 1, "ACTIF"),
                TestDataFactory.CreateContrat(2, 1, "ACTIF"),
                TestDataFactory.CreateContrat(3, 2, "RESILIE")
            };
            _context.Contrats.AddRange(contrats);

            _context.SaveChanges();
        }

        [Fact]
        public async Task GetAllContratsAsync_RetourneTousLesContrats()
        {
            // Act
            var result = await _contratService.GetAllContratsAsync();

            // Assert
            result.Should().HaveCount(3);
        }

        [Fact]
        public async Task GetContratByIdAsync_AvecIdExistant_RetourneContrat()
        {
            // Act
            var result = await _contratService.GetContratByIdAsync(1);

            // Assert
            result.Should().NotBeNull();
            result!.Id.Should().Be(1);
            result.NumeroContrat.Should().NotBeNullOrEmpty();
        }

        [Fact]
        public async Task GetContratByIdAsync_AvecIdInexistant_RetourneNull()
        {
            // Act
            var result = await _contratService.GetContratByIdAsync(999);

            // Assert
            result.Should().BeNull();
        }

        [Fact]
        public async Task GetContratsByClientAsync_RetourneContratsDuClient()
        {
            // Act
            var result = await _contratService.GetContratsByClientAsync(1);

            // Assert
            result.Should().HaveCount(2);
            result.All(c => c.ClientId == 1).Should().BeTrue();
        }

        [Fact]
        public async Task GetContratsActifsAsync_RetourneUniquementContratsActifs()
        {
            // Act
            var result = await _contratService.GetContratsActifsAsync();

            // Assert
            result.Should().HaveCount(2);
            result.All(c => c.Statut == "ACTIF").Should().BeTrue();
        }

        [Fact]
        public async Task CreateContratAsync_AvecDonneesValides_CreeContrat()
        {
            // Arrange
            var createDto = new CreateContratDto
            {
                ClientId = 1,
                TypeContratId = 1,
                ProduitId = 1,
                MontantPrime = 1500,
                DateEffet = DateTime.Now.AddDays(30),
                FrequencePaiement = "MENSUEL",
                Beneficiaire = "Famille Dupont"
            };

            // Act
            var result = await _contratService.CreateContratAsync(createDto);

            // Assert
            result.Should().NotBeNull();
            result.MontantPrime.Should().Be(1500);
            result.FrequencePaiement.Should().Be("MENSUEL");
            result.NumeroContrat.Should().StartWith("CTR-");

            // Vérifier en base
            var contrats = await _context.Contrats.CountAsync();
            contrats.Should().Be(4);
        }

        [Fact]
        public async Task CreateContratAsync_AvecClientInexistant_LeveException()
        {
            // Arrange
            var createDto = new CreateContratDto
            {
                ClientId = 999,
                TypeContratId = 1,
                ProduitId = 1,
                MontantPrime = 1500,
                DateEffet = DateTime.Now.AddDays(30)
            };

            // Act & Assert
            await Assert.ThrowsAsync<Exception>(() =>
                _contratService.CreateContratAsync(createDto));
        }

        [Fact]
        public async Task UpdateContratAsync_AvecDonneesValides_ModifieContrat()
        {
            // Arrange
            var updateDto = new UpdateContratDto
            {
                MontantPrime = 2000,
                Statut = "SUSPENDU"
            };

            // Act
            var result = await _contratService.UpdateContratAsync(1, updateDto);

            // Assert
            result.Should().NotBeNull();
            result!.MontantPrime.Should().Be(2000);
            result.Statut.Should().Be("SUSPENDU");
        }

        [Fact]
        public async Task UpdateContratAsync_AvecIdInexistant_RetourneNull()
        {
            // Arrange
            var updateDto = new UpdateContratDto { MontantPrime = 2000 };

            // Act
            var result = await _contratService.UpdateContratAsync(999, updateDto);

            // Assert
            result.Should().BeNull();
        }

        [Fact]
        public async Task ResilierContratAsync_AvecContratActif_ResilieContrat()
        {
            // Arrange
            var motif = "Non-paiement des primes";

            // Act
            var result = await _contratService.ResilierContratAsync(1, motif);

            // Assert
            result.Should().BeTrue();

            var contrat = await _context.Contrats.FindAsync(1);
            contrat!.Statut.Should().Be("RESILIE");
            contrat.MotifResiliation.Should().Be(motif);
            contrat.DateResiliation.Should().NotBeNull();
        }

        [Fact]
        public async Task ResilierContratAsync_AvecContratDejaResilie_RetourneFalse()
        {
            // Act
            var result = await _contratService.ResilierContratAsync(3, "Nouveau motif");

            // Assert
            result.Should().BeFalse();
        }

        [Fact]
        public async Task ResilierContratAsync_AvecIdInexistant_RetourneFalse()
        {
            // Act
            var result = await _contratService.ResilierContratAsync(999, "Motif");

            // Assert
            result.Should().BeFalse();
        }

        [Fact]
        public async Task DeleteContratAsync_AvecIdExistant_SupprimeContrat()
        {
            // Act
            var result = await _contratService.DeleteContratAsync(1);

            // Assert
            result.Should().BeTrue();

            var contrat = await _context.Contrats.FindAsync(1);
            contrat.Should().BeNull();
        }

        [Fact]
        public async Task DeleteContratAsync_AvecIdInexistant_RetourneFalse()
        {
            // Act
            var result = await _contratService.DeleteContratAsync(999);

            // Assert
            result.Should().BeFalse();
        }

        [Fact]
        public async Task CalculerPrimesClientAsync_RetourneSommeDesPrimes()
        {
            // Act
            var result = await _contratService.CalculerPrimesClientAsync(1);

            // Assert
            result.Should().NotBeNull();

            var resultType = result.GetType();
            var totalPrimes = (decimal)resultType.GetProperty("TotalPrimesAnnuel")!.GetValue(result)!;
            var nbContrats = (int)resultType.GetProperty("NombreContratsActifs")!.GetValue(result)!;

            totalPrimes.Should().Be(2000); // 2 contrats à 1000 chacun
            nbContrats.Should().Be(2);
        }

        public void Dispose()
        {
            _context.Dispose();
        }
    }
}
