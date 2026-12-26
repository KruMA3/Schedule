
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RestAPI.Services;
using Share.Models;

namespace RestAPI.Controllers
{
    /// <summary>
    /// Контроллер для работы с назначениями преподавателей на дисциплины и группы.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class TeacherSubjectsController : ControllerBase
    {
        private readonly TeacherSubjectsService _service;

        public TeacherSubjectsController(TeacherSubjectsService service)
        {
            _service = service;
        }

        /// <summary>
        /// Получает список всех назначений.
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<List<TeacherSubjects>>> GetAll()
        {
            try
            {
                var result = await _service.GetAllAsync();
                return Ok(result);
            }
            catch (Exception)
            {
                return StatusCode(500, "Ошибка при получении назначений преподавателей.");
            }
        }

        /// <summary>
        /// Получает назначение по идентификатору.
        /// </summary>
        [HttpGet("{id}")]
        public async Task<ActionResult<TeacherSubjects>> GetById(int id)
        {
            try
            {
                var result = await _service.GetByIdAsync(id);

                if (result == null)
                    return NotFound("Назначение не найдено.");

                return Ok(result);
            }
            catch (Exception)
            {
                return StatusCode(500, "Ошибка при получении назначения.");
            }
        }

        /// <summary>
        /// Получает все назначения конкретного преподавателя.
        /// </summary>
        [HttpGet("teacher/{teacherId}")]
        public async Task<ActionResult<List<TeacherSubjects>>> GetByTeacherId(int teacherId)
        {
            try
            {
                var result = await _service.GetByTeacherIdAsync(teacherId);
                return Ok(result);
            }
            catch (Exception)
            {
                return StatusCode(500, "Ошибка при получении назначений преподавателя.");
            }
        }

        /// <summary>
        /// Создаёт новое назначение преподавателя на дисциплину и группу.
        /// </summary>
        [HttpPost]
        public async Task<ActionResult<TeacherSubjects>> Create(TeacherSubjects model)
        {
            try
            {
                if (!await _service.ReferencesExistAsync(model))
                    return BadRequest("Преподаватель, дисциплина или группа не найдены.");

                var result = await _service.CreateAsync(model);

                return CreatedAtAction(
                    nameof(GetById),
                    new { id = result.Id },
                    result);
            }
            catch (DbUpdateException)
            {
                return Conflict("Не удалось создать назначение. Проверьте связанные данные.");
            }
            catch (Exception)
            {
                return StatusCode(500, "Ошибка при создании назначения.");
            }
        }

        /// <summary>
        /// Обновляет назначение.
        /// </summary>
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, TeacherSubjects model)
        {
            if (id != model.Id)
                return BadRequest("ID в адресе запроса не совпадает с ID модели.");

            try
            {
                if (!await _service.ReferencesExistAsync(model))
                    return BadRequest("Преподаватель, дисциплина или группа не найдены.");

                var result = await _service.UpdateAsync(id, model);

                if (!result)
                    return NotFound("Назначение не найдено.");

                return NoContent();
            }
            catch (DbUpdateException)
            {
                return Conflict("Не удалось обновить назначение. Проверьте связанные данные.");
            }
            catch (Exception)
            {
                return StatusCode(500, "Ошибка при обновлении назначения.");
            }
        }

        /// <summary>
        /// Удаляет назначение.
        /// </summary>
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var result = await _service.DeleteAsync(id);

                if (!result)
                    return NotFound("Назначение не найдено.");

                return NoContent();
            }
            catch (DbUpdateException)
            {
                return Conflict("Невозможно удалить назначение: оно используется в расписании или заменах.");
            }
            catch (Exception)
            {
                return StatusCode(500, "Ошибка при удалении назначения.");
            }
        }
    }
}
