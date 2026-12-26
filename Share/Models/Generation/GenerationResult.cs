using System.Text.Json.Serialization;

namespace WPF.Models.Generation
{
    /// <summary>
    /// Результат генерации расписания.
    /// Соответствует ответу POST /api/ScheduleGeneration/generate.
    /// </summary>
    public class GenerationResult
    {
        [JsonPropertyName("status")]
        public string Status { get; set; } = "Failed"; 

        [JsonPropertyName("lessons")]
        public List<GeneratedLesson> Lessons { get; set; } = new();

        [JsonPropertyName("unplacedTasks")]
        public List<UnplacedTask> UnplacedTasks { get; set; } = new();

        [JsonPropertyName("conflicts")]
        public List<GenerationConflict> Conflicts { get; set; } = new();
    }

    public class GeneratedLesson
    {
        [JsonPropertyName("groupId")] public int GroupId { get; set; }
        [JsonPropertyName("teacherId")] public int TeacherId { get; set; }
        [JsonPropertyName("disciplineId")] public int DisciplineId { get; set; }
        [JsonPropertyName("roomId")] public int RoomId { get; set; }
        [JsonPropertyName("date")] public DateOnly Date { get; set; }
        [JsonPropertyName("timeSlotId")] public int TimeSlotId { get; set; }
        [JsonPropertyName("type")] public string Type { get; set; } = "Practice";           
        [JsonPropertyName("groupPart")] public string GroupPart { get; set; } = "WholeGroup"; 
    }

    public class UnplacedTask
    {
        [JsonPropertyName("weeklyTaskId")] public int WeeklyTaskId { get; set; }
        [JsonPropertyName("weekNumber")] public int WeekNumber { get; set; }
        [JsonPropertyName("groupId")] public int GroupId { get; set; }
        [JsonPropertyName("teacherId")] public int TeacherId { get; set; }
        [JsonPropertyName("disciplineId")] public int DisciplineId { get; set; }
        [JsonPropertyName("type")] public string Type { get; set; } = "";
        [JsonPropertyName("groupPart")] public string GroupPart { get; set; } = "";
        [JsonPropertyName("durationAcademicHours")] public int DurationAcademicHours { get; set; }
    }

    public class GenerationConflict
    {
        [JsonPropertyName("code")] public string Code { get; set; } = "";
        [JsonPropertyName("message")] public string Message { get; set; } = "";
    }
}