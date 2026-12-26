using System.ComponentModel.DataAnnotations;

namespace RestAPI.Models.Generation
{
    /// <summary>
    /// Временной интервал, передаваемый API для генерации расписания.
    /// </summary>
    public sealed class TimeSlotDto
    {
        [Range(1, int.MaxValue)]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string SectorName { get; set; } = string.Empty;

        [Range(1, int.MaxValue)]
        public int NumberPair { get; set; }

        public TimeOnly StartTime { get; set; }

        public TimeOnly EndTime { get; set; }
    }
}
