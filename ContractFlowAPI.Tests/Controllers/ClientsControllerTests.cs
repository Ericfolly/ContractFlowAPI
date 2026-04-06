using ContractFlowAPI.Controllers;
using ContractFlowAPI.Data;
using ContractFlowAPI.FrontServices.DTOs;
using ContractFlowAPI.Models;
using ContractFlowAPI.Tests.Helpers;
using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Moq;
using System.Security.Claims;

namespace ContractFlowAPI.Tests.Controllers
{
    public class ClientsControllerTests : IDisposable
    {
        private readonly ApplicationDbContext _context;
        private readonly ClientsController _controller;
        private readonly Mock<ILogger<ClientsController>> _loggerMock;

        public ClientsControllerTests()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            _context = new ApplicationDbContext(options);
            _loggerMock = new Mock<ILogger<ClientsController>>();

            SeedData();

            _controller = new ClientsController(_context, _loggerMock.Object);
        }

        private void SeedData()
        {
            var clients = TestDataFactory.CreateClients(3);
            _context.Clients.AddRange(clients);
            _context.SaveChanges();
        }

        private void SetUserRole(string role, int? clientId = null)
        {
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Role, role),
                new Claim(ClaimTypes.NameIdentifier, "1")
            };

            if (clientId.HasValue)
            {
                claims.Add(new Claim("ClientId", clientId.Value.ToString()));
            }

            var user = new ClaimsPrincipal(new ClaimsIdentity(claims, "mock"));
            _controller.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext { User = user }
            };
        }

        [Fact]
        public async Task GetClients_AvecRoleAdmin_RetourneTousLesClients()
        {
            // Arrange
            SetUserRole("ADMIN");

            // Act
            var result = await _controller.GetClients();

            // Assert
            var okResult = result.Result as OkObjectResult;
            okResult.Should().NotBeNull();

            var clients = okResult!.Value as IEnumerable<Client>;
            clients.Should().HaveCount(3);
        }

        [Fact]
        public async Task GetClient_AvecIdExistant_RetourneClient()
        {
            // Arrange
            SetUserRole("USER", 1);

            // Act
            var result = await _controller.GetClient(1);

            // Assert
            var okResult = result.Result as OkObjectResult;
            okResult.Should().NotBeNull();

            var client = okResult!.Value as Client;
            client.Should().NotBeNull();
            client!.Id.Should().Be(1);
        }

        [Fact]
        public async Task GetClient_AvecIdInexistant_RetourneNotFound()
        {
            // Arrange
            SetUserRole("ADMIN");

            // Act
            var result = await _controller.GetClient(999);

            // Assert
            var notFoundResult = result.Result as NotFoundObjectResult;
            notFoundResult.Should().NotBeNull();
            notFoundResult!.StatusCode.Should().Be(StatusCodes.Status404NotFound);
        }

        [Fact]
        public async Task GetClient_UtilisateurNonAutorise_RetourneForbid()
        {
            // Arrange
            SetUserRole("USER", 2); // L'utilisateur a accès au client 2 seulement

            // Act
            var result = await _controller.GetClient(1); // Tente d'accéder au client 1

            // Assert
            var forbidResult = result.Result as ForbidResult;
            forbidResult.Should().NotBeNull();
        }

        [Fact]
        public async Task CreateClient_AvecDonneesValides_CreeClient()
        {
            // Arrange
            SetUserRole("ADMIN");
            var createDto = new CreateClientDto
            {
                Nom = "Martin",
                Prenom = "Sophie",
                Email = "sophie.martin@test.com",
                Telephone = "0612345678",
                DateNaissance = new DateTime(1985, 5, 15),
                Adresse = "10 rue de Lyon",
                CodePostal = "69001",
                Ville = "Lyon"
            };

            // Act
            var result = await _controller.CreateClient(createDto);

            // Assert
            var createdResult = result.Result as CreatedAtActionResult;
            createdResult.Should().NotBeNull();
            createdResult!.StatusCode.Should().Be(StatusCodes.Status201Created);

            var clients = await _context.Clients.CountAsync();
            clients.Should().Be(4);
        }

        [Fact]
        public async Task CreateClient_AvecEmailExistant_RetourneBadRequest()
        {
            // Arrange
            SetUserRole("ADMIN");
            var createDto = new CreateClientDto
            {
                Nom = "Dupont",
                Prenom = "Jean",
                Email = "client1@test.com", // Email déjà existant
                DateNaissance = new DateTime(1980, 1, 1)
            };

            // Act
            var result = await _controller.CreateClient(createDto);

            // Assert
            var badRequestResult = result.Result as BadRequestObjectResult;
            badRequestResult.Should().NotBeNull();
            badRequestResult!.StatusCode.Should().Be(StatusCodes.Status400BadRequest);
        }

        [Fact]
        public async Task UpdateClient_AvecDonneesValides_ModifieClient()
        {
            // Arrange
            SetUserRole("ADMIN");
            var updateDto = new UpdateClientDto
            {
                Nom = "DupontModifié",
                Telephone = "0987654321"
            };

            // Act
            var result = await _controller.UpdateClient(1, updateDto);

            // Assert
            var okResult = result.Result as OkObjectResult;
            okResult.Should().NotBeNull();

            var client = okResult!.Value as Client;
            client.Should().NotBeNull();
            client!.Nom.Should().Be("DupontModifié");
            client.Telephone.Should().Be("0987654321");
        }

        [Fact]
        public async Task DeleteClient_AvecIdExistant_SupprimeClient()
        {
            // Arrange
            SetUserRole("ADMIN");

            // Act
            var result = await _controller.DeleteClient(1);

            // Assert
            var okResult = result as OkObjectResult;
            okResult.Should().NotBeNull();
            okResult!.StatusCode.Should().Be(StatusCodes.Status200OK);

            var client = await _context.Clients.FindAsync(1);
            client.Should().BeNull();
        }

        [Fact]
        public async Task DeleteClient_AvecClientAyantContrats_RetourneBadRequest()
        {
            // Arrange
            SetUserRole("ADMIN");

            // Ajouter un contrat au client
            var contrat = TestDataFactory.CreateContrat(1, 1, "ACTIF");
            _context.Contrats.Add(contrat);
            await _context.SaveChangesAsync();

            // Act
            var result = await _controller.DeleteClient(1);

            // Assert
            var badRequestResult = result as BadRequestObjectResult;
            badRequestResult.Should().NotBeNull();
            badRequestResult!.StatusCode.Should().Be(StatusCodes.Status400BadRequest);
        }

        public void Dispose()
        {
            _context.Dispose();
        }
    }
}
