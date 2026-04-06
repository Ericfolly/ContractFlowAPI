using ContractFlowAPI.Data;
using ContractFlowAPI.FrontServices.DTOs;
using ContractFlowAPI.FrontServices;
using ContractFlowAPI.Tests.Helpers;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Moq;

namespace ContractFlowAPI.Tests.Services
{
    public class AuthServiceTests : IDisposable
    {
        private readonly ApplicationDbContext _context;
        private readonly AuthService _authService;
        private readonly IConfiguration _configuration;

        public AuthServiceTests()
        {
            // Configuration de la base de données en mémoire
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            _context = new ApplicationDbContext(options);

            // Configuration JWT mock
            var configurationMock = new Mock<IConfiguration>();
            var jwtSettingsMock = new Mock<IConfigurationSection>();
            var secretSectionMock = new Mock<IConfigurationSection>();

            secretSectionMock.Setup(x => x.Value).Returns("ma-clé-secrète-très-longue-pour-les-tests-32-caractères");
            jwtSettingsMock.Setup(x => x.GetSection("Secret")).Returns(secretSectionMock.Object);
            jwtSettingsMock.Setup(x => x["Issuer"]).Returns("InsureAPI");
            jwtSettingsMock.Setup(x => x["Audience"]).Returns("InsureAPIClients");
            jwtSettingsMock.Setup(x => x["ExpirationMinutes"]).Returns("60");
            configurationMock.Setup(x => x.GetSection("JwtSettings")).Returns(jwtSettingsMock.Object);

            _configuration = configurationMock.Object;
            _authService = new AuthService(_context, _configuration);
        }

        [Fact]
        public async Task Authentifier_AvecIdentifiantsValides_RetourneUtilisateur()
        {
            // Arrange
            var utilisateur = TestDataFactory.CreateUtilisateur(1, "test@test.com", "USER");
            utilisateur.PasswordHash = BCrypt.Net.BCrypt.HashPassword("Password123!");
            _context.Utilisateurs.Add(utilisateur);
            await _context.SaveChangesAsync();

            // Act
            var result = await _authService.Authentifier("test@test.com", "Password123!");

            // Assert
            result.Should().NotBeNull();
            result!.Email.Should().Be("test@test.com");
            result.Role.Should().Be("USER");
        }

        [Fact]
        public async Task Authentifier_AvecEmailInexistant_RetourneNull()
        {
            // Act
            var result = await _authService.Authentifier("inexistant@test.com", "Password123!");

            // Assert
            result.Should().BeNull();
        }

        [Fact]
        public async Task Authentifier_AvecMotDePasseIncorrect_RetourneNull()
        {
            // Arrange
            var utilisateur = TestDataFactory.CreateUtilisateur(1, "test@test.com", "USER");
            utilisateur.PasswordHash = BCrypt.Net.BCrypt.HashPassword("Password123!");
            _context.Utilisateurs.Add(utilisateur);
            await _context.SaveChangesAsync();

            // Act
            var result = await _authService.Authentifier("test@test.com", "WrongPassword");

            // Assert
            result.Should().BeNull();
        }

        [Fact]
        public async Task Authentifier_AvecUtilisateurInactif_RetourneNull()
        {
            // Arrange
            var utilisateur = TestDataFactory.CreateUtilisateur(1, "test@test.com", "USER");
            utilisateur.PasswordHash = BCrypt.Net.BCrypt.HashPassword("Password123!");
            utilisateur.Actif = false;
            _context.Utilisateurs.Add(utilisateur);
            await _context.SaveChangesAsync();

            // Act
            var result = await _authService.Authentifier("test@test.com", "Password123!");

            // Assert
            result.Should().BeNull();
        }

        [Fact]
        public void GenererTokenJwt_AvecUtilisateurValide_RetourneTokenNonVide()
        {
            // Arrange
            var utilisateur = TestDataFactory.CreateUtilisateur(1, "test@test.com", "ADMIN");

            // Act
            var token = _authService.GenererTokenJwt(utilisateur);

            // Assert
            token.Should().NotBeNullOrEmpty();
            token.Should().Contain(".");
        }

        [Fact]
        public async Task CreerUtilisateur_AvecEmailUnique_RetourneUtilisateur()
        {
            // Arrange
            var registerDto = new RegisterDto
            {
                Email = "nouveau@test.com",
                Password = "Password123!",
                Nom = "Dupont",
                Prenom = "Jean",
                Role = "USER"
            };

            // Act
            var result = await _authService.CreerUtilisateur(registerDto);

            // Assert
            result.Should().NotBeNull();
            result!.Email.Should().Be("nouveau@test.com");
            result.Nom.Should().Be("Dupont");
            result.Role.Should().Be("USER");

            // Vérifier que le mot de passe est hashé
            result.PasswordHash.Should().NotBe("Password123!");
        }

        [Fact]
        public async Task CreerUtilisateur_AvecEmailExistant_RetourneNull()
        {
            // Arrange
            var utilisateur = TestDataFactory.CreateUtilisateur(1, "existant@test.com", "USER");
            utilisateur.PasswordHash = BCrypt.Net.BCrypt.HashPassword("Password123!");
            _context.Utilisateurs.Add(utilisateur);
            await _context.SaveChangesAsync();

            var registerDto = new RegisterDto
            {
                Email = "existant@test.com",
                Password = "Password123!",
                Nom = "Dupont",
                Prenom = "Jean"
            };

            // Act
            var result = await _authService.CreerUtilisateur(registerDto);

            // Assert
            result.Should().BeNull();
        }

        [Fact]
        public async Task ChangerMotDePasse_AvecAncienMotDePasseCorrect_RetourneTrue()
        {
            // Arrange
            var utilisateur = TestDataFactory.CreateUtilisateur(1, "test@test.com", "USER");
            utilisateur.PasswordHash = BCrypt.Net.BCrypt.HashPassword("OldPassword123!");
            _context.Utilisateurs.Add(utilisateur);
            await _context.SaveChangesAsync();

            // Act
            var result = await _authService.ChangerMotDePasse(1, "OldPassword123!", "NewPassword123!");

            // Assert
            result.Should().BeTrue();

            // Vérifier que le nouveau mot de passe fonctionne
            var updatedUser = await _context.Utilisateurs.FindAsync(1);
            BCrypt.Net.BCrypt.Verify("NewPassword123!", updatedUser!.PasswordHash).Should().BeTrue();
        }

        [Fact]
        public async Task ChangerMotDePasse_AvecAncienMotDePasseIncorrect_RetourneFalse()
        {
            // Arrange
            var utilisateur = TestDataFactory.CreateUtilisateur(1, "test@test.com", "USER");
            utilisateur.PasswordHash = BCrypt.Net.BCrypt.HashPassword("OldPassword123!");
            _context.Utilisateurs.Add(utilisateur);
            await _context.SaveChangesAsync();

            // Act
            var result = await _authService.ChangerMotDePasse(1, "WrongPassword", "NewPassword123!");

            // Assert
            result.Should().BeFalse();
        }

        [Fact]
        public async Task ChangerMotDePasse_AvecUtilisateurInexistant_RetourneFalse()
        {
            // Act
            var result = await _authService.ChangerMotDePasse(999, "OldPassword123!", "NewPassword123!");

            // Assert
            result.Should().BeFalse();
        }

        public void Dispose()
        {
            _context.Dispose();
        }
    }
}
