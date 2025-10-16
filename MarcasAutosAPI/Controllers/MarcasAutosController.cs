using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MarcasAutosAPI.Data;
using MarcasAutosAPI.Models;

namespace MarcasAutosAPI.Controllers
{
    /// <summary>
    /// Controlador para gestionar las operaciones relacionadas con marcas de autos
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class MarcasAutosController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<MarcasAutosController> _logger;

        public MarcasAutosController(
            ApplicationDbContext context,
            ILogger<MarcasAutosController> logger)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        /// <summary>
        /// Obtiene todas las marcas de autos de la base de datos
        /// </summary>
        /// <returns>Lista de marcas de autos</returns>
        /// <response code="200">Retorna la lista de marcas de autos</response>
        /// <response code="500">Error interno del servidor</response>
        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<MarcaAuto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<IEnumerable<MarcaAuto>>> GetMarcasAutos()
        {
            try
            {
                _logger.LogInformation("Obteniendo todas las marcas de autos");

                var marcas = await _context.MarcasAutos
                    .OrderBy(m => m.Nombre)
                    .ToListAsync();

                _logger.LogInformation($"Se encontraron {marcas.Count} marcas de autos");

                return Ok(marcas);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener las marcas de autos");
                return StatusCode(500, "Error interno del servidor al obtener las marcas de autos");
            }
        }

        /// <summary>
        /// Obtiene una marca de auto específica por su ID
        /// </summary>
        /// <param name="id">ID de la marca de auto</param>
        /// <returns>Marca de auto solicitada</returns>
        /// <response code="200">Retorna la marca de auto solicitada</response>
        /// <response code="404">Marca de auto no encontrada</response>
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(MarcaAuto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<MarcaAuto>> GetMarcaAuto(int id)
        {
            try
            {
                _logger.LogInformation($"Obteniendo marca de auto con ID: {id}");

                var marca = await _context.MarcasAutos.FindAsync(id);

                if (marca == null)
                {
                    _logger.LogWarning($"Marca de auto con ID {id} no encontrada");
                    return NotFound($"Marca de auto con ID {id} no encontrada");
                }

                return Ok(marca);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error al obtener la marca de auto con ID {id}");
                return StatusCode(500, "Error interno del servidor");
            }
        }

        /// <summary>
        /// Obtiene el conteo total de marcas de autos
        /// </summary>
        /// <returns>Número total de marcas</returns>
        [HttpGet("count")]
        [ProducesResponseType(typeof(int), StatusCodes.Status200OK)]
        public async Task<ActionResult<int>> GetMarcasAutosCount()
        {
            try
            {
                var count = await _context.MarcasAutos.CountAsync();
                _logger.LogInformation($"Total de marcas de autos: {count}");
                return Ok(count);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener el conteo de marcas");
                return StatusCode(500, "Error interno del servidor");
            }
        }
    }
}