using ContractFlowAPI.Data;
using ContractFlowAPI.FrontServices.DTOs;
using ContractFlowAPI.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ContractFlowAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    [Produces("application/json")]
    public class ClientsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<ClientsController> _logger;

        public ClientsController(ApplicationDbContext context, ILogger<ClientsController> logger)
        {
            _context = context;
            _logger = logger;
        }

        /// <summary>
        /// Récupère tous les clients (réservé aux administrateurs et gestionnaires)
        /// </summary>
        [HttpGet]
        [Authorize(Roles = "ADMIN,GESTIONNAIRE")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<Client>>> GetClients()
        {
            var clients = await _context.Clients
                .Include(c => c.Contrats)
                .OrderByDescending(c => c.DateCreation)
                .ToListAsync();

            return Ok(clients);
        }

        /// <summary>
        /// Récupère un client par son ID
        /// </summary>
        [HttpGet("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<ActionResult<Client>> GetClient(int id)
        {
            // Vérification des droits : l'utilisateur ne peut voir que ses propres données
            var userRole = User.FindFirst(System.Security.Claims.ClaimTypes.Role)?.Value;
            var userClientId = User.FindFirst("ClientId")?.Value;

            if (userRole != "ADMIN" && userRole != "GESTIONNAIRE" && userClientId != id.ToString())
            {
                return Forbid();
            }

            var client = await _context.Clients
                .Include(c => c.Contrats)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (client == null)
                return NotFound(new { message = $"Client avec l'ID {id} non trouvé" });

            return Ok(client);
        }

        /// <summary>
        /// Crée un nouveau client
        /// </summary>
        [HttpPost]
        [Authorize(Roles = "ADMIN,GESTIONNAIRE")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<Client>> CreateClient([FromBody] CreateClientDto createDto)
        {
            // Vérifier si l'email existe déjà
            var emailExists = await _context.Clients.AnyAsync(c => c.Email == createDto.Email);
            if (emailExists)
                return BadRequest(new { message = "Un client avec cet email existe déjà" });

            var client = new Client
            {
                Nom = createDto.Nom,
                Prenom = createDto.Prenom,
                Email = createDto.Email,
                Telephone = createDto.Telephone,
                DateNaissance = createDto.DateNaissance,
                Adresse = createDto.Adresse,
                CodePostal = createDto.CodePostal,
                Ville = createDto.Ville,
                DateCreation = DateTime.Now,
                Statut = "ACTIF"
            };

            _context.Clients.Add(client);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetClient), new { id = client.Id }, client);
        }

        /// <summary>
        /// Met à jour un client
        /// </summary>
        [HttpPut("{id}")]
        [Authorize(Roles = "ADMIN,GESTIONNAIRE")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<Client>> UpdateClient(int id, [FromBody] UpdateClientDto updateDto)
        {
            var client = await _context.Clients.FindAsync(id);
            if (client == null)
                return NotFound(new { message = $"Client avec l'ID {id} non trouvé" });

            if (!string.IsNullOrEmpty(updateDto.Nom))
                client.Nom = updateDto.Nom;

            if (!string.IsNullOrEmpty(updateDto.Prenom))
                client.Prenom = updateDto.Prenom;

            if (!string.IsNullOrEmpty(updateDto.Email))
                client.Email = updateDto.Email;

            if (!string.IsNullOrEmpty(updateDto.Telephone))
                client.Telephone = updateDto.Telephone;

            if (updateDto.DateNaissance.HasValue)
                client.DateNaissance = updateDto.DateNaissance.Value;

            if (!string.IsNullOrEmpty(updateDto.Adresse))
                client.Adresse = updateDto.Adresse;

            if (!string.IsNullOrEmpty(updateDto.CodePostal))
                client.CodePostal = updateDto.CodePostal;

            if (!string.IsNullOrEmpty(updateDto.Ville))
                client.Ville = updateDto.Ville;

            if (!string.IsNullOrEmpty(updateDto.Statut))
                client.Statut = updateDto.Statut;

            await _context.SaveChangesAsync();

            return Ok(client);
        }

        /// <summary>
        /// Supprime un client
        /// </summary>
        [HttpDelete("{id}")]
        [Authorize(Roles = "ADMIN")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult> DeleteClient(int id)
        {
            var client = await _context.Clients
                .Include(c => c.Contrats)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (client == null)
                return NotFound(new { message = $"Client avec l'ID {id} non trouvé" });

            // Vérifier si le client a des contrats
            if (client.Contrats.Any())
                return BadRequest(new { message = "Impossible de supprimer un client qui a des contrats" });

            _context.Clients.Remove(client);
            await _context.SaveChangesAsync();

            return Ok(new { message = $"Client {client.Nom} {client.Prenom} supprimé avec succès" });
        }
    }
}
