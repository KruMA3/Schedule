
using Microsoft.AspNetCore.Mvc;
using RestAPI.Services;
using Share.Models;

namespace RestAPI.Controllers
{
    /// <summary>
    /// Контроллер для работы с помещениями.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class RoomsController : ControllerBase
    {
        private readonly RoomsService _service;
        private readonly ILogger<RoomsController> _logger;

        public RoomsController(
            RoomsService roomsService,
            ILogger<RoomsController> logger)
        {
            _service = roomsService;
            _logger = logger;
        }

        /// <summary>
        /// Получает список всех помещений.
        /// </summary>
        /// <response code="200">Список помещений успешно получен.</response>
        /// <response code="500">Внутренняя ошибка сервера.</response>
        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<Rooms>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<IEnumerable<Rooms>>> GetAll()
        {
            try
            {
                var rooms = await _service.GetAllAsync();
                return Ok(rooms);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при получении списка помещений.");

                return StatusCode(500, new
                {
                    message = "Произошла ошибка на сервере."
                });
            }
        }

        /// <summary>
        /// Получает помещение по идентификатору.
        /// </summary>
        /// <param name="id">Идентификатор помещения.</param>
        /// <response code="200">Помещение успешно найдено.</response>
        /// <response code="404">Помещение не найдено.</response>
        /// <response code="500">Внутренняя ошибка сервера.</response>
        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(Rooms), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<Rooms>> GetById(int id)
        {
            try
            {
                var room = await _service.GetByIdAsync(id);

                if (room == null)
                {
                    return NotFound(new
                    {
                        message = $"Помещение с ID {id} не найдено."
                    });
                }

                return Ok(room);
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Ошибка при получении помещения с ID {RoomId}.",
                    id);

                return StatusCode(500, new
                {
                    message = "Произошла ошибка на сервере."
                });
            }
        }

        /// <summary>
        /// Создаёт новое помещение.
        /// </summary>
        /// <param name="model">Данные нового помещения.</param>
        /// <response code="201">Помещение успешно создано.</response>
        /// <response code="400">Переданы некорректные данные.</response>
        /// <response code="500">Внутренняя ошибка сервера.</response>
        [HttpPost]
        [ProducesResponseType(typeof(Rooms), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Create([FromBody] Rooms model)
        {
            try
            {
                var room = await _service.CreateAsync(model);

                return CreatedAtAction(
                    nameof(GetById),
                    new { id = room.Id },
                    room);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при создании помещения.");

                return StatusCode(500, new
                {
                    message = "Не удалось создать помещение."
                });
            }
        }

        /// <summary>
        /// Обновляет данные существующего помещения.
        /// </summary>
        /// <param name="id">Идентификатор помещения.</param>
        /// <param name="model">Новые данные помещения.</param>
        /// <response code="204">Данные успешно обновлены.</response>
        /// <response code="400">Переданы некорректные данные или ID не совпадает с ID модели.</response>
        /// <response code="404">Помещение не найдено.</response>
        /// <response code="500">Внутренняя ошибка сервера.</response>
        [HttpPut("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Update(int id, [FromBody] Rooms model)
        {
            try
            {
                if (id != model.Id)
                {
                    return BadRequest(new
                    {
                        message = "ID в адресе запроса не совпадает с ID помещения."
                    });
                }

                var updated = await _service.UpdateAsync(id, model);

                if (!updated)
                {
                    return NotFound(new
                    {
                        message = $"Помещение с ID {id} не найдено."
                    });
                }

                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Ошибка при обновлении помещения с ID {RoomId}.",
                    id);

                return StatusCode(500, new
                {
                    message = "Не удалось обновить помещение."
                });
            }
        }

        /// <summary>
        /// Удаляет помещение.
        /// </summary>
        /// <param name="id">Идентификатор помещения.</param>
        /// <response code="204">Помещение успешно удалено.</response>
        /// <response code="404">Помещение не найдено.</response>
        /// <response code="500">Внутренняя ошибка сервера.</response>
        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var deleted = await _service.DeleteAsync(id);

                if (!deleted)
                {
                    return NotFound(new
                    {
                        message = $"Помещение с ID {id} не найдено."
                    });
                }

                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Ошибка при удалении помещения с ID {RoomId}.",
                    id);

                return StatusCode(500, new
                {
                    message = "Не удалось удалить помещение."
                });
            }
        }
    }
}
