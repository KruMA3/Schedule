
using Microsoft.AspNetCore.Mvc;
using RestAPI.Services;
using Share.Models;

namespace RestAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DisciplinesController : ControllerBase
    {
        private readonly DisciplinesService _service;

        public DisciplinesController(DisciplinesService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Disciplines>>> GetAll()
        {
            var disciplines = await _service.GetAllAsync();

            return Ok(disciplines);
        }
    }
}
