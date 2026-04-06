using ContractFlowAPI.Controllers;
using ContractFlowAPI.FrontServices.DTOs;
using ContractFlowAPI.FrontServices.Interfaces;
using ContractFlowAPI.Models;
using ContractFlowAPI.Tests.Helpers;
using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;

namespace ContractFlowAPI.Tests.Controllers
{
    public class AuthControllerTests
    {
        private readonly Mock<IAuthService> _authServiceMock;
        private readonly Mock<ILogger<AuthController>> _loggerMock;
        private readonly AuthController _controller;

        public AuthControllerTests()
        {
            _authServiceMock = new Mock<IAuthService>();
            _loggerMock = new Mock<ILogger<AuthController>>();
            _controller = new AuthController(_authServiceMock.Object, _loggerMock.Object);
        }

        [Fact]
        public async Task Login_AvecIdentifiantsValides_RetourneToken()
        {
            // Arrange
            var utilisateur = TestDataFactory.CreateUtilisateur(1, "test@test.com", "USER");
            var loginDto = new LoginDto { Email = "test@test.com", Password = "Password123!" };

            _authServiceMock.Setup(x => x.Authentifier("test@test.com", "Password123!"))
                .ReturnsAsync(utilisateur);
            _authServiceMock.Setup(x => x.GenererTokenJwt(utilisateur))
                .Returns("fake-jwt-token");

            // Act
            var result = await _controller.Login(loginDto);

            // Assert
            var okResult = result.Result as OkObjectResult;
            okResult.Should().NotBeNull();
            okResult!.StatusCode.Should().Be(StatusCodes.Status200OK);

            var response = okResult.Value as AuthResponseDto;
            response.Should().NotBeNull();
            response!.Token.Should().Be("fake-jwt-token");
            response.Utilisateur.Should().NotBeNull();
            response.Utilisateur!.Email.Should().Be("test@test.com");
        }

        [Fact]
        public async Task Login_AvecIdentifiantsInvalides_RetourneUnauthorized()
        {
            // Arrange
            var loginDto = new LoginDto { Email = "test@test.com", Password = "WrongPassword" };

            _authServiceMock.Setup(x => x.Authentifier("test@test.com", "WrongPassword"))
                .ReturnsAsync((Utilisateur?)null);

            // Act
            var result = await _controller.Login(loginDto);

            // Assert
            var unauthorizedResult = result.Result as UnauthorizedObjectResult;
            unauthorizedResult.Should().NotBeNull();
            unauthorizedResult!.StatusCode.Should().Be(StatusCodes.Status401Unauthorized);
        }

        [Fact]
        public async Task Register_AvecDonneesValides_RetourneCreated()
        {
            // Arrange
            var registerDto = new RegisterDto
            {
                Email = "nouveau@test.com",
                Password = "Password123!",
                Nom = "Dupont",
                Prenom = "Jean"
            };

            var utilisateur = TestDataFactory.CreateUtilisateur(1, "nouveau@test.com", "USER");
            _authServiceMock.Setup(x => x.CreerUtilisateur(registerDto))
                .ReturnsAsync(utilisateur);

            // Act
            var result = await _controller.Register(registerDto);

            // Assert
            var createdResult = result.Result as CreatedAtActionResult;
            createdResult.Should().NotBeNull();
            createdResult!.StatusCode.Should().Be(StatusCodes.Status201Created);
        }

        [Fact]
        public async Task Register_AvecEmailExistant_RetourneBadRequest()
        {
            // Arrange
            var registerDto = new RegisterDto
            {
                Email = "existant@test.com",
                Password = "Password123!",
                Nom = "Dupont",
                Prenom = "Jean"
            };

            _authServiceMock.Setup(x => x.CreerUtilisateur(registerDto))
                .ReturnsAsync((Utilisateur?)null);

            // Act
            var result = await _controller.Register(registerDto);

            // Assert
            var badRequestResult = result.Result as BadRequestObjectResult;
            badRequestResult.Should().NotBeNull();
            badRequestResult!.StatusCode.Should().Be(StatusCodes.Status400BadRequest);
        }

        [Fact]
        public void Verify_AvecTokenValide_RetourneOk()
        {
            // Arrange
            var user = new System.Security.Claims.ClaimsPrincipal(
                new System.Security.Claims.ClaimsIdentity(
                    new[]
                    {
                        new System.Security.Claims.Claim(System.Security.Claims.ClaimTypes.NameIdentifier, "1"),
                        new System.Security.Claims.Claim(System.Security.Claims.ClaimTypes.Role, "ADMIN"),
                        new System.Security.Claims.Claim(System.Security.Claims.ClaimTypes.Name, "Jean Dupont")
                    },
                    "mock"));

            _controller.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext { User = user }
            };

            // Act
            var result = _controller.Verify();

            // Assert
            var okResult = result as OkObjectResult;
            okResult.Should().NotBeNull();
            okResult!.StatusCode.Should().Be(StatusCodes.Status200OK);
        }
    }
}
