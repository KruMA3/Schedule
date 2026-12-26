
using ScheduleGenerator.Calendar;
using ScheduleGenerator.Constraints;
using ScheduleGenerator.Models;
using ScheduleGenerator.Models.Input;
using ScheduleGenerator.Models.Internal;
using ScheduleGenerator.Models.Output;
using ScheduleGenerator.Validation;

namespace ScheduleGenerator.Test.Validation;

/// <summary>
/// Содержит тесты для проверки возможности размещения кандидатов.
/// </summary>
public sealed class LessonCandidateValidationServiceTests
{
    private readonly StudyCalendarService _calendarService = new();
    private readonly LessonCandidateValidationService _service;

    public LessonCandidateValidationServiceTests()
    {
        _service = new LessonCandidateValidationService(new HardConstraints());
    }

    private static List<TimeSlot> CreateSequentialTimeSlots(int count)
    {
        var result = new List<TimeSlot>();

        for (int i = 0; i < count; i++)
        {
            var startTime = new TimeOnly(10, 10).AddMinutes(i * 100);

            result.Add(CreateTimeSlot(
                i + 1,
                startTime,
                startTime.AddMinutes(90)));
        }

        return result;
    }

    #region IsValid — проверка корректного кандидата

    [Fact]
    public void IsValid_ValidCandidate_ReturnsTrue()
    {
        var result = _service.IsValid(
            CreateCandidate(),
            CreateCalendar(),
            new List<TeacherInput> { CreateTeacher() },
            new List<TeacherSubjectInput> { CreateAssignment() },
            CreateTimeSlots(),
            new List<GeneratedLesson>());

        Assert.True(result);
    }

    #endregion

    #region IsValid — календарные ограничения

    [Fact]
    public void IsValid_CandidateDateIsSunday_ReturnsFalse()
    {
        var candidate = CreateCandidate(
            date: new DateOnly(2026, 9, 13));

        var result = _service.IsValid(
            candidate,
            CreateCalendar(),
            new List<TeacherInput> { CreateTeacher() },
            new List<TeacherSubjectInput> { CreateAssignment() },
            CreateTimeSlots(),
            new List<GeneratedLesson>());

        Assert.False(result);
    }

    [Fact]
    public void IsValid_CandidateHasIncorrectWeekNumber_ReturnsFalse()
    {
        var result = _service.IsValid(
            CreateCandidate(weekNumber: 2),
            CreateCalendar(),
            new List<TeacherInput> { CreateTeacher() },
            new List<TeacherSubjectInput> { CreateAssignment() },
            CreateTimeSlots(),
            new List<GeneratedLesson>());

        Assert.False(result);
    }

    [Fact]
    public void IsValid_CandidateDateIsOutsideSemester_ReturnsFalse()
    {
        var candidate = CreateCandidate(
            date: new DateOnly(2026, 9, 14));

        var result = _service.IsValid(
            candidate,
            CreateCalendar(),
            new List<TeacherInput> { CreateTeacher() },
            new List<TeacherSubjectInput> { CreateAssignment() },
            CreateTimeSlots(),
            new List<GeneratedLesson>());

        Assert.False(result);
    }

    [Fact]
    public void IsValid_TimeSlotIsTooShort_ReturnsFalse()
    {
        var candidate = CreateCandidate();

        candidate = new LessonCandidate
        {
            WeeklyTask = candidate.WeeklyTask,
            Date = candidate.Date,
            TimeSlot = CreateTimeSlot(
                1,
                new TimeOnly(8, 30),
                new TimeOnly(9, 50))
        };

        var result = _service.IsValid(
            candidate,
            CreateCalendar(),
            new List<TeacherInput> { CreateTeacher() },
            new List<TeacherSubjectInput> { CreateAssignment() },
            CreateTimeSlots(),
            new List<GeneratedLesson>());

        Assert.False(result);
    }

    #endregion

    #region IsValid — ограничения преподавателя

    [Fact]
    public void IsValid_TeacherDoesNotExist_ReturnsFalse()
    {
        var result = _service.IsValid(
            CreateCandidate(),
            CreateCalendar(),
            new List<TeacherInput>(),
            new List<TeacherSubjectInput> { CreateAssignment() },
            CreateTimeSlots(),
            new List<GeneratedLesson>());

        Assert.False(result);
    }

    [Fact]
    public void IsValid_TeacherIsUnavailable_ReturnsFalse()
    {
        var teacher = CreateTeacher();

        teacher = new TeacherInput
        {
            Id = teacher.Id,
            FullName = teacher.FullName,
            MaxPairsPerDay = teacher.MaxPairsPerDay,
            AvailableTimeSlotIds = Array.Empty<int>(),
            PreferredTimeSlotIds = Array.Empty<int>()
        };

        var result = _service.IsValid(
            CreateCandidate(),
            CreateCalendar(),
            new List<TeacherInput> { teacher },
            new List<TeacherSubjectInput> { CreateAssignment() },
            CreateTimeSlots(),
            new List<GeneratedLesson>());

        Assert.False(result);
    }

    [Fact]
    public void IsValid_TeacherHasTimeConflict_ReturnsFalse()
    {
        var scheduledLessons = new List<GeneratedLesson>
        {
            CreateScheduledLesson(
                teacherId: 1,
                groupId: 2,
                timeSlotId: 2)
        };

        var timeSlots = new List<TimeSlot>
        {
            CreateTimeSlot(1, new TimeOnly(8, 30), new TimeOnly(10, 0)),
            CreateTimeSlot(2, new TimeOnly(9, 30), new TimeOnly(11, 0))
        };

        var result = _service.IsValid(
            CreateCandidate(),
            CreateCalendar(),
            new List<TeacherInput> { CreateTeacher() },
            new List<TeacherSubjectInput> { CreateAssignment() },
            timeSlots,
            scheduledLessons);

        Assert.False(result);
    }

    [Fact]
    public void IsValid_TeacherExceedsDailyLimit_ReturnsFalse()
    {
        var teacher = CreateTeacher(maxPairsPerDay: 1);

        var scheduledLessons = new List<GeneratedLesson>
        {
            CreateScheduledLesson(
                teacherId: 1,
                groupId: 2,
                timeSlotId: 2)
        };

        var result = _service.IsValid(
            CreateCandidate(),
            CreateCalendar(),
            new List<TeacherInput> { teacher },
            new List<TeacherSubjectInput> { CreateAssignment() },
            CreateTimeSlots(),
            scheduledLessons);

        Assert.False(result);
    }

    #endregion

    #region IsValid — ограничения учебной группы

    [Fact]
    public void IsValid_GroupHasTimeConflict_ReturnsFalse()
    {
        var scheduledLessons = new List<GeneratedLesson>
        {
            CreateScheduledLesson(
                teacherId: 2,
                groupId: 1,
                timeSlotId: 2)
        };

        var timeSlots = new List<TimeSlot>
        {
            CreateTimeSlot(1, new TimeOnly(8, 30), new TimeOnly(10, 0)),
            CreateTimeSlot(2, new TimeOnly(9, 30), new TimeOnly(11, 0))
        };

        var result = _service.IsValid(
            CreateCandidate(),
            CreateCalendar(),
            new List<TeacherInput> { CreateTeacher() },
            new List<TeacherSubjectInput> { CreateAssignment() },
            timeSlots,
            scheduledLessons);

        Assert.False(result);
    }

    [Fact]
    public void IsValid_DifferentSubgroupsCanStudyAtSameTime_ReturnsTrue()
    {
        var candidate = CreateCandidate(
            groupPart: GroupPart.FirstSubgroup);

        var scheduledLesson = CreateScheduledLesson(
            teacherId: 2,
            groupId: 1,
            timeSlotId: 2,
            groupPart: GroupPart.SecondSubgroup);

        var timeSlots = new List<TimeSlot>
        {
            candidate.TimeSlot,
            CreateTimeSlot(
                2,
                new TimeOnly(8, 30),
                new TimeOnly(10, 0))
        };

        var result = _service.IsValid(
            candidate,
            CreateCalendar(),
            new List<TeacherInput> { CreateTeacher() },
            new List<TeacherSubjectInput> { CreateAssignment() },
            timeSlots,
            new List<GeneratedLesson> { scheduledLesson });

        Assert.True(result);
    }

    [Fact]
    public void IsValid_WholeGroupConflictsWithSubgroup_ReturnsFalse()
    {
        var candidate = CreateCandidate(
            groupPart: GroupPart.WholeGroup);

        var scheduledLesson = CreateScheduledLesson(
            teacherId: 2,
            groupId: 1,
            timeSlotId: 2,
            groupPart: GroupPart.FirstSubgroup);

        var timeSlots = new List<TimeSlot>
        {
            candidate.TimeSlot,
            CreateTimeSlot(
                2,
                new TimeOnly(8, 30),
                new TimeOnly(10, 0))
        };

        var result = _service.IsValid(
            candidate,
            CreateCalendar(),
            new List<TeacherInput> { CreateTeacher() },
            new List<TeacherSubjectInput> { CreateAssignment() },
            timeSlots,
            new List<GeneratedLesson> { scheduledLesson });

        Assert.False(result);
    }

    [Fact]
    public void IsValid_SameSubgroupHasTimeConflict_ReturnsFalse()
    {
        var candidate = CreateCandidate(
            groupPart: GroupPart.FirstSubgroup);

        var scheduledLesson = CreateScheduledLesson(
            teacherId: 2,
            groupId: 1,
            timeSlotId: 2,
            groupPart: GroupPart.FirstSubgroup);

        var timeSlots = new List<TimeSlot>
        {
            candidate.TimeSlot,
            CreateTimeSlot(
                2,
                new TimeOnly(8, 30),
                new TimeOnly(10, 0))
        };

        var result = _service.IsValid(
            candidate,
            CreateCalendar(),
            new List<TeacherInput> { CreateTeacher() },
            new List<TeacherSubjectInput> { CreateAssignment() },
            timeSlots,
            new List<GeneratedLesson> { scheduledLesson });

        Assert.False(result);
    }

    #endregion

    #region IsValid — проверка учебной нагрузки

    [Fact]
    public void IsValid_TeacherAssignmentDoesNotExist_ReturnsFalse()
    {
        var result = _service.IsValid(
            CreateCandidate(),
            CreateCalendar(),
            new List<TeacherInput> { CreateTeacher() },
            new List<TeacherSubjectInput>(),
            CreateTimeSlots(),
            new List<GeneratedLesson>());

        Assert.False(result);
    }

    [Fact]
    public void IsValid_ScheduledLessonHasUnknownTimeSlot_ThrowsArgumentException()
    {
        var scheduledLessons = new List<GeneratedLesson>
    {
        CreateScheduledLesson(
            teacherId: 2,
            groupId: 2,
            timeSlotId: 999)
    };

        var exception = Assert.Throws<ArgumentException>(() =>
            _service.IsValid(
                CreateCandidate(),
                CreateCalendar(),
                new List<TeacherInput> { CreateTeacher() },
                new List<TeacherSubjectInput> { CreateAssignment() },
                CreateTimeSlots(),
                scheduledLessons));

        Assert.Contains("999", exception.Message);
    }


    [Fact]
    public void IsValid_TeacherAssignmentDoesNotMatchCandidate_ReturnsFalse()
    {
        var assignment = new TeacherSubjectInput
        {
            Id = 1,
            TeacherId = 2, 
            GroupId = 1,
            DisciplineId = 1,
            LectureHours = 0,
            PracticeHours = 20,
            CourseHours = 0
        };

        var result = _service.IsValid(
            CreateCandidate(),
            CreateCalendar(),
            new List<TeacherInput> { CreateTeacher() },
            new List<TeacherSubjectInput> { assignment },
            CreateTimeSlots(),
            new List<GeneratedLesson>());

        Assert.False(result);
    }
    #endregion

    #region IsValid — дневные ограничения учебной группы

    [Fact]
    public void IsValid_GroupExceedsDailyLimit_ReturnsFalse()
    {
        var scheduledLessons = Enumerable.Range(2, 5)
            .Select(id => CreateScheduledLesson(
                teacherId: 2,
                groupId: 1,
                timeSlotId: id))
            .ToList();

        var timeSlots = CreateSequentialTimeSlots(6);

        var result = _service.IsValid(
            CreateCandidate(),
            CreateCalendar(),
            new List<TeacherInput> { CreateTeacher() },
            new List<TeacherSubjectInput> { CreateAssignment() },
            timeSlots,
            scheduledLessons);

        Assert.False(result);
    }

    [Fact]
    public void IsValid_GroupExceedsDisciplineDailyLimit_ReturnsFalse()
    {
        var scheduledLessons = Enumerable.Range(2, 3)
            .Select(id => CreateScheduledLesson(
                teacherId: 2,
                groupId: 1,
                timeSlotId: id))
            .ToList();

        var timeSlots = CreateSequentialTimeSlots(4);

        var result = _service.IsValid(
            CreateCandidate(),
            CreateCalendar(),
            new List<TeacherInput> { CreateTeacher() },
            new List<TeacherSubjectInput> { CreateAssignment() },
            timeSlots,
            scheduledLessons);

        Assert.False(result);
    }

    #endregion

    #region Вспомогательные методы

    private StudyCalendar CreateCalendar()
    {
        return _calendarService.Build(
            new DateOnly(2026, 9, 7),
            new DateOnly(2026, 9, 13));
    }

    private static LessonCandidate CreateCandidate(
        int weekNumber = 1,
        DateOnly? date = null,
        GroupPart groupPart = GroupPart.WholeGroup)
    {
        return new LessonCandidate
        {
            WeeklyTask = new WeeklyLessonTask
            {
                Id = 1,
                Task = new LessonTask
                {
                    TeacherId = 1,
                    GroupId = 1,
                    DisciplineId = 1,
                    Type = LessonType.Practice,
                    DurationAcademicHours = 2,
                    GroupPart = groupPart
                },
                WeekNumber = weekNumber
            },
            Date = date ?? new DateOnly(2026, 9, 7),
            TimeSlot = CreateTimeSlot(
                1,
                new TimeOnly(8, 30),
                new TimeOnly(10, 0))
        };
    }

    private static TeacherInput CreateTeacher(int maxPairsPerDay = 5)
    {
        return new TeacherInput
        {
            Id = 1,
            FullName = "Иванов Иван Иванович",
            MaxPairsPerDay = maxPairsPerDay,
            AvailableTimeSlotIds = null,
            PreferredTimeSlotIds = Array.Empty<int>()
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
            PracticeHours = 20,
            CourseHours = 0
        };
    }

    private static List<TimeSlot> CreateTimeSlots()
    {
        return new List<TimeSlot>
        {
            CreateTimeSlot(1, new TimeOnly(8, 30), new TimeOnly(10, 0)),
            CreateTimeSlot(2, new TimeOnly(10, 10), new TimeOnly(11, 40))
        };
    }

    private static TimeSlot CreateTimeSlot(
        int id,
        TimeOnly startTime,
        TimeOnly endTime)
    {
        return new TimeSlot
        {
            Id = id,
            Name = $"Пара {id}",
            SectorName = "А",
            NumberPair = id,
            StartTime = startTime,
            EndTime = endTime
        };
    }

    private static GeneratedLesson CreateScheduledLesson(
        int teacherId,
        int groupId,
        int timeSlotId,
        GroupPart groupPart = GroupPart.WholeGroup)
    {
        return new GeneratedLesson
        {
            TeacherId = teacherId,
            GroupId = groupId,
            DisciplineId = 1,
            RoomId = 0,
            Date = new DateOnly(2026, 9, 7),
            TimeSlotId = timeSlotId,
            Type = LessonType.Practice,
            GroupPart = groupPart
        };
    }

    #endregion
}
