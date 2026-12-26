using ScheduleGenerator.Calendar;
using ScheduleGenerator.Models.Internal;

namespace ScheduleGenerator.Preparation;

/// <summary>
/// Распределяет задания на проведение занятий
/// по учебным неделям семестра.
/// </summary>
public sealed class LessonWeekDistributionService
{
    /// <summary>
    /// Распределяет задания между учебными неделями
    /// циклическим способом.
    /// </summary>
    /// <param name="tasks">Список заданий на проведение занятий.</param>
    /// <param name="calendar">Учебный календарь семестра.</param>
    /// <returns>Список заданий с назначенными учебными неделями.</returns>
    public IReadOnlyList<WeeklyLessonTask> Distribute(
        IReadOnlyList<LessonTask> tasks,
        StudyCalendar calendar)
    {
        ArgumentNullException.ThrowIfNull(tasks);
        ArgumentNullException.ThrowIfNull(calendar);

        if (calendar.Weeks.Count == 0)
        {
            throw new ArgumentException(
                "Учебный календарь не содержит недель.",
                nameof(calendar));
        }

        var result = new List<WeeklyLessonTask>();

        for (int i = 0; i < tasks.Count; i++)
        {
            ArgumentNullException.ThrowIfNull(tasks[i]);

            int weekIndex = i % calendar.Weeks.Count;

            result.Add(new WeeklyLessonTask
            {
                Task = tasks[i],
                WeekNumber = calendar.Weeks[weekIndex].Number
            });
        }

        return result.AsReadOnly();
    }
}