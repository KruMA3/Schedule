using Microsoft.AspNetCore.Mvc;
using RestAPI.Models.Generation;
using RestAPI.Services.Generation;
using ScheduleGenerator;
using ScheduleGenerator.Models.Input;
using ScheduleGenerator.Models.Output;
using Serilog;

namespace RestAPI.Controllers
{
    /// <summary>
    /// Контроллер генерации учебного расписания.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public sealed class ScheduleGenerationController : ControllerBase
    {
        private readonly GenerationRequestFactory _requestFactory;
        private readonly ScheduleGeneratorService _generatorService;
        private readonly ScheduleConfirmationService _confirmationService;

        public ScheduleGenerationController(
             GenerationRequestFactory requestFactory,
             ScheduleGeneratorService generatorService,
             ScheduleConfirmationService confirmationService)
        {
            ArgumentNullException.ThrowIfNull(requestFactory);
            ArgumentNullException.ThrowIfNull(generatorService);
            ArgumentNullException.ThrowIfNull(confirmationService);

            _requestFactory = requestFactory;
            _generatorService = generatorService;
            _confirmationService = confirmationService;
        }

        /// <summary>
        /// Запускает генерацию расписания на семестр.
        /// </summary>
        [HttpPost("generate")]
        [ProducesResponseType(typeof(GenerationResult), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<GenerationResult>> Generate(
            [FromBody] GenerateScheduleRequestDto request,
            CancellationToken cancellationToken)
        {
            try
            {
                Log.Information("Генерация: загрузка исходных данных из БД.");

                var timeSlots = request.TimeSlots
                    .Select(slot => new TimeSlotInput
                    {
                        Id = slot.Id,
                        Name = slot.Name,
                        SectorName = slot.SectorName,
                        NumberPair = slot.NumberPair,
                        StartTime = slot.StartTime,
                        EndTime = slot.EndTime
                    })
                    .ToList();

                var generationRequest = await _requestFactory.CreateAsync(
                    request.AcademicTermNumber,
                    request.SemesterStart,
                    request.SemesterEnd,
                    timeSlots,
                    cancellationToken);

                Log.Information("Генерация: исходные данные загружены.");

                Log.Information("Генерация: запуск алгоритма.");

                var result = _generatorService.Generate(generationRequest);

                Log.Information(
                    "Генерация: алгоритм завершил работу. Статус: {Status}, занятий: {LessonsCount}, неразмещённых: {UnplacedCount}",
                    result.Status,
                    result.Lessons.Count,
                    result.UnplacedTasks.Count);

                return Ok(result);
            }
            catch (ArgumentException ex)
            {
                Log.Warning(ex, "Генерация расписания отклонена из-за некорректных данных.");

                return BadRequest(new
                {
                    message = ex.Message
                });
            }
        }

        /// <summary>
        /// Проверяет занятия перед подтверждением расписания.
        /// </summary>
        [HttpPost("validate")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Validate(
            [FromBody] ConfirmScheduleRequestDto request,
            CancellationToken cancellationToken)
        {
            Log.Information(
                "Проверка расписания: получено занятий — {LessonsCount}.",
                request.Lessons.Count);

            var errors = await _confirmationService.ValidateAsync(
                request,
                cancellationToken);

            if (errors.Count > 0)
            {
                Log.Warning(
                    "Проверка расписания завершилась с ошибками. Количество ошибок: {ErrorsCount}.",
                    errors.Count);

                return BadRequest(new
                {
                    success = false,
                    message = "Расписание не прошло проверку.",
                    errors
                });
            }

            Log.Information("Проверка расписания успешно завершена.");

            return Ok(new
            {
                success = true,
                message = "Расписание прошло проверку.",
                errors
            });
        }

        /// <summary>
        /// Проверяет и сохраняет подтверждённое расписание.
        /// </summary>
        [HttpPost("confirm")]
        [ProducesResponseType(typeof(ConfirmScheduleResponseDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ConfirmScheduleResponseDto), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Confirm(
            [FromBody] ConfirmScheduleRequestDto request,
            CancellationToken cancellationToken)
        {
            try
            {
                var result = await _confirmationService.SaveAsync(
                    request,
                    cancellationToken);

                if (!result.Success)
                    return BadRequest(result);

                return Ok(result);
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Ошибка при сохранении подтверждённого расписания.");

                return StatusCode(
                    StatusCodes.Status500InternalServerError,
                    new ConfirmScheduleResponseDto
                    {
                        Success = false,
                        Message = "Произошла ошибка при сохранении расписания.",
                        Errors = new List<string>
                        {
                    "Не удалось сохранить расписание. Подробности находятся в журнале API."
                        }
                    });
            }
        }
    }
}
