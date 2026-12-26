
using Microsoft.AspNetCore.Mvc;
using RestAPI.Services;
using Share.Models;

namespace RestAPI.Controllers
{
    /// <summary>
    /// Контроллер для получения ролей пользователей.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class RolesController : ControllerBase
    {
        private readonly RolesService _service;
        private readonly ILogger<RolesController> _logger;

        public RolesController(
            RolesService service,
            ILogger<RolesController> logger)
        {
            _service = service;
            _logger = logger;
        }

        /// <summary>
        /// Получает список всех ролей.
        /// </summary>
        /// <response code="200">Список ролей успешно получен.</response>
        /// <response code="500">Внутренняя ошибка сервера.</response>
        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<Roles>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<IEnumerable<Roles>>> GetAll()
        {
            try
            {
                var roles = await _service.GetAllAsync();
                return Ok(roles);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при получении списка ролей.");

                return StatusCode(500, new
                {
                    message = "Произошла ошибка на сервере."
                });
            }
        }

        /// <summary>
        /// Получает роль по идентификатору.
        /// </summary>
        /// <param name="id">Идентификатор роли.</param>
        /// <response code="200">Роль успешно найдена.</response>
        /// <response code="404">Роль не найдена.</response>
        /// <response code="500">Внутренняя ошибка сервера.</response>
        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(Roles), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<Roles>> GetById(int id)
        {
            try
            {
                var role = await _service.GetByIdAsync(id);

                if (role == null)
                {
                    return NotFound(new
                    {
                        message = $"Роль с ID {id} не найдена."
                    });
                }

                return Ok(role);
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Ошибка при получении роли с ID {RoleId}.",
                    id);

                return StatusCode(500, new
                {
                    message = "Произошла ошибка на сервере."
                });
            }
        }
    }
}
