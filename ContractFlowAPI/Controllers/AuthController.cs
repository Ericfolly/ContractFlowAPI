using ContractFlowAPI.FrontServices.DTOs;
using ContractFlowAPI.FrontServices.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ContractFlowAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;
        private readonly ILogger<AuthController> _logger;

        public AuthController(IAuthService authService, ILogger<AuthController> logger)
        {
            _authService = authService;
            _logger = logger;
        }

        /// <summary>
        /// Authentification et obtention du token JWT
        /// </summary>
        /// <remarks>
        /// Exemple de requête :
        /// 
        ///     POST /api/auth/login
        ///     {
        ///         "email": "admin@insureapi.com",
        ///         "password": "Admin123!"
        ///     }
        /// </remarks>
        [HttpPost("login")]
        [AllowAnonymous]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<ActionResult<AuthResponseDto>> Login([FromBody] LoginDto request)
        {
            var utilisateur = await _authService.Authentifier(request.Email, request.Password);

            if (utilisateur == null)
                return Unauthorized(new { message = "Email ou mot de passe incorrect" });

            var token = _authService.GenererTokenJwt(utilisateur);

            return Ok(new AuthResponseDto
            {
                Token = token,
                ExpiresIn = 3600,
                Utilisateur = new UtilisateurDto
                {
                    Id = utilisateur.Id,
                    Email = utilisateur.Email,
                    Nom = utilisateur.Nom,
                    Prenom = utilisateur.Prenom,
                    Role = utilisateur.Role,
                    ClientId = utilisateur.ClientId
                }
            });
        }

        /// <summary>
        /// Création d'un nouvel utilisateur (réservé aux administrateurs)
        /// </summary>
        [HttpPost("register")]
        [AllowAnonymous]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<UtilisateurDto>> Register([FromBody] RegisterDto request)
        {
            var result = await _authService.CreerUtilisateur(request);

            if (result == null)
                return BadRequest(new { message = "Cet email est déjà utilisé" });

            return CreatedAtAction(nameof(Login), new { id = result.Id }, new UtilisateurDto
            {
                Id = result.Id,
                Email = result.Email,
                Nom = result.Nom,
                Prenom = result.Prenom,
                Role = result.Role,
                ClientId = result.ClientId
            });
        }

        /// <summary>
        /// Vérifie si le token est valide (endpoint protégé)
        /// </summary>
        [HttpGet("verify")]
        [Authorize]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public IActionResult Verify()
        {
            var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            var userRole = User.FindFirst(System.Security.Claims.ClaimTypes.Role)?.Value;
            var userName = User.Identity?.Name;

            return Ok(new
            {
                message = "Token valide",
                userId,
                userRole,
                userName,
                expiresIn = 3600
            });
        }
    }
}
