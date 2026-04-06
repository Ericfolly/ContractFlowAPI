using ContractFlowAPI.Controllers;
using ContractFlowAPI.FrontServices.DTOs;
using ContractFlowAPI.FrontServices.Interfaces;
using ContractFlowAPI.Tests.Helpers;
using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using System.Security.Claims;

namespace ContractFlowAPI.Tests.Controllers
{
    public class ContratsControllerTests
    {
        private readonly Mock<IContratService> _contratServiceMock;
        private readonly Mock<ILogger<ContratsController>> _loggerMock;
        private readonly ContratsController _controller;

        public ContratsControllerTests()
        {
            _contratServiceMock = new Mock<IContratService>();
            _loggerMock = new Mock<ILogger<ContratsController>>();
            _controller = new ContratsController(_contratServiceMock.Object, _loggerMock.Object);
        }

        private void SetUserRole(string role)
        {
            var user = new ClaimsPrincipal(new ClaimsIdentity(
                new[] { new Claim(ClaimTypes.Role, role) },
                "mock"));
            _controller.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext { User = user }
            };
        }

        [Fact]
        public async Task GetContrats_AvecRoleAdmin_RetourneTousLesContrats()
        {
            // Arrange
            SetUserRole("ADMIN");
            var contrats = new List<ContratDto>
            {
                TestDataFactory.CreateContratDto(1),
                TestDataFactory.CreateContratDto(2)
            };

            _contratServiceMock.Setup(x => x.GetAllContratsAsync())
                .ReturnsAsync(contrats);

            // Act
            var result = await _controller.GetContrats();

            // Assert
            var okResult = result.Result as OkObjectResult;
            okResult.Should().NotBeNull();

            var resultContrats = okResult!.Value as IEnumerable<ContratDto>;
            resultContrats.Should().HaveCount(2);
        }

        [Fact]
        public async Task GetContrat_AvecIdExistant_RetourneContrat()
        {
            // Arrange
            var contrat = TestDataFactory.CreateContratDto(1);
            _contratServiceMock.Setup(x => x.GetContratByIdAsync(1))
                .ReturnsAsync(contrat);

            // Act
            var result = await _controller.GetContrat(1);

            // Assert
            var okResult = result.Result as OkObjectResult;
            okResult.Should().NotBeNull();

            var resultContrat = okResult!.Value as ContratDto;
            resultContrat.Should().NotBeNull();
            resultContrat!.Id.Should().Be(1);
        }

        [Fact]
        public async Task GetContrat_AvecIdInexistant_RetourneNotFound()
        {
            // Arrange
            _contratServiceMock.Setup(x => x.GetContratByIdAsync(999))
                .ReturnsAsync((ContratDto?)null);

            // Act
            var result = await _controller.GetContrat(999);

            // Assert
            var notFoundResult = result.Result as NotFoundObjectResult;
            notFoundResult.Should().NotBeNull();
            notFoundResult!.StatusCode.Should().Be(StatusCodes.Status404NotFound);
        }

        [Fact]
        public async Task GetContratsByClient_RetourneContratsDuClient()
        {
            // Arrange
            var contrats = new List<ContratDto>
            {
                TestDataFactory.CreateContratDto(1, 1),
                TestDataFactory.CreateContratDto(2, 1)
            };

            _contratServiceMock.Setup(x => x.GetContratsByClientAsync(1))
                .ReturnsAsync(contrats);

            // Act
            var result = await _controller.GetContratsByClient(1);

            // Assert
            var okResult = result.Result as OkObjectResult;
            okResult.Should().NotBeNull();

            var resultContrats = okResult!.Value as IEnumerable<ContratDto>;
            resultContrats.Should().HaveCount(2);
            resultContrats!.All(c => c.ClientId == 1).Should().BeTrue();
        }

        [Fact]
        public async Task GetContratsActifs_RetourneContratsActifs()
        {
            // Arrange
            var contrats = new List<ContratDto>
            {
                TestDataFactory.CreateContratDto(1, statut: "ACTIF"),
                TestDataFactory.CreateContratDto(2, statut: "ACTIF")
            };

            _contratServiceMock.Setup(x => x.GetContratsActifsAsync())
                .ReturnsAsync(contrats);

            // Act
            var result = await _controller.GetContratsActifs();

            // Assert
            var okResult = result.Result as OkObjectResult;
            okResult.Should().NotBeNull();

            var resultContrats = okResult!.Value as IEnumerable<ContratDto>;
            resultContrats.Should().HaveCount(2);
            resultContrats!.All(c => c.Statut == "ACTIF").Should().BeTrue();
        }

        [Fact]
        public async Task CreateContrat_AvecDonneesValides_CreeContrat()
        {
            // Arrange
            SetUserRole("ADMIN");
            var createDto = new CreateContratDto
            {
                ClientId = 1,
                TypeContratId = 1,
                ProduitId = 1,
                MontantPrime = 1500,
                DateEffet = DateTime.Now.AddDays(30)
            };

            var createdContrat = TestDataFactory.CreateContratDto(1);
            _contratServiceMock.Setup(x => x.CreateContratAsync(createDto))
                .ReturnsAsync(createdContrat);

            // Act
            var result = await _controller.CreateContrat(createDto);

            // Assert
            var createdResult = result.Result as CreatedAtActionResult;
            createdResult.Should().NotBeNull();
            createdResult!.StatusCode.Should().Be(StatusCodes.Status201Created);
        }

        [Fact]
        public async Task CreateContrat_AvecDonneesInvalides_RetourneBadRequest()
        {
            // Arrange
            SetUserRole("ADMIN");
            var createDto = new CreateContratDto
            {
                ClientId = 1,
                TypeContratId = 1,
                ProduitId = 1,
                MontantPrime = 1500,
                DateEffet = DateTime.Now.AddDays(30)
            };

            _contratServiceMock.Setup(x => x.CreateContratAsync(createDto))
                .ThrowsAsync(new Exception("Client non trouvé"));

            // Act
            var result = await _controller.CreateContrat(createDto);

            // Assert
            var badRequestResult = result.Result as BadRequestObjectResult;
            badRequestResult.Should().NotBeNull();
            badRequestResult!.StatusCode.Should().Be(StatusCodes.Status400BadRequest);
        }

        [Fact]
        public async Task UpdateContrat_AvecDonneesValides_ModifieContrat()
        {
            // Arrange
            SetUserRole("ADMIN");
            var updateDto = new UpdateContratDto
            {
                MontantPrime = 2000,
                Statut = "SUSPENDU"
            };

            var updatedContrat = TestDataFactory.CreateContratDto(1);
            updatedContrat.MontantPrime = 2000;
            updatedContrat.Statut = "SUSPENDU";

            _contratServiceMock.Setup(x => x.UpdateContratAsync(1, updateDto))
                .ReturnsAsync(updatedContrat);

            // Act
            var result = await _controller.UpdateContrat(1, updateDto);

            // Assert
            var okResult = result.Result as OkObjectResult;
            okResult.Should().NotBeNull();

            var contrat = okResult!.Value as ContratDto;
            contrat.Should().NotBeNull();
            contrat!.MontantPrime.Should().Be(2000);
            contrat.Statut.Should().Be("SUSPENDU");
        }

        [Fact]
        public async Task ResilierContrat_AvecContratActif_ResilieContrat()
        {
            // Arrange
            SetUserRole("ADMIN");
            var motif = "Non-paiement";

            _contratServiceMock.Setup(x => x.ResilierContratAsync(1, motif))
                .ReturnsAsync(true);

            // Act
            var result = await _controller.ResilierContrat(1, motif);

            // Assert
            var okResult = result as OkObjectResult;
            okResult.Should().NotBeNull();
            okResult!.StatusCode.Should().Be(StatusCodes.Status200OK);
        }

        [Fact]
        public async Task ResilierContrat_AvecContratInexistant_RetourneNotFound()
        {
            // Arrange
            SetUserRole("ADMIN");
            var motif = "Non-paiement";

            _contratServiceMock.Setup(x => x.ResilierContratAsync(999, motif))
                .ReturnsAsync(false);

            // Act
            var result = await _controller.ResilierContrat(999, motif);

            // Assert
            var notFoundResult = result as NotFoundObjectResult;
            notFoundResult.Should().NotBeNull();
            notFoundResult!.StatusCode.Should().Be(StatusCodes.Status404NotFound);
        }

        [Fact]
        public async Task CalculerPrimesClient_RetourneCalcul()
        {
            // Arrange
            var expectedResult = new
            {
                ClientId = 1,
                NombreContratsActifs = 2,
                TotalPrimesAnnuel = 2000,
                TotalPrimesMensuel = 166.67m
            };

            _contratServiceMock.Setup(x => x.CalculerPrimesClientAsync(1))
                .ReturnsAsync(expectedResult);

            // Act
            var result = await _controller.CalculerPrimesClient(1);

            // Assert
            var okResult = result.Result as OkObjectResult;
            okResult.Should().NotBeNull();
            okResult!.Value.Should().BeEquivalentTo(expectedResult);
        }
    }
}
