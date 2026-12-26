using System.Text.Json.Serialization;

namespace WPF.Models.Generation
{
    /// <summary>
    /// DTO запроса на генерацию расписания.
    /// Соответствует телу POST /api/ScheduleGeneration/generate.
    /// </summary>
    public class GenerateScheduleRequestDto
    {
        [JsonPropertyName("academicTermNumber")]
        public int AcademicTermNumber { get; set; }

        [JsonPropertyName("semesterStart")]
        public DateOnly SemesterStart { get; set; }

        [JsonPropertyName("semesterEnd")]
        public DateOnly SemesterEnd { get; set; }

        [JsonPropertyName("timeSlots")]
        public List<TimeSlotDto> TimeSlots { get; set; } = new();
    }

    public class TimeSlotDto
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("name")]
        public string Name { get; set; } = "";

        [JsonPropertyName("sectorName")]
        public string SectorName { get; set; } = "";

        [JsonPropertyName("numberPair")]
        public int NumberPair { get; set; }

        [JsonPropertyName("startTime")]
        public TimeOnly StartTime { get; set; }

        [JsonPropertyName("endTime")]
        public TimeOnly EndTime { get; set; }
    }
}