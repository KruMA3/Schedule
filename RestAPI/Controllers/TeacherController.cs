
using Microsoft.AspNetCore.Mvc;
using RestAPI.Services;

namespace RestAPI.Controllers
{
    /// <summary>
    /// Контроллер для получения и синхронизации преподавателей.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class TeacherController : ControllerBase
    {
        private readonly TeacherService _teacherService;
        private readonly ILogger<TeacherController> _logger;

        /// <summary>
        /// Инициализирует контроллер преподавателей.
        /// </summary>
        public TeacherController(
            TeacherService teacherService,
            ILogger<TeacherController> logger)
        {
            _teacherService = teacherService;
            _logger = logger;
        }

        /// <summary>
        /// Получает список всех преподавателей.
        /// </summary>
        /// <returns>Список преподавателей.</returns>
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var teachers = await _teacherService.GetAllAsync();
                return Ok(teachers);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Ошибка при получении списка преподавателей.");

                return StatusCode(
                    StatusCodes.Status500InternalServerError,
                    new { message = "Не удалось получить список преподавателей." });
            }
        }

        /// <summary>
        /// Получает преподавателя по локальному идентификатору.
        /// </summary>
        /// <param name="id">Локальный идентификатор преподавателя.</param>
        /// <returns>Данные преподавателя.</returns>
        [HttpGet("{id:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var teacher = await _teacherService.GetByIdAsync(id);

                if (teacher == null)
                {
                    return NotFound(new
                    {
                        message = $"Преподаватель с ID {id} не найден."
                    });
                }

                return Ok(teacher);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Ошибка при получении преподавателя с ID {Id}.", id);

                return StatusCode(
                    StatusCodes.Status500InternalServerError,
                    new { message = "Не удалось получить преподавателя." });
            }
        }

        /// <summary>
        /// Запускает синхронизацию преподавателей с внешней системой.
        /// </summary>
        /// <returns>Количество добавленных, обновлённых и пропущенных записей.</returns>
        [HttpPost("synchronize")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status502BadGateway)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Synchronize()
        {
            try
            {
                var result = await _teacherService.SynchronizeAsync();

                return Ok(new
                {
                    message = "Синхронизация преподавателей успешно завершена.",
                    added = result.Added,
                    updated = result.Updated,
                    skipped = result.Skipped
                });
            }
            catch (HttpRequestException ex)
            {
                _logger.LogError(ex,
                    "Ошибка при обращении к внешнему API сотрудников.");

                return StatusCode(
                    StatusCodes.Status502BadGateway,
                    new { message = "Не удалось получить данные из внешней системы." });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Ошибка при синхронизации преподавателей.");

                return StatusCode(
                    StatusCodes.Status500InternalServerError,
                    new { message = "Не удалось выполнить синхронизацию преподавателей." });
            }
        }
    }
}
