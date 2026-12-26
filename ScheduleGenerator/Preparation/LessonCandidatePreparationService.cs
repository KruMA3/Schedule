using ScheduleGenerator.Calendar;
using ScheduleGenerator.Models.Internal;

namespace ScheduleGenerator.Preparation;

/// <summary>
/// Формирует возможные варианты размещения заданий на учебные даты и временные интервалы.
/// </summary>
public sealed class LessonCandidatePreparationService
{
    private readonly StudyCalendarService _calendarService;

    public LessonCandidatePreparationService(
        StudyCalendarService calendarService)
    {
        ArgumentNullException.ThrowIfNull(calendarService);
        _calendarService = calendarService;
    }

    /// <summary>
    /// Формирует варианты размещения каждого задания/ на все учебные даты назначенной недели и все доступные временные интервалы.
    /// </summary>
    public IReadOnlyList<LessonCandidate> Prepare(
        IReadOnlyList<WeeklyLessonTask> weeklyTasks,
        StudyCalendar calendar,
        IReadOnlyList<TimeSlot> timeSlots)
    {
        ArgumentNullException.ThrowIfNull(weeklyTasks);
        ArgumentNullException.ThrowIfNull(calendar);
        ArgumentNullException.ThrowIfNull(timeSlots);

        var result = new List<LessonCandidate>();

        foreach (var weeklyTask in weeklyTasks)
        {
            ArgumentNullException.ThrowIfNull(weeklyTask);

            var week = calendar.Weeks.FirstOrDefault(
                x => x.Number == weeklyTask.WeekNumber);

            if (week is null)
            {
                throw new ArgumentException(
                    $"Учебная неделя с номером {weeklyTask.WeekNumber} не найдена.",
                    nameof(weeklyTasks));
            }

            var studyDates = _calendarService.GetStudyDates(week);

            foreach (var date in studyDates)
            {
                foreach (var timeSlot in timeSlots)
                {
                    ArgumentNullException.ThrowIfNull(timeSlot);

                    int requiredDurationMinutes =
                        weeklyTask.Task.DurationAcademicHours * 45;

                    if (timeSlot.DurationMinutes < requiredDurationMinutes)
                        continue;

                    result.Add(new LessonCandidate
                    {
                        WeeklyTask = weeklyTask,
                        Date = date,
                        TimeSlot = timeSlot
                    });
                }
            }
        }

        return result.AsReadOnly();
    }
}
