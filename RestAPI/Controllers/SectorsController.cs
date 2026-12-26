using Microsoft.AspNetCore.Mvc;
using RestAPI.Services;
using Share.Models;

namespace RestAPI.Controllers
{
    /// <summary>
    /// Контроллер для работы с секторами.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class SectorsController : ControllerBase
    {
        private readonly SectorsService _service;
        private readonly ILogger<SectorsController> _logger;

        public SectorsController(
            SectorsService service,
            ILogger<SectorsController> logger)
        {
            _service = service;
            _logger = logger;
        }

        /// <summary>
        /// Получает список всех секторов.
        /// </summary>
        /// <response code="200">Список секторов успешно получен.</response>
        /// <response code="500">Внутренняя ошибка сервера.</response>
        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<Sectors>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<IEnumerable<Sectors>>> GetAll()
        {
            try
            {
                var sectors = await _service.GetAllAsync();
                return Ok(sectors);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при получении списка секторов.");

                return StatusCode(500, new
                {
                    message = "Произошла ошибка на сервере."
                });
            }
        }

        /// <summary>
        /// Получает сектор по идентификатору.
        /// </summary>
        /// <param name="id">Идентификатор сектора.</param>
        /// <response code="200">Сектор успешно найден.</response>
        /// <response code="404">Сектор не найден.</response>
        /// <response code="500">Внутренняя ошибка сервера.</response>
        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(Sectors), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<Sectors>> GetById(int id)
        {
            try
            {
                var sector = await _service.GetByIdAsync(id);

                if (sector == null)
                {
                    return NotFound(new
                    {
                        message = $"Сектор с ID {id} не найден."
                    });
                }

                return Ok(sector);
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Ошибка при получении сектора с ID {SectorId}.",
                    id);

                return StatusCode(500, new
                {
                    message = "Произошла ошибка на сервере."
                });
            }
        }

        /// <summary>
        /// Создаёт новый сектор.
        /// </summary>
        /// <param name="model">Данные нового сектора.</param>
        /// <response code="201">Сектор успешно создан.</response>
        /// <response code="400">Переданы некорректные данные.</response>
        /// <response code="500">Внутренняя ошибка сервера.</response>
        [HttpPost]
        [ProducesResponseType(typeof(Sectors), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Create([FromBody] Sectors model)
        {
            try
            {
                var sector = await _service.CreateAsync(model);

                return CreatedAtAction(
                    nameof(GetById),
                    new { id = sector.Id },
                    sector);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при создании сектора.");

                return StatusCode(500, new
                {
                    message = "Не удалось создать сектор."
                });
            }
        }

        /// <summary>
        /// Обновляет данные существующего сектора.
        /// </summary>
        /// <param name="id">Идентификатор сектора.</param>
        /// <param name="model">Новые данные сектора.</param>
        /// <response code="204">Данные успешно обновлены.</response>
        /// <response code="400">Переданы некорректные данные или ID не совпадает с ID модели.</response>
        /// <response code="404">Сектор не найден.</response>
        /// <response code="500">Внутренняя ошибка сервера.</response>
        [HttpPut("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Update(int id, [FromBody] Sectors model)
        {
            try
            {
                if (id != model.Id)
                {
                    return BadRequest(new
                    {
                        message = "ID в адресе запроса не совпадает с ID сектора."
                    });
                }

                var updated = await _service.UpdateAsync(id, model);

                if (!updated)
                {
                    return NotFound(new
                    {
                        message = $"Сектор с ID {id} не найден."
                    });
                }

                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Ошибка при обновлении сектора с ID {SectorId}.",
                    id);

                return StatusCode(500, new
                {
                    message = "Не удалось обновить сектор."
                });
            }
        }

        /// <summary>
        /// Удаляет сектор.
        /// </summary>
        /// <param name="id">Идентификатор сектора.</param>
        /// <response code="204">Сектор успешно удалён.</response>
        /// <response code="404">Сектор не найден.</response>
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
                        message = $"Сектор с ID {id} не найден."
                    });
                }

                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Ошибка при удалении сектора с ID {SectorId}.",
                    id);

                return StatusCode(500, new
                {
                    message = "Не удалось удалить сектор."
                });
            }
        }
    }
}
