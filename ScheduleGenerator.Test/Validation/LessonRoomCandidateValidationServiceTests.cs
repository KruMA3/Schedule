using ScheduleGenerator.Constraints;
using ScheduleGenerator.Models;
using ScheduleGenerator.Models.Input;
using ScheduleGenerator.Models.Internal;
using ScheduleGenerator.Models.Output;
using ScheduleGenerator.Validation;

namespace ScheduleGenerator.Test.Validation;

/// <summary>
/// Содержит тесты для проверки возможности размещения занятия в выбранной учебной аудитории.
/// </summary>
public sealed class LessonRoomCandidateValidationServiceTests
{
    private readonly LessonRoomCandidateValidationService _service =
        new(new HardConstraints());

    #region Проверка вместимости и типа аудитории

    [Fact]
    public void IsValid_CompatibleRoom_ReturnsTrue()
    {
        var candidate = CreateCandidate();
        var groups = new[] { CreateGroup() };

        var result = _service.IsValid(
            candidate,
            groups,
            Array.Empty<GeneratedLesson>(),
            new[] { CreateTimeSlot() });

        Assert.True(result);
    }

    [Fact]
    public void IsValid_InsufficientRoomCapacity_ReturnsFalse()
    {
        var candidate = CreateCandidate();
        var groups = new[] { CreateGroup(studentCount: 40) };

        var result = _service.IsValid(
            candidate,
            groups,
            Array.Empty<GeneratedLesson>(),
            new[] { CreateTimeSlot() });

        Assert.False(result);
    }

    [Fact]
    public void IsValid_IncompatibleRoomType_ReturnsFalse()
    {
        var candidate = CreateCandidate(
            room: CreateRoom(roomTypeId: 1));

        var groups = new[] { CreateGroup() };

        var result = _service.IsValid(
            candidate,
            groups,
            Array.Empty<GeneratedLesson>(),
            new[] { CreateTimeSlot() });

        Assert.False(result);
    }

    [Fact]
    public void IsValid_GroupNotFound_ReturnsFalse()
    {
        var candidate = CreateCandidate();

        var result = _service.IsValid(
            candidate,
            Array.Empty<GroupInput>(),
            Array.Empty<GeneratedLesson>(),
            new[] { CreateTimeSlot() });

        Assert.False(result);
    }

    #endregion

    #region Проверка занятости аудитории

    [Fact]
    public void IsValid_RoomOccupiedAtOverlappingTime_ReturnsFalse()
    {
        var candidate = CreateCandidate();

        var scheduledLesson = CreateScheduledLesson(
            roomId: 1,
            timeSlotId: 2);

        var timeSlots = new[]
        {
            CreateTimeSlot(
                id: 1,
                startTime: new TimeOnly(8, 30),
                endTime: new TimeOnly(10, 0)),

            CreateTimeSlot(
                id: 2,
                startTime: new TimeOnly(9, 30),
                endTime: new TimeOnly(11, 0))
        };

        var result = _service.IsValid(
            candidate,
            new[] { CreateGroup() },
            new[] { scheduledLesson },
            timeSlots);

        Assert.False(result);
    }

    [Fact]
    public void IsValid_RoomOccupiedAtDifferentTime_ReturnsTrue()
    {
        var candidate = CreateCandidate();

        var scheduledLesson = CreateScheduledLesson(
            roomId: 1,
            timeSlotId: 2);

        var timeSlots = new[]
        {
            CreateTimeSlot(
                id: 1,
                startTime: new TimeOnly(8, 30),
                endTime: new TimeOnly(10, 0)),

            CreateTimeSlot(
                id: 2,
                startTime: new TimeOnly(10, 0),
                endTime: new TimeOnly(11, 30))
        };

        var result = _service.IsValid(
            candidate,
            new[] { CreateGroup() },
            new[] { scheduledLesson },
            timeSlots);

        Assert.True(result);
    }

    [Fact]
    public void IsValid_RoomOccupiedOnDifferentDate_ReturnsTrue()
    {
        var candidate = CreateCandidate();

        var scheduledLesson = CreateScheduledLesson(
            roomId: 1,
            timeSlotId: 2,
            date: new DateOnly(2026, 9, 2));

        var timeSlots = new[]
        {
            CreateTimeSlot(id: 1),
            CreateTimeSlot(id: 2)
        };

        var result = _service.IsValid(
            candidate,
            new[] { CreateGroup() },
            new[] { scheduledLesson },
            timeSlots);

        Assert.True(result);
    }

    [Fact]
    public void IsValid_DifferentRoomAtOverlappingTime_ReturnsTrue()
    {
        var candidate = CreateCandidate();

        var scheduledLesson = CreateScheduledLesson(
            roomId: 2,
            timeSlotId: 2);

        var timeSlots = new[]
        {
            CreateTimeSlot(
                id: 1,
                startTime: new TimeOnly(8, 30),
                endTime: new TimeOnly(10, 0)),

            CreateTimeSlot(
                id: 2,
                startTime: new TimeOnly(9, 30),
                endTime: new TimeOnly(11, 0))
        };

        var result = _service.IsValid(
            candidate,
            new[] { CreateGroup() },
            new[] { scheduledLesson },
            timeSlots);

        Assert.True(result);
    }

    [Fact]
    public void IsValid_ScheduledLessonHasUnknownTimeSlot_ThrowsException()
    {
        var candidate = CreateCandidate();

        var scheduledLesson = CreateScheduledLesson(
            roomId: 1,
            timeSlotId: 99);

        Assert.Throws<InvalidOperationException>(() =>
            _service.IsValid(
                candidate,
                new[] { CreateGroup() },
                new[] { scheduledLesson },
                new[] { CreateTimeSlot() }));
    }

    #endregion

    #region Вспомогательные методы

    private static LessonRoomCandidate CreateCandidate(
        RoomInput? room = null)
    {
        var task = new LessonTask
        {
            TeacherId = 1,
            GroupId = 1,
            DisciplineId = 1,
            Type = LessonType.Practice,
            DurationAcademicHours = 2
        };

        var weeklyTask = new WeeklyLessonTask
        {
            Task = task,
            WeekNumber = 1
        };

        var candidate = new LessonCandidate
        {
            WeeklyTask = weeklyTask,
            Date = new DateOnly(2026, 9, 1),
            TimeSlot = CreateTimeSlot()
        };

        return new LessonRoomCandidate
        {
            Candidate = candidate,
            Room = room ?? CreateRoom()
        };
    }

    private static GroupInput CreateGroup(int studentCount = 25)
    {
        return new GroupInput
        {
            Id = 1,
            Name = "ИСП-23-1",
            StudentCount = studentCount
        };
    }

    private static RoomInput CreateRoom(
        int roomTypeId = 2,
        int capacity = 30)
    {
        return new RoomInput
        {
            Id = 1,
            Number = "205",
            Capacity = capacity,
            RoomTypeId = roomTypeId
        };
    }

    private static TimeSlot CreateTimeSlot(
        int id = 1,
        TimeOnly? startTime = null,
        TimeOnly? endTime = null)
    {
        return new TimeSlot
        {
            Id = id,
            Name = "Первая пара",
            SectorName = "А",
            NumberPair = 1,
            StartTime = startTime ?? new TimeOnly(8, 30),
            EndTime = endTime ?? new TimeOnly(10, 0)
        };
    }

    private static GeneratedLesson CreateScheduledLesson(
        int roomId,
        int timeSlotId,
        DateOnly? date = null)
    {
        return new GeneratedLesson
        {
            GroupId = 2,
            TeacherId = 2,
            DisciplineId = 2,
            RoomId = roomId,
            Date = date ?? new DateOnly(2026, 9, 1),
            TimeSlotId = timeSlotId,
            Type = LessonType.Practice,
            GroupPart = GroupPart.WholeGroup
        };
    }

    #endregion
}