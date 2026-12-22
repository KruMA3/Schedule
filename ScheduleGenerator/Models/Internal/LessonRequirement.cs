namespace ScheduleGenerator.Models.Internal;

public sealed class LessonRequirement
{
    public required int TeacherId { get; init; }
    public required int GroupId { get; init; }
    public required int DisciplineId { get; init; }

    public required LessonType Type { get; init; }
    public required int AcademicHours { get; init; }
}