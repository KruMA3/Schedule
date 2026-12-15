
using Microsoft.AspNetCore.Mvc;
using RestAPI.Services;
using Share.Models;

namespace RestAPI.Controllers
{
    /// <summary>
    /// Контроллер для работы с учебными группами.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class GroupController : ControllerBase
    {
        private readonly GroupService _service;
        private readonly ILogger<GroupController> _logger;

        public GroupController(
            GroupService groupService,
            ILogger<GroupController> logger)
        {
            _service = groupService;
            _logger = logger;
        }

        /// <summary>
        /// Получает список всех учебных групп.
        /// </summary>
        /// <response code="200">Список групп успешно получен.</response>
        /// <response code="500">Внутренняя ошибка сервера.</response>
        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<Group>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<IEnumerable<Group>>> GetAll()
        {
            try
            {
                var groups = await _service.GetAllAsync();
                return Ok(groups);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при получении списка учебных групп.");

                return StatusCode(500, new
                {
                    message = "Произошла ошибка на сервере."
                });
            }
        }

        /// <summary>
        /// Получает учебную группу по идентификатору.
        /// </summary>
        /// <param name="id">Идентификатор группы.</param>
        /// <response code="200">Группа успешно найдена.</response>
        /// <response code="404">Группа не найдена.</response>
        /// <response code="500">Внутренняя ошибка сервера.</response>
        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(Group), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<Group>> GetById(int id)
        {
            try
            {
                var group = await _service.GetByIdAsync(id);

                if (group == null)
                {
                    return NotFound(new
                    {
                        message = $"Группа с ID {id} не найдена."
                    });
                }

                return Ok(group);
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Ошибка при получении группы с ID {GroupId}.",
                    id);

                return StatusCode(500, new
                {
                    message = "Произошла ошибка на сервере."
                });
            }
        }

        /// <summary>
        /// Создаёт новую учебную группу.
        /// </summary>
        /// <param name="model">Данные новой группы.</param>
        /// <response code="201">Группа успешно создана.</response>
        /// <response code="400">Переданы некорректные данные.</response>
        /// <response code="500">Внутренняя ошибка сервера.</response>
        [HttpPost]
        [ProducesResponseType(typeof(Group), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Create([FromBody] Group model)
        {
            try
            {
                var group = await _service.CreateAsync(model);

                return CreatedAtAction(
                    nameof(GetById),
                    new { id = group.Id },
                    group);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при создании учебной группы.");

                return StatusCode(500, new
                {
                    message = "Не удалось создать учебную группу."
                });
            }
        }

        /// <summary>
        /// Обновляет данные существующей учебной группы.
        /// </summary>
        /// <param name="id">Идентификатор группы.</param>
        /// <param name="model">Новые данные группы.</param>
        /// <response code="204">Данные успешно обновлены.</response>
        /// <response code="400">Переданы некорректные данные или ID не совпадает с ID модели.</response>
        /// <response code="404">Группа не найдена.</response>
        /// <response code="500">Внутренняя ошибка сервера.</response>
        [HttpPut("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Update(int id, [FromBody] Group model)
        {
            try
            {
                if (id != model.Id)
                {
                    return BadRequest(new
                    {
                        message = "ID в адресе запроса не совпадает с ID учебной группы."
                    });
                }

                var updated = await _service.UpdateAsync(id, model);

                if (!updated)
                {
                    return NotFound(new
                    {
                        message = $"Группа с ID {id} не найдена."
                    });
                }

                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Ошибка при обновлении учебной группы с ID {GroupId}.",
                    id);

                return StatusCode(500, new
                {
                    message = "Не удалось обновить учебную группу."
                });
            }
        }

        /// <summary>
        /// Удаляет учебную группу.
        /// </summary>
        /// <param name="id">Идентификатор группы.</param>
        /// <response code="204">Группа успешно удалена.</response>
        /// <response code="404">Группа не найдена.</response>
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
                        message = $"Группа с ID {id} не найдена."
                    });
                }

                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Ошибка при удалении учебной группы с ID {GroupId}.",
                    id);

                return StatusCode(500, new
                {
                    message = "Не удалось удалить учебную группу."
                });
            }
        }
    }
}
