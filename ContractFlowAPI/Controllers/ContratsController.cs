using ContractFlowAPI.FrontServices.DTOs;
using ContractFlowAPI.FrontServices.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ContractFlowAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    [Produces("application/json")]
    public class ContratsController : ControllerBase
    {
        private readonly IContratService _contratService;
        private readonly ILogger<ContratsController> _logger;

        public ContratsController(IContratService contratService, ILogger<ContratsController> logger)
        {
            _contratService = contratService;
            _logger = logger;
        }

        /// <summary>
        /// Récupère tous les contrats (réservé aux administrateurs)
        /// </summary>
        [HttpGet]
        [Authorize(Roles = "ADMIN,GESTIONNAIRE")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<ContratDto>>> GetContrats()
        {
            var contrats = await _contratService.GetAllContratsAsync();
            return Ok(contrats);
        }

        /// <summary>
        /// Récupère un contrat par son ID
        /// </summary>
        [HttpGet("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ContratDto>> GetContrat(int id)
        {
            var contrat = await _contratService.GetContratByIdAsync(id);
            if (contrat == null)
                return NotFound(new { message = $"Contrat avec l'ID {id} non trouvé" });

            return Ok(contrat);
        }

        /// <summary>
        /// Récupère les contrats d'un client
        /// </summary>
        [HttpGet("client/{clientId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<ContratDto>>> GetContratsByClient(int clientId)
        {
            var contrats = await _contratService.GetContratsByClientAsync(clientId);
            return Ok(contrats);
        }

        /// <summary>
        /// Récupère les contrats actifs
        /// </summary>
        [HttpGet("actifs")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<ContratDto>>> GetContratsActifs()
        {
            var contrats = await _contratService.GetContratsActifsAsync();
            return Ok(contrats);
        }

        /// <summary>
        /// Crée un nouveau contrat
        /// </summary>
        [HttpPost]
        [Authorize(Roles = "ADMIN,GESTIONNAIRE")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<ContratDto>> CreateContrat([FromBody] CreateContratDto createDto)
        {
            try
            {
                var contrat = await _contratService.CreateContratAsync(createDto);
                return CreatedAtAction(nameof(GetContrat), new { id = contrat.Id }, contrat);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Met à jour un contrat
        /// </summary>
        [HttpPut("{id}")]
        [Authorize(Roles = "ADMIN,GESTIONNAIRE")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ContratDto>> UpdateContrat(int id, [FromBody] UpdateContratDto updateDto)
        {
            var contrat = await _contratService.UpdateContratAsync(id, updateDto);
            if (contrat == null)
                return NotFound(new { message = $"Contrat avec l'ID {id} non trouvé" });

            return Ok(contrat);
        }

        /// <summary>
        /// Résilie un contrat
        /// </summary>
        [HttpPatch("{id}/resilier")]
        [Authorize(Roles = "ADMIN,GESTIONNAIRE")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult> ResilierContrat(int id, [FromBody] string motif)
        {
            var result = await _contratService.ResilierContratAsync(id, motif);
            if (!result)
                return NotFound(new { message = $"Contrat avec l'ID {id} non trouvé ou déjà résilié" });

            return Ok(new { message = "Contrat résilié avec succès" });
        }

        /// <summary>
        /// Supprime un contrat
        /// </summary>
        [HttpDelete("{id}")]
        [Authorize(Roles = "ADMIN")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult> DeleteContrat(int id)
        {
            var result = await _contratService.DeleteContratAsync(id);
            if (!result)
                return NotFound(new { message = $"Contrat avec l'ID {id} non trouvé" });

            return Ok(new { message = "Contrat supprimé avec succès" });
        }

        /// <summary>
        /// Calcule le montant total des primes pour un client
        /// </summary>
        [HttpGet("calcul-primes/{clientId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<object>> CalculerPrimesClient(int clientId)
        {
            var result = await _contratService.CalculerPrimesClientAsync(clientId);
            return Ok(result);
        }
    }
}
