
using ScheduleGenerator.Calendar;
using ScheduleGenerator.Models;
using ScheduleGenerator.Models.Internal;
using ScheduleGenerator.Preparation;

namespace ScheduleGenerator.Tests.Preparation;

/// <summary>
/// Содержит тесты для проверки распределения заданий по учебным неделям.
/// </summary>
public sealed class LessonWeekDistributionServiceTests
{
    private readonly LessonWeekDistributionService _service = new();
    private readonly StudyCalendarService _calendarService = new();

    #region Distribute — распределение заданий по неделям

    [Fact]
    public void Distribute_TasksAreDistributedCyclically()
    {
        var calendar = CreateCalendar();
        var tasks = Enumerable.Range(1, 7)
            .Select(CreateTask)
            .ToArray();

        var result = _service.Distribute(tasks, calendar);

        Assert.Equal(7, result.Count);
        Assert.Equal(
            new[] { 1, 2, 3, 1, 2, 3, 1 },
            result.Select(item => item.WeekNumber));
    }

    [Fact]
    public void Distribute_TasksArePreservedInOriginalOrder()
    {
        var calendar = CreateCalendar();
        var tasks = Enumerable.Range(1, 4)
            .Select(CreateTask)
            .ToArray();

        var result = _service.Distribute(tasks, calendar);

        for (int i = 0; i < tasks.Length; i++)
        {
            Assert.Same(tasks[i], result[i].Task);
        }
    }

    [Fact]
    public void Distribute_TasksAreEmpty_ReturnsEmptyList()
    {
        var calendar = CreateCalendar();

        var result = _service.Distribute(
            Array.Empty<LessonTask>(),
            calendar);

        Assert.Empty(result);
    }

    #endregion

    #region Distribute — обработка некорректных данных

    [Fact]
    public void Distribute_TasksAreNull_ThrowsArgumentNullException()
    {
        var calendar = CreateCalendar();

        Assert.Throws<ArgumentNullException>(() =>
            _service.Distribute(null!, calendar));
    }

    [Fact]
    public void Distribute_CalendarIsNull_ThrowsArgumentNullException()
    {
        var tasks = new[] { CreateTask(1) };

        Assert.Throws<ArgumentNullException>(() =>
            _service.Distribute(tasks, null!));
    }

    [Fact]
    public void Distribute_TaskContainsNull_ThrowsArgumentNullException()
    {
        var calendar = CreateCalendar();
        var tasks = new LessonTask[] { null! };

        Assert.Throws<ArgumentNullException>(() =>
            _service.Distribute(tasks, calendar));
    }

    #endregion

    #region Вспомогательные методы

    private StudyCalendar CreateCalendar()
    {
        return _calendarService.Build(
            new DateOnly(2026, 9, 7),
            new DateOnly(2026, 9, 27));
    }

    private static LessonTask CreateTask(int id)
    {
        return new LessonTask
        {
            TeacherId = id,
            GroupId = 1,
            DisciplineId = 1,
            Type = LessonType.Practice,
            DurationAcademicHours = 2
        };
    }

    #endregion
}
