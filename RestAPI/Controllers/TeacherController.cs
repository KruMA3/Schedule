
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MySqlConnector;
using RestAPI.Services;
using Share.Models;

namespace RestAPI.Controllers
{
    /// <summary>
    /// Контроллер для работы с преподавателями.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class TeacherController : ControllerBase
    {
        private readonly TeacherService _service;
        private readonly ILogger<TeacherController> _logger;

        public TeacherController(
            TeacherService teacherService,
            ILogger<TeacherController> logger)
        {
            _service = teacherService;
            _logger = logger;
        }

        /// <summary>
        /// Получает список всех преподавателей.
        /// </summary>
        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<Teacher>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<IEnumerable<Teacher>>> GetAll()
        {
            try
            {
                var teachers = await _service.GetAllAsync();

                foreach (var teacher in teachers)
                    teacher.Password = string.Empty;

                return Ok(teachers);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при получении списка преподавателей.");

                return StatusCode(500, new
                {
                    message = "Произошла ошибка на сервере."
                });
            }
        }

        /// <summary>
        /// Получает преподавателя по идентификатору.
        /// </summary>
        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(Teacher), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<Teacher>> GetById(int id)
        {
            try
            {
                var teacher = await _service.GetByIdAsync(id);

                if (teacher == null)
                    return NotFound(new
                    {
                        message = $"Преподаватель с идентификатором {id} не найден."
                    });

                teacher.Password = string.Empty;

                return Ok(teacher);
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Ошибка при получении преподавателя с идентификатором {Id}.",
                    id);

                return StatusCode(500, new
                {
                    message = "Произошла ошибка на сервере."
                });
            }
        }

        /// <summary>
        /// Создаёт нового преподавателя.
        /// </summary>
        [HttpPost]
        [ProducesResponseType(typeof(Teacher), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Create([FromBody] Teacher model)
        {
            try
            {
                var teacher = await _service.CreateAsync(model);

                teacher.Password = string.Empty;

                return CreatedAtAction(
                    nameof(GetById),
                    new { id = teacher.Id },
                    teacher);
            }
            catch (DbUpdateException ex) when (
                ex.InnerException is MySqlException mysqlEx &&
                mysqlEx.Number == 1062)
            {
                _logger.LogWarning(
                    ex,
                    "Попытка создания преподавателя с дублирующимися данными.");

                return Conflict(new
                {
                    message = "Преподаватель с такими данными уже существует."
                });
            }
            catch (DbUpdateException ex)
            {
                _logger.LogError(
                    ex,
                    "Ошибка базы данных при создании преподавателя.");

                return StatusCode(500, new
                {
                    message = "Не удалось сохранить преподавателя в базе данных."
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при создании преподавателя.");

                return StatusCode(500, new
                {
                    message = "Не удалось создать преподавателя."
                });
            }
        }

        /// <summary>
        /// Обновляет данные существующего преподавателя.
        /// </summary>
        /// <param name="id">Идентификатор преподавателя.</param>
        /// <param name="model">Новые данные преподавателя.</param>
        /// <response code="204">Данные успешно обновлены.</response>
        /// <response code="400">Переданы некорректные данные или ID не совпадает с ID модели.</response>
        /// <response code="404">Преподаватель не найден.</response>
        /// <response code="500">Внутренняя ошибка сервера.</response>
        [HttpPut("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Update(int id, [FromBody] Teacher model)
        {
            if (id != model.Id)
            {
                return BadRequest(new
                {
                    message = "ID в адресе запроса не совпадает с ID преподавателя."
                });
            }

            try
            {
                var updated = await _service.UpdateAsync(id, model);

                if (!updated)
                {
                    return NotFound(new
                    {
                        message = $"Преподаватель с ID {id} не найден."
                    });
                }

                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Ошибка при обновлении преподавателя с ID {TeacherId}.",
                    id);

                return StatusCode(500, new
                {
                    message = "Не удалось обновить данные преподавателя. Попробуйте позже."
                });
            }
        }

        /// <summary>
        /// Удаляет преподавателя.
        /// </summary>
        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var result = await _service.DeleteAsync(id);

                if (!result)
                    return NotFound(new
                    {
                        message = "Преподаватель не найден."
                    });

                return Ok(new
                {
                    message = "Преподаватель успешно удалён."
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Ошибка при удалении преподавателя с ID {Id}.",
                    id);

                return StatusCode(500, new
                {
                    message = "Не удалось удалить преподавателя."
                });
            }
        }
    }
}
