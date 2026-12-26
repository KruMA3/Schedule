
using ScheduleGenerator.Calendar;
using ScheduleGenerator.Models;
using ScheduleGenerator.Models.Internal;
using ScheduleGenerator.Preparation;

namespace ScheduleGenerator.Test.Preparation;

/// <summary>
/// Содержит тесты для проверки формирования вариантов размещения занятий.
/// </summary>
public sealed class LessonCandidatePreparationServiceTests
{
    private readonly StudyCalendarService _calendarService = new();
    private readonly LessonCandidatePreparationService _service;

    public LessonCandidatePreparationServiceTests()
    {
        _service = new LessonCandidatePreparationService(_calendarService);
    }

    #region Prepare — формирование кандидатов

    [Fact]
    public void Prepare_ValidInput_ReturnsCandidatesForAllStudyDatesAndSuitableTimeSlots()
    {
        var calendar = _calendarService.Build(
            new DateOnly(2026, 9, 7),
            new DateOnly(2026, 9, 13));

        var weeklyTasks = new List<WeeklyLessonTask>
        {
            CreateWeeklyTask(1)
        };

        var timeSlots = CreateTimeSlots();

        var result = _service.Prepare(weeklyTasks, calendar, timeSlots);

        // 6 учебных дней * 2 подходящих временных интервала.
        Assert.Equal(12, result.Count);
    }

    [Fact]
    public void Prepare_ValidInput_AssignsCorrectDatesAndTimeSlots()
    {
        var calendar = _calendarService.Build(
            new DateOnly(2026, 9, 7),
            new DateOnly(2026, 9, 13));

        var weeklyTasks = new List<WeeklyLessonTask>
        {
            CreateWeeklyTask(1)
        };

        var timeSlots = CreateTimeSlots();

        var result = _service.Prepare(weeklyTasks, calendar, timeSlots);

        Assert.All(result, candidate =>
        {
            Assert.Equal(1, candidate.WeeklyTask.WeekNumber);
            Assert.Contains(candidate.TimeSlot, timeSlots);
            Assert.NotEqual(DayOfWeek.Sunday, candidate.Date.DayOfWeek);
        });
    }

    [Fact]
    public void Prepare_ValidInput_ExcludesTimeSlotsWithInsufficientDuration()
    {
        var calendar = _calendarService.Build(
            new DateOnly(2026, 9, 7),
            new DateOnly(2026, 9, 13));

        var weeklyTasks = new List<WeeklyLessonTask>
        {
            CreateWeeklyTask(1)
        };

        var timeSlots = CreateTimeSlots();

        var result = _service.Prepare(weeklyTasks, calendar, timeSlots);

        Assert.DoesNotContain(
            result,
            candidate => candidate.TimeSlot.DurationMinutes < 90);
    }

    [Fact]
    public void Prepare_MultipleTasks_CreatesCandidatesForEachTask()
    {
        var calendar = _calendarService.Build(
            new DateOnly(2026, 9, 7),
            new DateOnly(2026, 9, 13));

        var weeklyTasks = new List<WeeklyLessonTask>
        {
            CreateWeeklyTask(1),
            CreateWeeklyTask(2),
            CreateWeeklyTask(3)
        };

        var timeSlots = CreateTimeSlots();

        var result = _service.Prepare(weeklyTasks, calendar, timeSlots);

        Assert.Equal(36, result.Count);
    }

    [Fact]
    public void Prepare_EmptyTimeSlots_ReturnsEmptyList()
    {
        var calendar = _calendarService.Build(
            new DateOnly(2026, 9, 7),
            new DateOnly(2026, 9, 13));

        var weeklyTasks = new List<WeeklyLessonTask>
        {
            CreateWeeklyTask(1)
        };

        var result = _service.Prepare(
            weeklyTasks,
            calendar,
            new List<TimeSlot>());

        Assert.Empty(result);
    }

    [Fact]
    public void Prepare_EmptyWeeklyTasks_ReturnsEmptyList()
    {
        var calendar = _calendarService.Build(
            new DateOnly(2026, 9, 7),
            new DateOnly(2026, 9, 13));

        var result = _service.Prepare(
            new List<WeeklyLessonTask>(),
            calendar,
            CreateTimeSlots());

        Assert.Empty(result);
    }

    #endregion

    #region Prepare — обработка некорректных данных

    [Fact]
    public void Prepare_WeeklyTasksIsNull_ThrowsArgumentNullException()
    {
        var calendar = _calendarService.Build(
            new DateOnly(2026, 9, 7),
            new DateOnly(2026, 9, 13));

        Assert.Throws<ArgumentNullException>(() =>
            _service.Prepare(null!, calendar, CreateTimeSlots()));
    }

    [Fact]
    public void Prepare_CalendarIsNull_ThrowsArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(() =>
            _service.Prepare(
                new List<WeeklyLessonTask>(),
                null!,
                CreateTimeSlots()));
    }

    [Fact]
    public void Prepare_TimeSlotsIsNull_ThrowsArgumentNullException()
    {
        var calendar = _calendarService.Build(
            new DateOnly(2026, 9, 7),
            new DateOnly(2026, 9, 13));

        Assert.Throws<ArgumentNullException>(() =>
            _service.Prepare(
                new List<WeeklyLessonTask>(),
                calendar,
                null!));
    }

    [Fact]
    public void Prepare_WeekDoesNotExist_ThrowsArgumentException()
    {
        var calendar = _calendarService.Build(
            new DateOnly(2026, 9, 7),
            new DateOnly(2026, 9, 13));

        var weeklyTasks = new List<WeeklyLessonTask>
        {
            CreateWeeklyTask(1, 2)
        };

        Assert.Throws<ArgumentException>(() =>
            _service.Prepare(weeklyTasks, calendar, CreateTimeSlots()));
    }

    #endregion

    #region Вспомогательные методы

    private static WeeklyLessonTask CreateWeeklyTask(
        int id,
        int weekNumber = 1)
    {
        return new WeeklyLessonTask
        {
            Id = id,
            Task = new LessonTask
            {
                TeacherId = 1,
                GroupId = 1,
                DisciplineId = 1,
                Type = LessonType.Practice,
                DurationAcademicHours = 2
            },
            WeekNumber = weekNumber
        };
    }

    private static List<TimeSlot> CreateTimeSlots()
    {
        return new List<TimeSlot>
        {
            new()
            {
                Id = 1,
                Name = "Первая пара",
                SectorName = "А",
                NumberPair = 1,
                StartTime = new TimeOnly(8, 30),
                EndTime = new TimeOnly(10, 0)
            },
            new()
            {
                Id = 2,
                Name = "Вторая пара",
                SectorName = "А",
                NumberPair = 2,
                StartTime = new TimeOnly(10, 10),
                EndTime = new TimeOnly(11, 40)
            },
            new()
            {
                Id = 3,
                Name = "Короткий интервал",
                SectorName = "А",
                NumberPair = 3,
                StartTime = new TimeOnly(12, 0),
                EndTime = new TimeOnly(13, 0)
            }
        };
    }

    #endregion
}
