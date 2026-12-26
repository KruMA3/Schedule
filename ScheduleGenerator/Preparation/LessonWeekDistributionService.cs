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

        var result = new WeeklyLessonTask[tasks.Count];

        for (int i = 0; i < tasks.Count; i++)
        {
            ArgumentNullException.ThrowIfNull(tasks[i]);
        }

        var taskGroups = tasks
            .Select((task, index) => new { Task = task, Index = index })
            .GroupBy(x => new
            {
                x.Task.GroupId,
                x.Task.DisciplineId
            });

        foreach (var group in taskGroups)
        {
            var groupTasks = group.ToList();
            int taskCount = groupTasks.Count;

            for (int i = 0; i < taskCount; i++)
            {
                int weekIndex;

                if (taskCount == 1)
                {
                    weekIndex = (calendar.Weeks.Count - 1) / 2;
                }
                else
                {
                    double position = (double)i *
                        (calendar.Weeks.Count - 1) /
                        (taskCount - 1);

                    weekIndex = (int)Math.Round(
                        position,
                        MidpointRounding.AwayFromZero);
                }

                var item = groupTasks[i];

                result[item.Index] = new WeeklyLessonTask
                {
                    Id = item.Index + 1,
                    Task = item.Task,
                    WeekNumber = calendar.Weeks[weekIndex].Number
                };
            }
        }

        return Array.AsReadOnly(result);
    }

}
