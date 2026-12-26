using System.ComponentModel.DataAnnotations;

namespace RestAPI.Models.Generation
{
    /// <summary>
    /// HTTP-запрос на генерацию расписания на семестр.
    /// </summary>
    public sealed class GenerateScheduleRequestDto
    {
        [Range(1, int.MaxValue)]
        public int AcademicTermNumber { get; set; }

        public DateOnly SemesterStart { get; set; }

        public DateOnly SemesterEnd { get; set; }

        [Required]
        [MinLength(1, ErrorMessage = "Необходимо передать хотя бы один временной интервал.")]
        public List<TimeSlotDto> TimeSlots { get; set; } = new();
    }
}
