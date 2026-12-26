namespace ScheduleGenerator.Models.Internal;

/// <summary>
/// Представляет задание на проведение занятия,
/// распределённое по определённой учебной неделе.
/// </summary>
public sealed class WeeklyLessonTask
{
    /// <summary>
    /// Исходное задание на проведение занятия.
    /// </summary>
    public required LessonTask Task { get; init; }

    /// <summary>
    /// Номер учебной недели, к которой относится задание.
    /// </summary>
    public required int WeekNumber { get; init; }
}