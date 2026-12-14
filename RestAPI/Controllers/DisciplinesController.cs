using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MySqlConnector;
using RestAPI.Services;
using Share.Models;

namespace RestAPI.Controllers
{
    /// <summary>
    /// Контроллер для управления дисциплинами
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class DisciplinesController : ControllerBase
    {
        private readonly DisciplinesService _service;
        private readonly ILogger<DisciplinesController> _logger;

        /// <summary>
        /// Создает новый экземпляр контроллера дисциплин.
        /// </summary>
        /// <param name="service">Сервис для работы с дисциплинами</param>
        /// <param name="logger">Логгер для записи информации</param>
        public DisciplinesController(
            DisciplinesService service, 
            ILogger<DisciplinesController> logger)
        {
            _service = service;
            _logger = logger;
        }

        /// <summary>
        /// Получает список всех учебных дисциплин.
        /// </summary>
        /// <returns>Список дисциплин</returns>
        /// <response code="200">Список успешно получен.</response>
        /// <response code="500">Произошла ошибка при получении списка дисциплин.</response>
        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<Disciplines>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<IEnumerable<Disciplines>>> GetAll()
        { 
            try
            {
                var result = await _service.GetAllAsync();
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при получении списка дисциплин");
                return StatusCode(500,new
                {
                    message = "Не удалось получить список дисциплин. Попробуйте позже."
                });
            }
        }


        /// <summary>
        /// Получает дисциплину по её идентификатору.
        /// </summary>
        /// <param name="id">Идентификатор дисциплины.</param>
        /// <returns>Найденная дисциплина.</returns>
        /// <response code="200">Дисциплина найдена.</response>
        /// <response code="404">Дисциплина не найдена.</response>
        /// <response code="500">Внутренняя ошибка сервера.</response>
        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(Disciplines), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<Disciplines>> GetById(int id)
        {
            try
            {
                var result = await _service.GetByIdAsync(id);

                if (result == null)
                    return NotFound(new
                    {
                        message = $"Дисциплина с ID {id} не найдена."
                    });

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Ошибка при получении дисциплины с ID {DisciplineId}",
                    id);

                return StatusCode(500, new
                {
                    message = "Не удалось получить дисциплину. Попробуйте позже."
                });
            }
        }



        /// <summary>
        /// Создаёт новую учебную дисциплину.
        /// </summary>
        /// <param name="model">Данные новой дисциплины.</param>
        /// <returns>Созданная дисциплина.</returns>
        /// <response code="201">Дисциплина успешно создана.</response>
        /// <response code="400">Переданы некорректные данные.</response>
        /// <response code="409">Дисциплина с таким кодом уже существует.</response>
        /// <response code="500">Внутренняя ошибка сервера.</response>
        [HttpPost]
        [ProducesResponseType(typeof(Disciplines), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<Disciplines>> Create([FromBody] Disciplines model)
        {
            try
            {
                var created = await _service.CreateAsync(model);

                return CreatedAtAction(
                    nameof(GetById),
                    new { id = created.Id },
                    created);
            }
            catch (DbUpdateException ex) when(
                ex.InnerException is MySqlException mySqlEx && 
                mySqlEx.Number == 1062)
            {
                _logger.LogWarning(
                    ex, 
                    "Попытка создать дисциплину с уже существующим кодом: {Code}", 
                    model.Code);

                return Conflict(new
                    {
                    message = $"Дисциплина с кодом '{model.Code}' уже существует."
                });
            }
            catch (DbUpdateException ex)
            {
                _logger.LogError(ex, "Ошибка базы данных при создании дисциплины.");

                return StatusCode(500, new
                {
                    message = "Не удалось сохранить дисциплину в базе данных."
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при создании дисциплины.");

                return StatusCode(500, new
                {
                    message = "Не удалось создать дисциплину. Попробуйте позже."
                });
            }
        }



        /// <summary>
        /// Обновляет данные существующей дисциплины.
        /// </summary>
        /// <param name="id">Идентификатор дисциплины.</param>
        /// <param name="model">Новые данные дисциплины.</param>
        /// <response code="204">Данные успешно обновлены.</response>
        /// <response code="400">Переданы некорректные данные или ID не совпадает с ID модели.</response>
        /// <response code="404">Дисциплина не найдена.</response>
        /// <response code="500">Внутренняя ошибка сервера.</response>
        [HttpPut("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Update(int id, [FromBody] Disciplines model)
        {
            try
            {
                if (id != model.Id)
                {
                    return BadRequest(new
                    {
                        message = "ID в адресе запроса не совпадает с ID дисциплины."
                    });
                }

                var updated = await _service.UpdateAsync(id, model);

                if (!updated)
                {
                    return NotFound(new
                    {
                        message = $"Дисциплина с ID {id} не найдена."
                    });
                }

                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Ошибка при обновлении дисциплины с ID {DisciplineId}",
                    id);

                return StatusCode(500, new
                {
                    message = "Не удалось обновить дисциплину. Попробуйте позже."
                });
            }
        }



        /// <summary>
        /// Удаляет дисциплину по её идентификатору.
        /// </summary>
        /// <param name="id">Идентификатор дисциплины.</param>
        /// <response code="204">Дисциплина успешно удалена.</response>
        /// <response code="404">Дисциплина не найдена.</response>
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
                        message = $"Дисциплина с ID {id} не найдена."
                    });
                }

                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Ошибка при удалении дисциплины с ID {DisciplineId}",
                    id);

                return StatusCode(500, new
                {
                    message = "Не удалось удалить дисциплину. Попробуйте позже."
                });
            }
        }

    }
}
