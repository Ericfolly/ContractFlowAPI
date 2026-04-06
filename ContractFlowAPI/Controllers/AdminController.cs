using ContractFlowAPI.FrontServices.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ContractFlowAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "ADMIN")]
    [Produces("application/json")]
    public class AdminController : ControllerBase
    {
        private readonly IBatchService _batchService;
        private readonly ILogger<AdminController> _logger;

        public AdminController(IBatchService batchService, ILogger<AdminController> logger)
        {
            _batchService = batchService;
            _logger = logger;
        }

        /// <summary>
        /// Exécute le batch de traitement des échéances
        /// </summary>
        [HttpPost("batch/echeances")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult> ExecuterBatchEcheances()
        {
            await _batchService.TraiterEcheancesAsync();
            return Ok(new { message = "Batch des échéances exécuté avec succès" });
        }

        /// <summary>
        /// Exécute le batch d'envoi des relances
        /// </summary>
        [HttpPost("batch/relances")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult> ExecuterBatchRelances()
        {
            await _batchService.EnvoyerRelancesAsync();
            return Ok(new { message = "Batch des relances exécuté avec succès" });
        }

        /// <summary>
        /// Vérifie l'état de santé de l'API
        /// </summary>
        [HttpGet("health")]
        [AllowAnonymous]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public IActionResult Health()
        {
            return Ok(new
            {
                status = "healthy",
                timestamp = DateTime.Now,
                version = "1.0.0"
            });
        }
    }
}
