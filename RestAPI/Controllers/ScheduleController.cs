
using Microsoft.AspNetCore.Mvc;
using RestAPI.Services;
using RestAPI.Services.Export;
using Share.Models;

namespace RestAPI.Controllers
{
    /// <summary>
    /// Контроллер для управления расписанием.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class ScheduleController : ControllerBase
    {
        private readonly ScheduleService _service;
        private readonly ILogger<ScheduleController> _logger;
        private readonly PdfExportService _pdfExportService;

        public ScheduleController(
            ScheduleService service,
            ILogger<ScheduleController> logger,
            PdfExportService pdfExportService)
        {
            _service = service;
            _logger = logger;
            _pdfExportService = pdfExportService;
        }

        /// <summary>
        /// Получает список всех занятий.
        /// </summary>
        /// <response code="200">Список занятий успешно получен.</response>
        /// <response code="500">Внутренняя ошибка сервера.</response>
        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<Schedule>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<IEnumerable<Schedule>>> GetAll()
        {
            try
            {
                return Ok(await _service.GetAllAsync());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при получении списка занятий");
                return StatusCode(500, "Внутренняя ошибка сервера");
            }
        }

        /// <summary>
        /// Получает занятие по идентификатору.
        /// </summary>
        /// <param name="id">Идентификатор занятия.</param>
        /// <response code="200">Занятие успешно найдено.</response>
        /// <response code="404">Занятие не найдено.</response>
        /// <response code="500">Внутренняя ошибка сервера.</response>
        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(Schedule), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<Schedule>> GetById(int id)
        {
            try
            {
                var item = await _service.GetByIdAsync(id);

                if (item == null)
                    return NotFound();

                return Ok(item);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при получении занятия с ID {Id}", id);
                return StatusCode(500, "Внутренняя ошибка сервера");
            }
        }

        /// <summary>
        /// Создаёт новое занятие.
        /// </summary>
        /// <param name="model">Данные нового занятия.</param>
        /// <response code="201">Занятие успешно создано.</response>
        /// <response code="400">Переданы некорректные данные.</response>
        /// <response code="500">Внутренняя ошибка сервера.</response>
        [HttpPost]
        [ProducesResponseType(typeof(Schedule), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<Schedule>> Create([FromBody] Schedule model)
        {
            try
            {
                var created = await _service.CreateAsync(model);

                return CreatedAtAction(
                    nameof(GetById),
                    new { id = created.Id },
                    created);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при создании занятия");
                return StatusCode(500, "Внутренняя ошибка сервера");
            }
        }

        /// <summary>
        /// Обновляет данные существующего занятия.
        /// </summary>
        /// <param name="id">Идентификатор занятия.</param>
        /// <param name="model">Новые данные занятия.</param>
        /// <response code="204">Данные успешно обновлены.</response>
        /// <response code="400">ID в маршруте не совпадает с ID модели.</response>
        /// <response code="404">Занятие не найдено.</response>
        /// <response code="500">Внутренняя ошибка сервера.</response>
        [HttpPut("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Update(int id, [FromBody] Schedule model)
        {
            if (id != model.Id)
                return BadRequest("ID в маршруте не совпадает с ID модели");

            try
            {
                var ok = await _service.UpdateAsync(id, model);

                if (!ok)
                    return NotFound();

                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при обновлении занятия с ID {Id}", id);
                return StatusCode(500, "Внутренняя ошибка сервера");
            }
        }

        /// <summary>
        /// Удаляет занятие.
        /// </summary>
        /// <param name="id">Идентификатор занятия.</param>
        /// <response code="204">Занятие успешно удалено.</response>
        /// <response code="404">Занятие не найдено.</response>
        /// <response code="500">Внутренняя ошибка сервера.</response>
        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var ok = await _service.DeleteAsync(id);

                if (!ok)
                    return NotFound();

                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при удалении занятия с ID {Id}", id);
                return StatusCode(500, "Внутренняя ошибка сервера");
            }
        }

        /// <summary>
        /// Получает краткую информацию о занятии по идентификатору.
        /// </summary>
        /// <param name="id">Идентификатор занятия.</param>
        /// <response code="200">Информация о занятии успешно получена.</response>
        /// <response code="404">Занятие не найдено.</response>
        /// <response code="500">Внутренняя ошибка сервера.</response>
        [HttpGet("{id:int}/info")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetInfoById(int id)
        {
            try
            {
                var item = await _service.GetInfoByIdAsync(id);

                return Ok(item);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при получении информации о занятии с ID {Id}", id);
                return StatusCode(500, "Внутренняя ошибка сервера");
            }
        }

        /// <summary>
        /// Формируем и скачиваем PDF-файл с расписанием .
        /// </summary>
        /// <param name="id">Идентификатор занятия.</param>
        /// <response code="200">Файл успешно сформирован.</response>
        /// <response code="500">Ошибка при формировании PDF-файла.</response>
        [HttpGet("export/pdf")]
        [ProducesResponseType(typeof(FileContentResult), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> ExportPdf()
        {
            try
            {
                var cells = await _service.GetAllForPdfAsync();

                var pdf = _pdfExportService.ExportSchedule(
                    "Расписание занятий",
                    cells);

                return File(
                    pdf,
                    "application/pdf",
                    "Расписание.pdf");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при формировании PDF-файла");
                return StatusCode(500, "Ошибка при формировании PDF-файла.");
            }
        }
    }
}
