using ScheduleGenerator.Calendar;
using ScheduleGenerator.Constraints;
using ScheduleGenerator.Models;
using ScheduleGenerator.Models.Input;
using ScheduleGenerator.Models.Internal;
using ScheduleGenerator.Models.Output;
using ScheduleGenerator.Validation;

namespace ScheduleGenerator.Test.Validation;

/// <summary>
/// Содержит тесты комплексной проверки размещения занятия.
/// </summary>
public sealed class LessonPlacementValidationServiceTests
{
    private readonly HardConstraints _constraints = new();

    private LessonPlacementValidationService CreateService()
    {
        var candidateValidation =
            new LessonCandidateValidationService(_constraints);

        var roomValidation =
            new LessonRoomCandidateValidationService(_constraints);

        return new LessonPlacementValidationService(
            candidateValidation,
            roomValidation);
    }

    #region Проверка успешного размещения

    [Fact]
    public void IsValid_ValidPlacement_ReturnsTrue()
    {
        var service = CreateService();
        var candidate = CreateCandidate();

        var result = service.IsValid(
            candidate,
            CreateCalendar(),
            new[] { CreateGroup() },
            new[] { CreateTeacher() },
            new[] { CreateAssignment() },
            new[] { candidate.Candidate.TimeSlot },
            Array.Empty<GeneratedLesson>());

        Assert.True(result);
    }

    [Fact]
    public void IsValid_SameTeacherAndGroupDifferentTime_ReturnsTrue()
    {
        var service = CreateService();

        var scheduledLesson = new GeneratedLesson
        {
            GroupId = 1,
            TeacherId = 1,
            DisciplineId = 2,
            RoomId = 2,
            Date = new DateOnly(2026, 9, 1),
            TimeSlotId = 2,
            Type = LessonType.Practice,
            GroupPart = GroupPart.WholeGroup
        };

        var candidate = CreateCandidate();

        var timeSlots = new[]
        {
            candidate.Candidate.TimeSlot,
            CreateTimeSlot(
                id: 2,
                startTime: new TimeOnly(10, 0),
                endTime: new TimeOnly(11, 30))
        };

        var result = service.IsValid(
            candidate,
            CreateCalendar(),
            new[] { CreateGroup() },
            new[] { CreateTeacher() },
            new[] { CreateAssignment() },
            timeSlots,
            new[] { scheduledLesson });

        Assert.True(result);
    }

    [Fact]
    public void IsValid_AdjacentTimeSlots_DoNotConflict()
    {
        var service = CreateService();

        var scheduledLesson = new GeneratedLesson
        {
            GroupId = 1,
            TeacherId = 1,
            DisciplineId = 2,
            RoomId = 2,
            Date = new DateOnly(2026, 9, 1),
            TimeSlotId = 2,
            Type = LessonType.Practice,
            GroupPart = GroupPart.WholeGroup
        };

        var candidate = CreateCandidate(
            startTime: new TimeOnly(8, 30),
            endTime: new TimeOnly(10, 0));

        var timeSlots = new[]
        {
            candidate.Candidate.TimeSlot,
            CreateTimeSlot(
                id: 2,
                startTime: new TimeOnly(10, 0),
                endTime: new TimeOnly(11, 30))
        };

        var result = service.IsValid(
            candidate,
            CreateCalendar(),
            new[] { CreateGroup() },
            new[] { CreateTeacher() },
            new[] { CreateAssignment() },
            timeSlots,
            new[] { scheduledLesson });

        Assert.True(result);
    }

    [Fact]
    public void IsValid_TimeSlotIsLongerThanLesson_ReturnsTrue()
    {
        var service = CreateService();

        var candidate = CreateCandidate(
            startTime: new TimeOnly(8, 30),
            endTime: new TimeOnly(10, 15));

        var result = service.IsValid(
            candidate,
            CreateCalendar(),
            new[] { CreateGroup() },
            new[] { CreateTeacher() },
            new[] { CreateAssignment() },
            new[] { candidate.Candidate.TimeSlot },
            Array.Empty<GeneratedLesson>());

        Assert.True(result);
    }

    [Fact]
    public void IsValid_ValidCandidateForWholeGroup_ReturnsTrue()
    {
        var service = CreateService();
        var candidate = CreateCandidate();

        var result = service.IsValid(
            candidate,
            CreateCalendar(),
            new[] { CreateGroup() },
            new[] { CreateTeacher() },
            new[] { CreateAssignment() },
            new[] { candidate.Candidate.TimeSlot },
            Array.Empty<GeneratedLesson>());

        Assert.True(result);
    }

    #endregion

    #region Проверка строгих ограничений

    [Fact]
    public void IsValid_TeacherUnavailable_ReturnsFalse()
    {
        var service = CreateService();

        var teacher = CreateTeacher(Array.Empty<int>());
        var candidate = CreateCandidate();

        var result = service.IsValid(
            candidate,
            CreateCalendar(),
            new[] { CreateGroup() },
            new[] { teacher },
            new[] { CreateAssignment() },
            new[] { candidate.Candidate.TimeSlot },
            Array.Empty<GeneratedLesson>());

        Assert.False(result);
    }

    [Fact]
    public void IsValid_RoomCapacityInsufficient_ReturnsFalse()
    {
        var service = CreateService();
        var candidate = CreateCandidate();

        var result = service.IsValid(
            candidate,
            CreateCalendar(),
            new[] { CreateGroup(studentCount: 40) },
            new[] { CreateTeacher() },
            new[] { CreateAssignment() },
            new[] { candidate.Candidate.TimeSlot },
            Array.Empty<GeneratedLesson>());

        Assert.False(result);
    }

    [Fact]
    public void IsValid_RoomOccupied_ReturnsFalse()
    {
        var service = CreateService();

        var scheduledLesson = CreateScheduledLesson(
            roomId: 1,
            timeSlotId: 2);

        var candidate = CreateCandidate();

        var timeSlots = new[]
        {
            candidate.Candidate.TimeSlot,
            CreateTimeSlot(
                id: 2,
                startTime: new TimeOnly(9, 30),
                endTime: new TimeOnly(11, 0))
        };

        var result = service.IsValid(
            candidate,
            CreateCalendar(),
            new[] { CreateGroup() },
            new[] { CreateTeacher() },
            new[] { CreateAssignment() },
            timeSlots,
            new[] { scheduledLesson });

        Assert.False(result);
    }

    [Fact]
    public void IsValid_TeacherHasOverlappingLesson_ReturnsFalse()
    {
        var service = CreateService();

        var scheduledLesson = new GeneratedLesson
        {
            GroupId = 2,
            TeacherId = 1,
            DisciplineId = 2,
            RoomId = 2,
            Date = new DateOnly(2026, 9, 1),
            TimeSlotId = 2,
            Type = LessonType.Practice,
            GroupPart = GroupPart.WholeGroup
        };

        var candidate = CreateCandidate();

        var timeSlots = new[]
        {
            candidate.Candidate.TimeSlot,
            CreateTimeSlot(
                id: 2,
                startTime: new TimeOnly(9, 30),
                endTime: new TimeOnly(11, 0))
        };

        var result = service.IsValid(
            candidate,
            CreateCalendar(),
            new[] { CreateGroup() },
            new[] { CreateTeacher() },
            new[] { CreateAssignment() },
            timeSlots,
            new[] { scheduledLesson });

        Assert.False(result);
    }

    [Fact]
    public void IsValid_GroupHasOverlappingLesson_ReturnsFalse()
    {
        var service = CreateService();

        var scheduledLesson = new GeneratedLesson
        {
            GroupId = 1,
            TeacherId = 2,
            DisciplineId = 2,
            RoomId = 2,
            Date = new DateOnly(2026, 9, 1),
            TimeSlotId = 2,
            Type = LessonType.Practice,
            GroupPart = GroupPart.WholeGroup
        };

        var candidate = CreateCandidate();

        var timeSlots = new[]
        {
            candidate.Candidate.TimeSlot,
            CreateTimeSlot(
                id: 2,
                startTime: new TimeOnly(9, 30),
                endTime: new TimeOnly(11, 0))
        };

        var result = service.IsValid(
            candidate,
            CreateCalendar(),
            new[] { CreateGroup() },
            new[] { CreateTeacher() },
            new[] { CreateAssignment() },
            timeSlots,
            new[] { scheduledLesson });

        Assert.False(result);
    }

    [Fact]
    public void IsValid_TeacherAlreadyHasMaximumLessons_ReturnsFalse()
    {
        var service = CreateService();

        var scheduledLessons = Enumerable.Range(2, 5)
            .Select(id => new GeneratedLesson
            {
                GroupId = id,
                TeacherId = 1,
                DisciplineId = id,
                RoomId = id,
                Date = new DateOnly(2026, 9, 1),
                TimeSlotId = id,
                Type = LessonType.Practice,
                GroupPart = GroupPart.WholeGroup
            })
            .ToArray();

        var candidate = CreateCandidate();

        var timeSlots = new[]
        {
            candidate.Candidate.TimeSlot,
            CreateTimeSlot(2, new TimeOnly(10, 0), new TimeOnly(11, 30)),
            CreateTimeSlot(3, new TimeOnly(11, 30), new TimeOnly(13, 0)),
            CreateTimeSlot(4, new TimeOnly(13, 0), new TimeOnly(14, 30)),
            CreateTimeSlot(5, new TimeOnly(14, 30), new TimeOnly(16, 0)),
            CreateTimeSlot(6, new TimeOnly(16, 0), new TimeOnly(17, 30))
        };

        var result = service.IsValid(
            candidate,
            CreateCalendar(),
            new[] { CreateGroup() },
            new[] { CreateTeacher() },
            new[] { CreateAssignment() },
            timeSlots,
            scheduledLessons);

        Assert.False(result);
    }

    [Fact]
    public void IsValid_GroupAlreadyHasThreeLessonsOfSameDiscipline_ReturnsFalse()
    {
        var service = CreateService();

        var scheduledLessons = Enumerable.Range(2, 3)
            .Select(id => new GeneratedLesson
            {
                GroupId = 1,
                TeacherId = id,
                DisciplineId = 1,
                RoomId = id,
                Date = new DateOnly(2026, 9, 1),
                TimeSlotId = id,
                Type = LessonType.Practice,
                GroupPart = GroupPart.WholeGroup
            })
            .ToArray();

        var candidate = CreateCandidate();

        var timeSlots = new[]
        {
            candidate.Candidate.TimeSlot,
            CreateTimeSlot(2, new TimeOnly(10, 0), new TimeOnly(11, 30)),
            CreateTimeSlot(3, new TimeOnly(11, 30), new TimeOnly(13, 0)),
            CreateTimeSlot(4, new TimeOnly(13, 0), new TimeOnly(14, 30))
        };

        var result = service.IsValid(
            candidate,
            CreateCalendar(),
            new[] { CreateGroup() },
            new[] { CreateTeacher() },
            new[] { CreateAssignment() },
            timeSlots,
            scheduledLessons);

        Assert.False(result);
    }

    [Fact]
    public void IsValid_GroupAlreadyHasFiveLessons_ReturnsFalse()
    {
        var service = CreateService();

        var scheduledLessons = Enumerable.Range(2, 5)
            .Select(id => new GeneratedLesson
            {
                GroupId = 1,
                TeacherId = id,
                DisciplineId = id,
                RoomId = id,
                Date = new DateOnly(2026, 9, 1),
                TimeSlotId = id,
                Type = LessonType.Practice,
                GroupPart = GroupPart.WholeGroup
            })
            .ToArray();

        var candidate = CreateCandidate();

        var timeSlots = new[]
        {
            candidate.Candidate.TimeSlot,
            CreateTimeSlot(2, new TimeOnly(10, 0), new TimeOnly(11, 30)),
            CreateTimeSlot(3, new TimeOnly(11, 30), new TimeOnly(13, 0)),
            CreateTimeSlot(4, new TimeOnly(13, 0), new TimeOnly(14, 30)),
            CreateTimeSlot(5, new TimeOnly(14, 30), new TimeOnly(16, 0)),
            CreateTimeSlot(6, new TimeOnly(16, 0), new TimeOnly(17, 30))
        };

        var result = service.IsValid(
            candidate,
            CreateCalendar(),
            new[] { CreateGroup() },
            new[] { CreateTeacher() },
            new[] { CreateAssignment() },
            timeSlots,
            scheduledLessons);

        Assert.False(result);
    }

    [Fact]
    public void IsValid_TimeSlotIsShorterThanLesson_ReturnsFalse()
    {
        var service = CreateService();

        var candidate = CreateCandidate(
            startTime: new TimeOnly(8, 30),
            endTime: new TimeOnly(9, 30));

        var result = service.IsValid(
            candidate,
            CreateCalendar(),
            new[] { CreateGroup() },
            new[] { CreateTeacher() },
            new[] { CreateAssignment() },
            new[] { candidate.Candidate.TimeSlot },
            Array.Empty<GeneratedLesson>());

        Assert.False(result);
    }

    [Fact]
    public void IsValid_FirstSubgroupFitsRoom_ReturnsTrue()
    {
        var service = CreateService();

        var candidate = CreateCandidate(
            groupPart: GroupPart.FirstSubgroup);

        var result = service.IsValid(
            candidate,
            CreateCalendar(),
            new[] { CreateGroup(studentCount: 25) },
            new[] { CreateTeacher() },
            new[] { CreateAssignment() },
            new[] { candidate.Candidate.TimeSlot },
            Array.Empty<GeneratedLesson>());

        Assert.True(result);
    }

    [Fact]
    public void IsValid_SecondSubgroupFitsRoom_ReturnsTrue()
    {
        var service = CreateService();

        var candidate = CreateCandidate(
            groupPart: GroupPart.SecondSubgroup);

        var result = service.IsValid(
            candidate,
            CreateCalendar(),
            new[] { CreateGroup(studentCount: 25) },
            new[] { CreateTeacher() },
            new[] { CreateAssignment() },
            new[] { candidate.Candidate.TimeSlot },
            Array.Empty<GeneratedLesson>());

        Assert.True(result);
    }

    [Fact]
    public void IsValid_FirstSubgroupDoesNotFitRoom_ReturnsFalse()
    {
        var service = CreateService();

        var candidate = CreateCandidate(
            groupPart: GroupPart.FirstSubgroup);

        var result = service.IsValid(
            candidate,
            CreateCalendar(),
            new[] { CreateGroup(studentCount: 25) },
            new[] { CreateTeacher() },
            new[] { CreateAssignment() },
            new[] { candidate.Candidate.TimeSlot },
            Array.Empty<GeneratedLesson>());

        var smallRoomCandidate = new LessonRoomCandidate
        {
            Candidate = candidate.Candidate,
            Room = new RoomInput
            {
                Id = 1,
                Number = "205",
                Capacity = 12,
                RoomTypeId = 2
            }
        };

        result = service.IsValid(
            smallRoomCandidate,
            CreateCalendar(),
            new[] { CreateGroup(studentCount: 25) },
            new[] { CreateTeacher() },
            new[] { CreateAssignment() },
            new[] { candidate.Candidate.TimeSlot },
            Array.Empty<GeneratedLesson>());

        Assert.False(result);
    }

    #endregion

    #region Вспомогательные методы

    /// <summary>
    /// Создаёт кандидата с заданным временным интервалом и аудиторией.
    /// </summary>
    private static LessonRoomCandidate CreateCandidate(
        int weekNumber = 1,
        DateOnly? date = null,
        TimeOnly? startTime = null,
        TimeOnly? endTime = null,
        GroupPart groupPart = GroupPart.WholeGroup)
    {
        var task = new LessonTask
        {
            TeacherId = 1,
            GroupId = 1,
            DisciplineId = 1,
            Type = LessonType.Practice,
            DurationAcademicHours = 2,
            GroupPart = groupPart
        };

        var weeklyTask = new WeeklyLessonTask
        {
            Id = 1,
            Task = task,
            WeekNumber = weekNumber
        };

        var candidate = new LessonCandidate
        {
            WeeklyTask = weeklyTask,
            Date = date ?? new DateOnly(2026, 9, 1),
            TimeSlot = CreateTimeSlot(
                id: 1,
                startTime: startTime ?? new TimeOnly(8, 30),
                endTime: endTime ?? new TimeOnly(10, 0))
        };

        return new LessonRoomCandidate
        {
            Candidate = candidate,
            Room = CreateRoom()
        };
    }

    private static StudyCalendar CreateCalendar()
    {
        return new StudyCalendarService().Build(
            new DateOnly(2026, 9, 1),
            new DateOnly(2026, 9, 30));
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

    private static TeacherInput CreateTeacher(
        IReadOnlyList<int>? availableTimeSlotIds = null)
    {
        return new TeacherInput
        {
            Id = 1,
            FullName = "Иванов Иван Иванович",
            MaxPairsPerDay = 5,
            AvailableTimeSlotIds = availableTimeSlotIds
        };
    }

    private static TeacherSubjectInput CreateAssignment()
    {
        return new TeacherSubjectInput
        {
            Id = 1,
            TeacherId = 1,
            GroupId = 1,
            DisciplineId = 1,
            LectureHours = 0,
            PracticeHours = 2,
            CourseHours = 0
        };
    }

    private static RoomInput CreateRoom()
    {
        return new RoomInput
        {
            Id = 1,
            Number = "205",
            Capacity = 30,
            RoomTypeId = 2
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
            Name = $"Пара {id}",
            SectorName = "А",
            NumberPair = id,
            StartTime = startTime ?? new TimeOnly(8, 30),
            EndTime = endTime ?? new TimeOnly(10, 0)
        };
    }

    private static GeneratedLesson CreateScheduledLesson(
        int roomId,
        int timeSlotId)
    {
        return new GeneratedLesson
        {
            GroupId = 2,
            TeacherId = 2,
            DisciplineId = 2,
            RoomId = roomId,
            Date = new DateOnly(2026, 9, 1),
            TimeSlotId = timeSlotId,
            Type = LessonType.Practice,
            GroupPart = GroupPart.WholeGroup
        };
    }

    #endregion
}