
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
    public void Distribute_TasksAreDistributedEvenlyAcrossSemester()
    {
        var calendar = CreateCalendar();

        var tasks = Enumerable.Range(1, 4)
            .Select(id => CreateTask(id))
            .ToArray();

        var result = _service.Distribute(tasks, calendar);

        Assert.Equal(4, result.Count);

        Assert.Equal(
            new[] { 1, 2, 2, 3 },
            result.Select(item => item.WeekNumber));
    }

    [Fact]
    public void Distribute_DifferentDisciplinesAreDistributedIndependently()
    {
        var calendar = CreateCalendar();

        var tasks = new[]
        {
            CreateTask(1, disciplineId: 1),
            CreateTask(2, disciplineId: 1),
            CreateTask(3, disciplineId: 2),
            CreateTask(4, disciplineId: 2),
            CreateTask(5, disciplineId: 2)
        };

        var result = _service.Distribute(tasks, calendar);

        Assert.Equal(
            new[] { 1, 3 },
            result
                .Where(item => item.Task.DisciplineId == 1)
                .Select(item => item.WeekNumber));

        Assert.Equal(
            new[] { 1, 2, 3 },
            result
                .Where(item => item.Task.DisciplineId == 2)
                .Select(item => item.WeekNumber));
    }

    [Fact]
    public void Distribute_DifferentGroupsAreDistributedIndependently()
    {
        var calendar = CreateCalendar();

        var tasks = new[]
        {
            CreateTask(1, groupId: 1),
            CreateTask(2, groupId: 1),
            CreateTask(3, groupId: 2),
            CreateTask(4, groupId: 2),
            CreateTask(5, groupId: 2)
        };

        var result = _service.Distribute(tasks, calendar);

        Assert.Equal(
            new[] { 1, 3 },
            result
                .Where(item => item.Task.GroupId == 1)
                .Select(item => item.WeekNumber));

        Assert.Equal(
            new[] { 1, 2, 3 },
            result
                .Where(item => item.Task.GroupId == 2)
                .Select(item => item.WeekNumber));
    }

    [Fact]
    public void Distribute_DifferentGroupsAndDisciplinesAreIndependent()
    {
        var calendar = CreateCalendar();

        var tasks = new[]
        {
            CreateTask(1, groupId: 1, disciplineId: 1),
            CreateTask(2, groupId: 1, disciplineId: 1),
            CreateTask(3, groupId: 1, disciplineId: 2),
            CreateTask(4, groupId: 1, disciplineId: 2),
            CreateTask(5, groupId: 1, disciplineId: 2),
            CreateTask(6, groupId: 2, disciplineId: 1)
        };

        var result = _service.Distribute(tasks, calendar);

        Assert.Equal(
            new[] { 1, 3 },
            result
                .Where(item =>
                    item.Task.GroupId == 1 &&
                    item.Task.DisciplineId == 1)
                .Select(item => item.WeekNumber));

        Assert.Equal(
            new[] { 1, 2, 3 },
            result
                .Where(item =>
                    item.Task.GroupId == 1 &&
                    item.Task.DisciplineId == 2)
                .Select(item => item.WeekNumber));

        Assert.Equal(
            new[] { 2 },
            result
                .Where(item =>
                    item.Task.GroupId == 2 &&
                    item.Task.DisciplineId == 1)
                .Select(item => item.WeekNumber));
    }

    [Fact]
    public void Distribute_LessonTypesAreDistributedTogether()
    {
        var calendar = CreateCalendar();

        var tasks = new[]
        {
            CreateTask(1, type: LessonType.Lecture),
            CreateTask(2, type: LessonType.Practice),
            CreateTask(3, type: LessonType.Course)
        };

        var result = _service.Distribute(tasks, calendar);

        Assert.Equal(
            new[] { 1, 2, 3 },
            result.Select(item => item.WeekNumber));
    }

    [Fact]
    public void Distribute_TasksArePreservedInOriginalOrder()
    {
        var calendar = CreateCalendar();

        var tasks = new[]
        {
            CreateTask(1, disciplineId: 1),
            CreateTask(2, disciplineId: 2),
            CreateTask(3, disciplineId: 1),
            CreateTask(4, disciplineId: 2)
        };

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

    [Fact]
    public void Distribute_SingleTask_IsPlacedInMiddleOfSemester()
    {
        var calendar = CreateCalendar();

        var tasks = new[] { CreateTask(1) };

        var result = _service.Distribute(tasks, calendar);

        Assert.Single(result);
        Assert.Equal(2, result[0].WeekNumber);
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

    private static LessonTask CreateTask(
        int id,
        int groupId = 1,
        int disciplineId = 1,
        LessonType type = LessonType.Practice)
    {
        return new LessonTask
        {
            TeacherId = id,
            GroupId = groupId,
            DisciplineId = disciplineId,
            Type = type,
            DurationAcademicHours = 2
        };
    }

    #endregion
}
