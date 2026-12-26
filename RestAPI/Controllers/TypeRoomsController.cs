
using Microsoft.AspNetCore.Mvc;
using RestAPI.Services;
using Share.Models;

namespace RestAPI.Controllers
{
    /// <summary>
    /// Контроллер для работы с типами помещений.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class TypeRoomsController : ControllerBase
    {
        private readonly TypeRoomsService _service;
        private readonly ILogger<TypeRoomsController> _logger;

        public TypeRoomsController(
            TypeRoomsService service,
            ILogger<TypeRoomsController> logger)
        {
            _service = service;
            _logger = logger;
        }

        /// <summary>
        /// Получает список всех типов помещений.
        /// </summary>
        /// <response code="200">Список типов помещений успешно получен.</response>
        /// <response code="500">Внутренняя ошибка сервера.</response>
        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<TypeRooms>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<IEnumerable<TypeRooms>>> GetAll()
        {
            try
            {
                var types = await _service.GetAllAsync();
                return Ok(types);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при получении списка типов помещений.");

                return StatusCode(500, new
                {
                    message = "Произошла ошибка на сервере."
                });
            }
        }

        /// <summary>
        /// Получает тип помещения по идентификатору.
        /// </summary>
        /// <param name="id">Идентификатор типа помещения.</param>
        /// <response code="200">Тип помещения успешно найден.</response>
        /// <response code="404">Тип помещения не найден.</response>
        /// <response code="500">Внутренняя ошибка сервера.</response>
        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(TypeRooms), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<TypeRooms>> GetById(int id)
        {
            try
            {
                var type = await _service.GetByIdAsync(id);

                if (type == null)
                {
                    return NotFound(new
                    {
                        message = $"Тип помещения с ID {id} не найден."
                    });
                }

                return Ok(type);
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Ошибка при получении типа помещения с ID {TypeRoomId}.",
                    id);

                return StatusCode(500, new
                {
                    message = "Произошла ошибка на сервере."
                });
            }
        }

        /// <summary>
        /// Создаёт новый тип помещения.
        /// </summary>
        /// <param name="model">Данные нового типа помещения.</param>
        /// <response code="201">Тип помещения успешно создан.</response>
        /// <response code="400">Переданы некорректные данные.</response>
        /// <response code="500">Внутренняя ошибка сервера.</response>
        [HttpPost]
        [ProducesResponseType(typeof(TypeRooms), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Create([FromBody] TypeRooms model)
        {
            try
            {
                var type = await _service.CreateAsync(model);

                return CreatedAtAction(
                    nameof(GetById),
                    new { id = type.Id },
                    type);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при создании типа помещения.");

                return StatusCode(500, new
                {
                    message = "Не удалось создать тип помещения."
                });
            }
        }

        /// <summary>
        /// Обновляет данные существующего типа помещения.
        /// </summary>
        /// <param name="id">Идентификатор типа помещения.</param>
        /// <param name="model">Новые данные типа помещения.</param>
        /// <response code="204">Данные успешно обновлены.</response>
        /// <response code="400">Переданы некорректные данные или ID не совпадает с ID модели.</response>
        /// <response code="404">Тип помещения не найден.</response>
        /// <response code="500">Внутренняя ошибка сервера.</response>
        [HttpPut("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Update(int id, [FromBody] TypeRooms model)
        {
            try
            {
                if (id != model.Id)
                {
                    return BadRequest(new
                    {
                        message = "ID в адресе запроса не совпадает с ID типа помещения."
                    });
                }

                var updated = await _service.UpdateAsync(id, model);

                if (!updated)
                {
                    return NotFound(new
                    {
                        message = $"Тип помещения с ID {id} не найден."
                    });
                }

                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Ошибка при обновлении типа помещения с ID {TypeRoomId}.",
                    id);

                return StatusCode(500, new
                {
                    message = "Не удалось обновить тип помещения."
                });
            }
        }

        /// <summary>
        /// Удаляет тип помещения.
        /// </summary>
        /// <param name="id">Идентификатор типа помещения.</param>
        /// <response code="204">Тип помещения успешно удалён.</response>
        /// <response code="404">Тип помещения не найден.</response>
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
                        message = $"Тип помещения с ID {id} не найден."
                    });
                }

                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Ошибка при удалении типа помещения с ID {TypeRoomId}.",
                    id);

                return StatusCode(500, new
                {
                    message = "Не удалось удалить тип помещения."
                });
            }
        }
    }
}
