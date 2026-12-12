<<<<<<< Updated upstream
﻿using Microsoft.AspNetCore.Mvc;
using RestAPI.Services;
using Share.Models;
=======
﻿using RestAPI.Services;
>>>>>>> Stashed changes

namespace RestAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class DisciplinesController : ControllerBase
    {
        private readonly DisciplinesService _service;
        public DisciplinesController(DisciplinesService service) => _service = service;

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Disciplines>>> GetAll()
            => Ok(await _service.GetAllAsync());

        [HttpGet("{id:int}")]
        public async Task<ActionResult<Disciplines>> GetById(int id)
        {
            var item = await _service.GetByIdAsync(id);
            return item == null ? NotFound(new { message = $"Дисциплина {id} не найдена" }) : Ok(item);
        }

        [HttpPost]
        public async Task<ActionResult<Disciplines>> Create([FromBody] Disciplines model)
        {
            var created = await _service.CreateAsync(model);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] Disciplines model)
        {
            var ok = await _service.UpdateAsync(id, model);
            return ok ? NoContent() : NotFound(new { message = $"Дисциплина {id} не найдена" });
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var ok = await _service.DeleteAsync(id);
            return ok ? NoContent() : NotFound(new { message = $"Дисциплина {id} не найдена" });
        }
    }
}