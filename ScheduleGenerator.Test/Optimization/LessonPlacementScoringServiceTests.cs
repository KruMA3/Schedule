
using ScheduleGenerator.Models;
using ScheduleGenerator.Models.Input;
using ScheduleGenerator.Models.Internal;
using ScheduleGenerator.Models.Output;
using ScheduleGenerator.Optimization;

namespace ScheduleGenerator.Test.Optimization;

/// <summary>
/// Содержит тесты для проверки оценки качества
/// возможных вариантов размещения занятий.
/// </summary>
public sealed class LessonPlacementScoringServiceTests
{
    private readonly LessonPlacementScoringService _scoringService = new();

    #region Проверка базовой оценки

    [Fact]
    public void CalculateScore_NoScheduledLessons_FirstPair_ReturnsZero()
    {
        var candidate = CreateCandidate(numberPair: 1);

        var scheduledLessons = new List<GeneratedLesson>();
        var timeSlots = CreateTimeSlots();

        int score = _scoringService.CalculateScore(
            candidate,
            scheduledLessons,
            timeSlots);

        Assert.Equal(0, score);
    }

    #endregion

    #region Проверка штрафа за поздние пары

    [Fact]
    public void CalculateScore_LastPair_AddsLatePairPenalty()
    {
        var candidate = CreateCandidate(numberPair: 5);

        var scheduledLessons = new List<GeneratedLesson>();
        var timeSlots = CreateTimeSlots();

        int score = _scoringService.CalculateScore(
            candidate,
            scheduledLessons,
            timeSlots);

        Assert.Equal(2, score);
    }

    #endregion

    #region Проверка равномерности дневной нагрузки

    [Fact]
    public void CalculateScore_AlreadyOccupiedDay_AddsDailyLoadPenalty()
    {
        var candidate = CreateCandidate(numberPair: 3);

        var scheduledLessons = new List<GeneratedLesson>
        {
            CreateGeneratedLesson(numberPair: 1)
        };

        var timeSlots = CreateTimeSlots();

        int score = _scoringService.CalculateScore(
            candidate,
            scheduledLessons,
            timeSlots);

        Assert.Equal(9, score);
    }

    #endregion

    #region Проверка окон между занятиями

    [Fact]
    public void CalculateScore_PlacingLessonIntoGap_ReducesScore()
    {
        var scheduledLessons = new List<GeneratedLesson>
        {
            CreateGeneratedLesson(numberPair: 1),
            CreateGeneratedLesson(numberPair: 3)
        };

        var timeSlots = CreateTimeSlots();

        var candidateInGap = CreateCandidate(numberPair: 2);
        var candidateAfterLessons = CreateCandidate(numberPair: 4);

        int gapScore = _scoringService.CalculateScore(
            candidateInGap,
            scheduledLessons,
            timeSlots);

        int afterLessonsScore = _scoringService.CalculateScore(
            candidateAfterLessons,
            scheduledLessons,
            timeSlots);

        Assert.Equal(3, gapScore);
        Assert.Equal(8, afterLessonsScore);
        Assert.True(gapScore < afterLessonsScore);
    }

    #endregion

    #region Проверка занятий разных подгрупп

    [Fact]
    public void CalculateScore_SameOccupiedPair_DoesNotIncreaseDailyLoad()
    {
        var candidate = CreateCandidate(
            numberPair: 1,
            groupPart: GroupPart.SecondSubgroup);

        var scheduledLessons = new List<GeneratedLesson>
        {
            CreateGeneratedLesson(
                numberPair: 1,
                groupPart: GroupPart.FirstSubgroup)
        };

        var timeSlots = CreateTimeSlots();

        int score = _scoringService.CalculateScore(
            candidate,
            scheduledLessons,
            timeSlots);

        Assert.Equal(0, score);
    }

    #endregion

    #region Проверка обработки некорректных аргументов

    [Fact]
    public void CalculateScore_NullCandidate_ThrowsArgumentNullException()
    {
        var scheduledLessons = new List<GeneratedLesson>();
        var timeSlots = CreateTimeSlots();

        Assert.Throws<ArgumentNullException>(() =>
            _scoringService.CalculateScore(
                null!,
                scheduledLessons,
                timeSlots));
    }

    [Fact]
    public void CalculateScore_NullScheduledLessons_ThrowsArgumentNullException()
    {
        var candidate = CreateCandidate(numberPair: 1);
        var timeSlots = CreateTimeSlots();

        Assert.Throws<ArgumentNullException>(() =>
            _scoringService.CalculateScore(
                candidate,
                null!,
                timeSlots));
    }

    [Fact]
    public void CalculateScore_NullTimeSlots_ThrowsArgumentNullException()
    {
        var candidate = CreateCandidate(numberPair: 1);
        var scheduledLessons = new List<GeneratedLesson>();

        Assert.Throws<ArgumentNullException>(() =>
            _scoringService.CalculateScore(
                candidate,
                scheduledLessons,
                null!));
    }

    [Fact]
    public void CalculateScore_EmptyTimeSlots_ThrowsArgumentException()
    {
        var candidate = CreateCandidate(numberPair: 1);

        var scheduledLessons = new List<GeneratedLesson>();
        var timeSlots = Array.Empty<TimeSlot>();

        Assert.Throws<ArgumentException>(() =>
            _scoringService.CalculateScore(
                candidate,
                scheduledLessons,
                timeSlots));
    }

    #endregion

    #region Вспомогательные методы

    /// <summary>
    /// Создаёт тестовый вариант размещения занятия
    /// на указанной паре.
    /// </summary>
    private static LessonRoomCandidate CreateCandidate(
        int numberPair,
        GroupPart groupPart = GroupPart.WholeGroup)
    {
        var timeSlot = CreateTimeSlots()
            .Single(slot => slot.NumberPair == numberPair);

        var task = new LessonTask
        {
            GroupId = 1,
            TeacherId = 1,
            DisciplineId = 1,
            Type = LessonType.Practice,
            GroupPart = groupPart,
            DurationAcademicHours = 2
        };

        var weeklyTask = new WeeklyLessonTask
        {
            Id = 1,
            Task = task,
            WeekNumber = 1
        };

        var lessonCandidate = new LessonCandidate
        {
            WeeklyTask = weeklyTask,
            Date = new DateOnly(2026, 9, 1),
            TimeSlot = timeSlot
        };

        return new LessonRoomCandidate
        {
            Candidate = lessonCandidate,
            Room = CreateRoom()
        };
    }

    /// <summary>
    /// Создаёт тестовое занятие, уже размещённое в расписании.
    /// </summary>
    private static GeneratedLesson CreateGeneratedLesson(
        int numberPair,
        GroupPart groupPart = GroupPart.WholeGroup)
    {
        return new GeneratedLesson
        {
            GroupId = 1,
            TeacherId = 1,
            DisciplineId = 1,
            RoomId = 1,
            Date = new DateOnly(2026, 9, 1),
            TimeSlotId = numberPair,
            Type = LessonType.Practice,
            GroupPart = groupPart
        };
    }

    /// <summary>
    /// Создаёт тестовую аудиторию.
    /// </summary>
    private static RoomInput CreateRoom()
    {
        return new RoomInput
        {
            Id = 1,
            Number = "101",
            Capacity = 30,
            RoomTypeId = 2
        };
    }

    /// <summary>
    /// Создаёт список из пяти тестовых временных интервалов.
    /// </summary>
    private static List<TimeSlot> CreateTimeSlots()
    {
        return Enumerable.Range(1, 5)
            .Select(number => new TimeSlot
            {
                Id = number,
                Name = $"{number}-я пара",
                SectorName = "Основной сектор",
                NumberPair = number,
                StartTime = new TimeOnly(8, 30)
                    .AddMinutes((number - 1) * 100),
                EndTime = new TimeOnly(10, 0)
                    .AddMinutes((number - 1) * 100)
            })
            .ToList();
    }

    #endregion
}
