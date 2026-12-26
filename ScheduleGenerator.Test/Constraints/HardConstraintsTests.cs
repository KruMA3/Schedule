
using ScheduleGenerator.Constraints;
using ScheduleGenerator.Models;
using ScheduleGenerator.Models.Input;
using ScheduleGenerator.Models.Internal;
using ScheduleGenerator.Models.Output;

namespace ScheduleGenerator.Tests.Constraints;

/// <summary>
/// Содержит тесты для проверки жёстких ограничений расписания.
/// </summary>
public sealed class HardConstraintsTests
{
    private readonly HardConstraints _constraints = new();

    #region Вспомогательные методы

    /// <summary>
    /// Создаёт тестовое занятие с указанной группой,
    /// частью группы, датой, преподавателем и аудиторией.
    /// </summary>
    private static GeneratedLesson CreateLesson(
         int groupId,
         GroupPart groupPart,
         DateOnly date,
         int teacherId = 1,
         int roomId = 1,
         LessonType type = LessonType.Lecture,
         int timeSlotId = 1,
         int disciplineId = 1)
    {
        return new GeneratedLesson
        {
            GroupId = groupId,
            TeacherId = teacherId,
            DisciplineId = disciplineId,
            RoomId = roomId,
            Date = date,
            TimeSlotId = timeSlotId,
            Type = type,
            GroupPart = groupPart
        };
    }

    /// <summary>
    /// Создаёт тестовый временной интервал.
    /// </summary>
    private static TimeSlot CreateSlot(
        int startHour,
        int startMinute,
        int endHour,
        int endMinute,
        int id = 1)
    {
        return new TimeSlot
        {
            Id = id,
            Name = "Тестовая пара",
            SectorName = "А",
            NumberPair = 1,
            StartTime = new TimeOnly(startHour, startMinute),
            EndTime = new TimeOnly(endHour, endMinute)
        };
    }

    /// <summary>
    /// Создаёт набор временных интервалов с указанными ID.
    /// Каждый следующий интервал начинается после предыдущего.
    /// </summary>
    private static TimeSlot[] CreateDailyLimitTimeSlots(params int[] ids)
    {
        var startTime = new TimeOnly(8, 30);

        return ids.Select((id, index) =>
        {
            var start = startTime.AddMinutes(index * 90);

            return new TimeSlot
            {
                Id = id,
                Name = $"Тестовая пара {index + 1}",
                SectorName = "А",
                NumberPair = index + 1,
                StartTime = start,
                EndTime = start.AddMinutes(90)
            };
        }).ToArray();
    }

    #endregion

    #region Проверка пересечения временных интервалов

    [Fact]
    public void HasTimeOverlap_OverlappingIntervals_ReturnsTrue()
    {
        var date = new DateOnly(2026, 9, 1);

        var firstSlot = CreateSlot(8, 30, 10, 0);
        var secondSlot = CreateSlot(9, 30, 11, 0);

        var result = _constraints.HasTimeOverlap(
            date, firstSlot,
            date, secondSlot);

        Assert.True(result);
    }

    [Fact]
    public void HasTimeOverlap_NonOverlappingIntervals_ReturnsFalse()
    {
        var date = new DateOnly(2026, 9, 1);

        var firstSlot = CreateSlot(8, 30, 10, 0);
        var secondSlot = CreateSlot(10, 0, 11, 30);

        var result = _constraints.HasTimeOverlap(
            date, firstSlot,
            date, secondSlot);

        Assert.False(result);
    }

    [Fact]
    public void HasTimeOverlap_DifferentDates_ReturnsFalse()
    {
        var firstDate = new DateOnly(2026, 9, 1);
        var secondDate = new DateOnly(2026, 9, 2);

        var firstSlot = CreateSlot(8, 30, 10, 0);
        var secondSlot = CreateSlot(9, 30, 11, 0);

        var result = _constraints.HasTimeOverlap(
            firstDate, firstSlot,
            secondDate, secondSlot);

        Assert.False(result);
    }

    #endregion

    #region Проверка конфликтов групп

    [Fact]
    public void HasGroupConflict_SameGroupAndOverlappingTime_ReturnsTrue()
    {
        var date = new DateOnly(2026, 9, 1);

        var firstLesson = CreateLesson(
            1, GroupPart.WholeGroup, date);

        var secondLesson = CreateLesson(
            1, GroupPart.WholeGroup, date);

        var firstSlot = CreateSlot(8, 30, 10, 0);
        var secondSlot = CreateSlot(9, 30, 11, 0);

        var result = _constraints.HasGroupConflict(
            firstLesson, secondLesson, firstSlot, secondSlot);

        Assert.True(result);
    }

    [Fact]
    public void HasGroupConflict_DifferentGroups_ReturnsFalse()
    {
        var date = new DateOnly(2026, 9, 1);

        var firstLesson = CreateLesson(
            1, GroupPart.WholeGroup, date);

        var secondLesson = CreateLesson(
            2, GroupPart.WholeGroup, date);

        var firstSlot = CreateSlot(8, 30, 10, 0);
        var secondSlot = CreateSlot(9, 30, 11, 0);

        var result = _constraints.HasGroupConflict(
            firstLesson, secondLesson, firstSlot, secondSlot);

        Assert.False(result);
    }

    [Fact]
    public void HasGroupConflict_DifferentSubgroups_ReturnsFalse()
    {
        var date = new DateOnly(2026, 9, 1);

        var firstLesson = CreateLesson(
            1, GroupPart.FirstSubgroup, date);

        var secondLesson = CreateLesson(
            1, GroupPart.SecondSubgroup, date);

        var firstSlot = CreateSlot(8, 30, 10, 0);
        var secondSlot = CreateSlot(9, 30, 11, 0);

        var result = _constraints.HasGroupConflict(
            firstLesson, secondLesson, firstSlot, secondSlot);

        Assert.False(result);
    }

    [Fact]
    public void HasGroupConflict_WholeGroupAndSubgroup_ReturnsTrue()
    {
        var date = new DateOnly(2026, 9, 1);

        var firstLesson = CreateLesson(
            1, GroupPart.WholeGroup, date);

        var secondLesson = CreateLesson(
            1, GroupPart.FirstSubgroup, date);

        var firstSlot = CreateSlot(8, 30, 10, 0);
        var secondSlot = CreateSlot(9, 30, 11, 0);

        var result = _constraints.HasGroupConflict(
            firstLesson, secondLesson, firstSlot, secondSlot);

        Assert.True(result);
    }

    #endregion

    #region Проверка конфликтов преподавателей

    [Fact]
    public void HasTeacherConflict_SameTeacherAndOverlappingTime_ReturnsTrue()
    {
        var date = new DateOnly(2026, 9, 1);

        var firstLesson = CreateLesson(
            1, GroupPart.WholeGroup, date, teacherId: 1);

        var secondLesson = CreateLesson(
            2, GroupPart.WholeGroup, date, teacherId: 1);

        var firstSlot = CreateSlot(8, 30, 10, 0);
        var secondSlot = CreateSlot(9, 30, 11, 0);

        var result = _constraints.HasTeacherConflict(
            firstLesson, secondLesson, firstSlot, secondSlot);

        Assert.True(result);
    }

    [Fact]
    public void HasTeacherConflict_DifferentTeachers_ReturnsFalse()
    {
        var date = new DateOnly(2026, 9, 1);

        var firstLesson = CreateLesson(
            1, GroupPart.WholeGroup, date, teacherId: 1);

        var secondLesson = CreateLesson(
            2, GroupPart.WholeGroup, date, teacherId: 2);

        var firstSlot = CreateSlot(8, 30, 10, 0);
        var secondSlot = CreateSlot(9, 30, 11, 0);

        var result = _constraints.HasTeacherConflict(
            firstLesson, secondLesson, firstSlot, secondSlot);

        Assert.False(result);
    }

    [Fact]
    public void HasTeacherConflict_SameTeacherAndDifferentDates_ReturnsFalse()
    {
        var firstDate = new DateOnly(2026, 9, 1);
        var secondDate = new DateOnly(2026, 9, 2);

        var firstLesson = CreateLesson(
            1, GroupPart.WholeGroup, firstDate, teacherId: 1);

        var secondLesson = CreateLesson(
            2, GroupPart.WholeGroup, secondDate, teacherId: 1);

        var firstSlot = CreateSlot(8, 30, 10, 0);
        var secondSlot = CreateSlot(9, 30, 11, 0);

        var result = _constraints.HasTeacherConflict(
            firstLesson, secondLesson, firstSlot, secondSlot);

        Assert.False(result);
    }

    #endregion

    #region Проверка конфликтов аудиторий

    [Fact]
    public void HasRoomConflict_SameRoomAndOverlappingTime_ReturnsTrue()
    {
        var date = new DateOnly(2026, 9, 1);

        var firstLesson = CreateLesson(
            1, GroupPart.WholeGroup, date, roomId: 1);

        var secondLesson = CreateLesson(
            2, GroupPart.WholeGroup, date, roomId: 1);

        var firstSlot = CreateSlot(8, 30, 10, 0);
        var secondSlot = CreateSlot(9, 30, 11, 0);

        var result = _constraints.HasRoomConflict(
            firstLesson, secondLesson, firstSlot, secondSlot);

        Assert.True(result);
    }

    [Fact]
    public void HasRoomConflict_DifferentRooms_ReturnsFalse()
    {
        var date = new DateOnly(2026, 9, 1);

        var firstLesson = CreateLesson(
            1, GroupPart.WholeGroup, date, roomId: 1);

        var secondLesson = CreateLesson(
            2, GroupPart.WholeGroup, date, roomId: 2);

        var firstSlot = CreateSlot(8, 30, 10, 0);
        var secondSlot = CreateSlot(9, 30, 11, 0);

        var result = _constraints.HasRoomConflict(
            firstLesson, secondLesson, firstSlot, secondSlot);

        Assert.False(result);
    }

    [Fact]
    public void HasRoomConflict_SameRoomAndDifferentDates_ReturnsFalse()
    {
        var firstDate = new DateOnly(2026, 9, 1);
        var secondDate = new DateOnly(2026, 9, 2);

        var firstLesson = CreateLesson(
            1, GroupPart.WholeGroup, firstDate, roomId: 1);

        var secondLesson = CreateLesson(
            2, GroupPart.WholeGroup, secondDate, roomId: 1);

        var firstSlot = CreateSlot(8, 30, 10, 0);
        var secondSlot = CreateSlot(9, 30, 11, 0);

        var result = _constraints.HasRoomConflict(
            firstLesson, secondLesson, firstSlot, secondSlot);

        Assert.False(result);
    }

    #endregion

    #region Проверка вместимости аудиторий

    [Fact]
    public void HasRoomCapacityConflict_RoomCapacityIsEnough_ReturnsFalse()
    {
        var lesson = CreateLesson(
            1, GroupPart.WholeGroup, new DateOnly(2026, 9, 1));

        var group = new GroupInput
        {
            Id = 1,
            Name = "ИС-21",
            StudentCount = 25
        };

        var room = new RoomInput
        {
            Id = 1,
            Number = "101",
            Capacity = 30,
            RoomTypeId = 1
        };

        Assert.False(_constraints.HasRoomCapacityConflict(
            lesson, group, room));
    }

    [Fact]
    public void HasRoomCapacityConflict_StudentsExceedRoomCapacity_ReturnsTrue()
    {
        var lesson = CreateLesson(
            1, GroupPart.WholeGroup, new DateOnly(2026, 9, 1));

        var group = new GroupInput
        {
            Id = 1,
            Name = "ИС-21",
            StudentCount = 35
        };

        var room = new RoomInput
        {
            Id = 1,
            Number = "101",
            Capacity = 30,
            RoomTypeId = 1
        };

        Assert.True(_constraints.HasRoomCapacityConflict(
            lesson, group, room));
    }

    [Fact]
    public void HasRoomCapacityConflict_SubgroupFitsRoom_ReturnsFalse()
    {
        var lesson = CreateLesson(
            1, GroupPart.FirstSubgroup, new DateOnly(2026, 9, 1));

        var group = new GroupInput
        {
            Id = 1,
            Name = "ИС-21",
            StudentCount = 35
        };

        var room = new RoomInput
        {
            Id = 1,
            Number = "101",
            Capacity = 18,
            RoomTypeId = 1
        };

        Assert.False(_constraints.HasRoomCapacityConflict(
            lesson, group, room));
    }

    [Fact]
    public void HasRoomCapacityConflict_SubgroupExceedsRoomCapacity_ReturnsTrue()
    {
        var lesson = CreateLesson(
            1, GroupPart.FirstSubgroup, new DateOnly(2026, 9, 1));

        var group = new GroupInput
        {
            Id = 1,
            Name = "ИС-21",
            StudentCount = 35
        };

        var room = new RoomInput
        {
            Id = 1,
            Number = "101",
            Capacity = 17,
            RoomTypeId = 1
        };

        Assert.True(_constraints.HasRoomCapacityConflict(
            lesson, group, room));
    }

    [Fact]
    public void HasRoomCapacityConflict_StudentsEqualRoomCapacity_ReturnsFalse()
    {
        var lesson = CreateLesson(
            1, GroupPart.WholeGroup, new DateOnly(2026, 9, 1));

        var group = new GroupInput
        {
            Id = 1,
            Name = "ИС-21",
            StudentCount = 30
        };

        var room = new RoomInput
        {
            Id = 1,
            Number = "101",
            Capacity = 30,
            RoomTypeId = 1
        };

        Assert.False(_constraints.HasRoomCapacityConflict(
            lesson, group, room));
    }

    [Fact]
    public void HasRoomCapacityConflict_SecondSubgroupFitsRoom_ReturnsFalse()
    {
        var lesson = CreateLesson(
            1, GroupPart.SecondSubgroup, new DateOnly(2026, 9, 1));

        var group = new GroupInput
        {
            Id = 1,
            Name = "ИС-21",
            StudentCount = 35
        };

        var room = new RoomInput
        {
            Id = 1,
            Number = "101",
            Capacity = 17,
            RoomTypeId = 1
        };

        Assert.False(_constraints.HasRoomCapacityConflict(
            lesson, group, room));
    }

    #endregion

    #region Проверка распределения студентов по подгруппам

    [Fact]
    public void GetSubgroupStudentCount_OddGroup_ReturnsExtraStudentToFirst()
    {
        var group = new GroupInput
        {
            Id = 1,
            Name = "ИС-21",
            StudentCount = 21
        };

        Assert.Equal(11, _constraints.GetSubgroupStudentCount(
            group, GroupPart.FirstSubgroup));

        Assert.Equal(10, _constraints.GetSubgroupStudentCount(
            group, GroupPart.SecondSubgroup));
    }

    [Fact]
    public void GetSubgroupStudentCount_EvenGroup_ReturnsEqualCounts()
    {
        var group = new GroupInput
        {
            Id = 1,
            Name = "ИС-21",
            StudentCount = 20
        };

        Assert.Equal(10, _constraints.GetSubgroupStudentCount(
            group, GroupPart.FirstSubgroup));

        Assert.Equal(10, _constraints.GetSubgroupStudentCount(
            group, GroupPart.SecondSubgroup));
    }

    [Fact]
    public void GetSubgroupStudentCount_WholeGroup_ReturnsTotalCount()
    {
        var group = new GroupInput
        {
            Id = 1,
            Name = "ИС-21",
            StudentCount = 21
        };

        Assert.Equal(21, _constraints.GetSubgroupStudentCount(
            group, GroupPart.WholeGroup));
    }

    #endregion

    #region Проверка совместимости типов аудиторий

    [Theory]
    [InlineData(LessonType.Lecture, 1)]
    [InlineData(LessonType.Practice, 2)]
    [InlineData(LessonType.Practice, 3)]
    [InlineData(LessonType.Practice, 4)]
    [InlineData(LessonType.Course, 2)]
    [InlineData(LessonType.Course, 4)]
    public void HasRoomTypeConflict_CompatibleRoomType_ReturnsFalse(
        LessonType lessonType,
        int roomTypeId)
    {
        var lesson = CreateLesson(
            1,
            GroupPart.WholeGroup,
            new DateOnly(2026, 9, 1),
            type: lessonType);

        var room = new RoomInput
        {
            Id = 1,
            Number = "101",
            Capacity = 30,
            RoomTypeId = roomTypeId
        };

        Assert.False(_constraints.HasRoomTypeConflict(
            lesson, room));
    }

    [Theory]
    [InlineData(LessonType.Lecture, 2)]
    [InlineData(LessonType.Lecture, 3)]
    [InlineData(LessonType.Lecture, 4)]
    [InlineData(LessonType.Practice, 1)]
    [InlineData(LessonType.Course, 1)]
    [InlineData(LessonType.Course, 3)]
    public void HasRoomTypeConflict_IncompatibleRoomType_ReturnsTrue(
        LessonType lessonType,
        int roomTypeId)
    {
        var lesson = CreateLesson(
            1,
            GroupPart.WholeGroup,
            new DateOnly(2026, 9, 1),
            type: lessonType);

        var room = new RoomInput
        {
            Id = 1,
            Number = "101",
            Capacity = 30,
            RoomTypeId = roomTypeId
        };

        Assert.True(_constraints.HasRoomTypeConflict(
            lesson, room));
    }

    #endregion

    #region Проверка доступности преподавателей

    [Fact]
    public void HasTeacherAvailabilityConflict_NullAvailability_ReturnsFalse()
    {
        var lesson = CreateLesson(
            1, GroupPart.WholeGroup, new DateOnly(2026, 9, 1));

        var teacher = new TeacherInput
        {
            Id = 1,
            FullName = "Иванов Иван Иванович",
            MaxPairsPerDay = 4,
            AvailableTimeSlotIds = null,
            PreferredTimeSlotIds = []
        };

        Assert.False(_constraints.HasTeacherAvailabilityConflict(
            lesson, teacher));
    }

    [Fact]
    public void HasTeacherAvailabilityConflict_EmptyAvailability_ReturnsTrue()
    {
        var lesson = CreateLesson(
            1, GroupPart.WholeGroup, new DateOnly(2026, 9, 1));

        var teacher = new TeacherInput
        {
            Id = 1,
            FullName = "Иванов Иван Иванович",
            MaxPairsPerDay = 4,
            AvailableTimeSlotIds = [],
            PreferredTimeSlotIds = []
        };

        Assert.True(_constraints.HasTeacherAvailabilityConflict(
            lesson, teacher));
    }

    [Fact]
    public void HasTeacherAvailabilityConflict_SlotIsAvailable_ReturnsFalse()
    {
        var lesson = CreateLesson(
            1, GroupPart.WholeGroup, new DateOnly(2026, 9, 1));

        var teacher = new TeacherInput
        {
            Id = 1,
            FullName = "Иванов Иван Иванович",
            MaxPairsPerDay = 4,
            AvailableTimeSlotIds = [1, 2, 3],
            PreferredTimeSlotIds = []
        };

        Assert.False(_constraints.HasTeacherAvailabilityConflict(
            lesson, teacher));
    }

    [Fact]
    public void HasTeacherAvailabilityConflict_SlotIsNotAvailable_ReturnsTrue()
    {
        var lesson = CreateLesson(
            1, GroupPart.WholeGroup, new DateOnly(2026, 9, 1));

        var teacher = new TeacherInput
        {
            Id = 1,
            FullName = "Иванов Иван Иванович",
            MaxPairsPerDay = 4,
            AvailableTimeSlotIds = [2, 3],
            PreferredTimeSlotIds = []
        };

        Assert.True(_constraints.HasTeacherAvailabilityConflict(
            lesson, teacher));
    }

    #endregion

    #region Проверка дневного ограничения преподавателей

    [Fact]
    public void HasTeacherDailyLimitConflict_LimitNotReached_ReturnsFalse()
    {
        var date = new DateOnly(2026, 9, 1);

        var teacher = new TeacherInput
        {
            Id = 1,
            FullName = "Иванов Иван Иванович",
            MaxPairsPerDay = 3,
            AvailableTimeSlotIds = null,
            PreferredTimeSlotIds = []
        };

        var scheduledLessons = new[]
        {
        CreateLesson(1, GroupPart.WholeGroup, date, timeSlotId: 1),
        CreateLesson(2, GroupPart.WholeGroup, date, timeSlotId: 2)
    };

        var lesson = CreateLesson(
            3, GroupPart.WholeGroup, date, timeSlotId: 3);

        var timeSlots = CreateDailyLimitTimeSlots(1, 2, 3);

        Assert.False(_constraints.HasTeacherDailyLimitConflict(
            lesson, teacher, scheduledLessons, timeSlots));
    }

    [Fact]
    public void HasTeacherDailyLimitConflict_LimitExceeded_ReturnsTrue()
    {
        var date = new DateOnly(2026, 9, 1);

        var teacher = new TeacherInput
        {
            Id = 1,
            FullName = "Иванов Иван Иванович",
            MaxPairsPerDay = 3,
            AvailableTimeSlotIds = null,
            PreferredTimeSlotIds = []
        };

        var scheduledLessons = new[]
        {
        CreateLesson(1, GroupPart.WholeGroup, date, timeSlotId: 1),
        CreateLesson(2, GroupPart.WholeGroup, date, timeSlotId: 2),
        CreateLesson(3, GroupPart.WholeGroup, date, timeSlotId: 3)
    };

        var lesson = CreateLesson(
            4, GroupPart.WholeGroup, date, timeSlotId: 4);

        var timeSlots = CreateDailyLimitTimeSlots(1, 2, 3, 4);

        Assert.True(_constraints.HasTeacherDailyLimitConflict(
            lesson, teacher, scheduledLessons, timeSlots));
    }

    [Fact]
    public void HasTeacherDailyLimitConflict_DifferentDates_ReturnsFalse()
    {
        var firstDate = new DateOnly(2026, 9, 1);
        var secondDate = new DateOnly(2026, 9, 2);

        var teacher = new TeacherInput
        {
            Id = 1,
            FullName = "Иванов Иван Иванович",
            MaxPairsPerDay = 1,
            AvailableTimeSlotIds = null,
            PreferredTimeSlotIds = []
        };

        var scheduledLessons = new[]
        {
        CreateLesson(1, GroupPart.WholeGroup, firstDate, timeSlotId: 1),
        CreateLesson(2, GroupPart.WholeGroup, firstDate, timeSlotId: 2)
    };

        var lesson = CreateLesson(
            3, GroupPart.WholeGroup, secondDate, timeSlotId: 3);

        var timeSlots = CreateDailyLimitTimeSlots(1, 2, 3);

        Assert.False(_constraints.HasTeacherDailyLimitConflict(
            lesson, teacher, scheduledLessons, timeSlots));
    }

    [Fact]
    public void HasTeacherDailyLimitConflict_DifferentTeachers_ReturnsFalse()
    {
        var date = new DateOnly(2026, 9, 1);

        var teacher = new TeacherInput
        {
            Id = 1,
            FullName = "Иванов Иван Иванович",
            MaxPairsPerDay = 1,
            AvailableTimeSlotIds = null,
            PreferredTimeSlotIds = []
        };

        var scheduledLessons = new[]
        {
        CreateLesson(1, GroupPart.WholeGroup, date, teacherId: 2, timeSlotId: 1),
        CreateLesson(2, GroupPart.WholeGroup, date, teacherId: 2, timeSlotId: 2)
    };

        var lesson = CreateLesson(
            3, GroupPart.WholeGroup, date, teacherId: 1, timeSlotId: 3);

        var timeSlots = CreateDailyLimitTimeSlots(1, 2, 3);

        Assert.False(_constraints.HasTeacherDailyLimitConflict(
            lesson, teacher, scheduledLessons, timeSlots));
    }

    [Fact]
    public void HasTeacherDailyLimitConflict_DuplicateTimeSlots_CountsOnce()
    {
        var date = new DateOnly(2026, 9, 1);

        var teacher = new TeacherInput
        {
            Id = 1,
            FullName = "Иванов Иван Иванович",
            MaxPairsPerDay = 2,
            AvailableTimeSlotIds = null,
            PreferredTimeSlotIds = []
        };

        var scheduledLessons = new[]
        {
        CreateLesson(1, GroupPart.FirstSubgroup, date, timeSlotId: 1),
        CreateLesson(1, GroupPart.SecondSubgroup, date, timeSlotId: 1)
    };

        var lesson = CreateLesson(
            2, GroupPart.WholeGroup, date, timeSlotId: 2);

        var timeSlots = CreateDailyLimitTimeSlots(1, 2);

        Assert.False(_constraints.HasTeacherDailyLimitConflict(
            lesson, teacher, scheduledLessons, timeSlots));
    }

    [Fact]
    public void HasTeacherDailyLimitConflict_DifferentIdsWithSameTime_CountsOnce()
    {
        var date = new DateOnly(2026, 9, 1);

        var teacher = new TeacherInput
        {
            Id = 1,
            FullName = "Иванов Иван Иванович",
            MaxPairsPerDay = 1,
            AvailableTimeSlotIds = null,
            PreferredTimeSlotIds = []
        };

        var scheduledLessons = new[]
        {
            CreateLesson(1, GroupPart.WholeGroup, date, timeSlotId: 1)
        };

        var lesson = CreateLesson(
            2, GroupPart.WholeGroup, date, timeSlotId: 7);

        var timeSlots = new[]
        {
            CreateSlot(8, 30, 10, 0, id: 1),
            CreateSlot(8, 30, 10, 0, id: 7)
        };

        Assert.False(_constraints.HasTeacherDailyLimitConflict(
            lesson, teacher, scheduledLessons, timeSlots));
    }

    #endregion

    #region Проверка связи преподавателя с соответствующей группой и дисциплиной 

    [Fact]
    public void HasTeacherAssignmentConflict_MatchingAssignment_ReturnsFalse()
    {
        var lesson = CreateLesson(
            groupId: 1,
            groupPart: GroupPart.WholeGroup,
            date: new DateOnly(2026, 9, 7),
            teacherId: 1);

        var assignment = new TeacherSubjectInput
        {
            Id = 1,
            TeacherId = 1,
            GroupId = 1,
            DisciplineId = 1,
            LectureHours = 2,
            PracticeHours = 0,
            CourseHours = 0
        };

        bool result = _constraints.HasTeacherAssignmentConflict(lesson, assignment);

        Assert.False(result);
    }

    [Fact]
    public void HasTeacherAssignmentConflict_DifferentTeacher_ReturnsTrue()
    {
        var lesson = CreateLesson(
            groupId: 1,
            groupPart: GroupPart.WholeGroup,
            date: new DateOnly(2026, 9, 7),
            teacherId: 1);

        var assignment = new TeacherSubjectInput
        {
            Id = 1,
            TeacherId = 2,
            GroupId = 1,
            DisciplineId = 1,
            LectureHours = 2,
            PracticeHours = 0,
            CourseHours = 0
        };

        bool result = _constraints.HasTeacherAssignmentConflict(lesson, assignment);

        Assert.True(result);
    }

    [Fact]
    public void HasTeacherAssignmentConflict_DifferentGroup_ReturnsTrue()
    {
        var lesson = CreateLesson(
            groupId: 1,
            groupPart: GroupPart.WholeGroup,
            date: new DateOnly(2026, 9, 7));

        var assignment = new TeacherSubjectInput
        {
            Id = 1,
            TeacherId = 1,
            GroupId = 2,
            DisciplineId = 1,
            LectureHours = 2,
            PracticeHours = 0,
            CourseHours = 0
        };

        bool result = _constraints.HasTeacherAssignmentConflict(lesson, assignment);

        Assert.True(result);
    }

    [Fact]
    public void HasTeacherAssignmentConflict_DifferentDiscipline_ReturnsTrue()
    {
        var lesson = CreateLesson(
            groupId: 1,
            groupPart: GroupPart.WholeGroup,
            date: new DateOnly(2026, 9, 7));

        var assignment = new TeacherSubjectInput
        {
            Id = 1,
            TeacherId = 1,
            GroupId = 1,
            DisciplineId = 2,
            LectureHours = 2,
            PracticeHours = 0,
            CourseHours = 0
        };

        bool result = _constraints.HasTeacherAssignmentConflict(lesson, assignment);

        Assert.True(result);
    }
    #endregion

    #region Проверка количества пар у группы в день

    [Fact]
    public void HasGroupDailyLimitConflict_LimitNotReached_ReturnsFalse()
    {
        var date = new DateOnly(2026, 9, 7);

        var lesson = CreateLesson(
            groupId: 1,
            groupPart: GroupPart.WholeGroup,
            date: date,
            timeSlotId: 5);

        var scheduledLessons = Enumerable.Range(1, 4)
            .Select(slotId => CreateLesson(
                groupId: 1,
                groupPart: GroupPart.WholeGroup,
                date: date,
                timeSlotId: slotId))
            .ToList();

        var timeSlots = CreateDailyLimitTimeSlots(1, 2, 3, 4, 5);

        bool result = _constraints.HasGroupDailyLimitConflict(
            lesson, scheduledLessons, timeSlots);

        Assert.False(result);
    }

    [Fact]
    public void HasGroupDailyLimitConflict_LimitExceeded_ReturnsTrue()
    {
        var date = new DateOnly(2026, 9, 7);

        var lesson = CreateLesson(
            groupId: 1,
            groupPart: GroupPart.WholeGroup,
            date: date,
            timeSlotId: 6);

        var scheduledLessons = Enumerable.Range(1, 5)
            .Select(slotId => CreateLesson(
                groupId: 1,
                groupPart: GroupPart.WholeGroup,
                date: date,
                timeSlotId: slotId))
            .ToList();

        var timeSlots = CreateDailyLimitTimeSlots(1, 2, 3, 4, 5, 6);

        bool result = _constraints.HasGroupDailyLimitConflict(
            lesson, scheduledLessons, timeSlots);

        Assert.True(result);
    }

    [Fact]
    public void HasGroupDailyLimitConflict_DifferentDate_DoesNotCountLessons()
    {
        var lesson = CreateLesson(
            groupId: 1,
            groupPart: GroupPart.WholeGroup,
            date: new DateOnly(2026, 9, 8),
            timeSlotId: 1);

        var scheduledLessons = Enumerable.Range(1, 5)
            .Select(slotId => CreateLesson(
                groupId: 1,
                groupPart: GroupPart.WholeGroup,
                date: new DateOnly(2026, 9, 7),
                timeSlotId: slotId))
            .ToList();

        var timeSlots = CreateDailyLimitTimeSlots(1, 2, 3, 4, 5);

        bool result = _constraints.HasGroupDailyLimitConflict(
            lesson, scheduledLessons, timeSlots);

        Assert.False(result);
    }

    [Fact]
    public void HasGroupDailyLimitConflict_DifferentGroup_DoesNotCountLessons()
    {
        var date = new DateOnly(2026, 9, 7);

        var lesson = CreateLesson(
            groupId: 1,
            groupPart: GroupPart.WholeGroup,
            date: date,
            timeSlotId: 1);

        var scheduledLessons = Enumerable.Range(1, 5)
            .Select(slotId => CreateLesson(
                groupId: 2,
                groupPart: GroupPart.WholeGroup,
                date: date,
                timeSlotId: slotId))
            .ToList();

        var timeSlots = CreateDailyLimitTimeSlots(1, 2, 3, 4, 5);

        bool result = _constraints.HasGroupDailyLimitConflict(
            lesson, scheduledLessons, timeSlots);

        Assert.False(result);
    }

    [Fact]
    public void HasGroupDailyLimitConflict_DifferentIdsWithSameTime_CountsOnce()
    {
        var date = new DateOnly(2026, 9, 7);

        var lesson = CreateLesson(
            groupId: 1,
            groupPart: GroupPart.WholeGroup,
            date: date,
            timeSlotId: 7);

        var scheduledLessons = Enumerable.Range(0, 5)
            .Select(_ => CreateLesson(
                groupId: 1,
                groupPart: GroupPart.WholeGroup,
                date: date,
                timeSlotId: 1))
            .ToList();

        var timeSlots = new[]
        {
            CreateSlot(8, 30, 10, 0, id: 1),
            CreateSlot(8, 30, 10, 0, id: 7)
        };

        bool result = _constraints.HasGroupDailyLimitConflict(
            lesson, scheduledLessons, timeSlots);

        Assert.False(result);
    }

    [Fact]
    public void HasGroupDisciplineDailyLimitConflict_LimitNotReached_ReturnsFalse()
    {
        var date = new DateOnly(2026, 9, 7);

        var lesson = CreateLesson(
            groupId: 1,
            groupPart: GroupPart.WholeGroup,
            date: date,
            disciplineId: 1,
            timeSlotId: 3);

        var scheduledLessons = Enumerable.Range(1, 2)
            .Select(slotId => CreateLesson(
                groupId: 1,
                groupPart: GroupPart.WholeGroup,
                date: date,
                disciplineId: 1,
                timeSlotId: slotId))
            .ToList();

        var timeSlots = CreateDailyLimitTimeSlots(1, 2, 3);

        bool result = _constraints.HasGroupDisciplineDailyLimitConflict(
            lesson, scheduledLessons, timeSlots);

        Assert.False(result);
    }

    [Fact]
    public void HasGroupDisciplineDailyLimitConflict_LimitExceeded_ReturnsTrue()
    {
        var date = new DateOnly(2026, 9, 7);

        var lesson = CreateLesson(
            groupId: 1,
            groupPart: GroupPart.WholeGroup,
            date: date,
            disciplineId: 1,
            timeSlotId: 4);

        var scheduledLessons = Enumerable.Range(1, 3)
            .Select(slotId => CreateLesson(
                groupId: 1,
                groupPart: GroupPart.WholeGroup,
                date: date,
                disciplineId: 1,
                timeSlotId: slotId))
            .ToList();

        var timeSlots = CreateDailyLimitTimeSlots(1, 2, 3, 4);

        bool result = _constraints.HasGroupDisciplineDailyLimitConflict(
            lesson, scheduledLessons, timeSlots);

        Assert.True(result);
    }

    [Fact]
    public void HasGroupDisciplineDailyLimitConflict_DifferentDiscipline_DoesNotCountLessons()
    {
        var date = new DateOnly(2026, 9, 7);

        var lesson = CreateLesson(
            groupId: 1,
            groupPart: GroupPart.WholeGroup,
            date: date,
            disciplineId: 1,
            timeSlotId: 4);

        var scheduledLessons = Enumerable.Range(1, 3)
            .Select(slotId => CreateLesson(
                groupId: 1,
                groupPart: GroupPart.WholeGroup,
                date: date,
                disciplineId: 2,
                timeSlotId: slotId))
            .ToList();

        var timeSlots = CreateDailyLimitTimeSlots(1, 2, 3, 4);

        bool result = _constraints.HasGroupDisciplineDailyLimitConflict(
            lesson, scheduledLessons, timeSlots);

        Assert.False(result);
    }

    [Fact]
    public void HasGroupDisciplineDailyLimitConflict_DifferentGroup_DoesNotCountLessons()
    {
        var date = new DateOnly(2026, 9, 7);

        var lesson = CreateLesson(
            groupId: 1,
            groupPart: GroupPart.WholeGroup,
            date: date,
            disciplineId: 1,
            timeSlotId: 4);

        var scheduledLessons = Enumerable.Range(1, 3)
            .Select(slotId => CreateLesson(
                groupId: 2,
                groupPart: GroupPart.WholeGroup,
                date: date,
                disciplineId: 1,
                timeSlotId: slotId))
            .ToList();

        var timeSlots = CreateDailyLimitTimeSlots(1, 2, 3, 4);

        bool result = _constraints.HasGroupDisciplineDailyLimitConflict(
            lesson, scheduledLessons, timeSlots);

        Assert.False(result);
    }

    [Fact]
    public void HasGroupDisciplineDailyLimitConflict_DifferentDate_DoesNotCountLessons()
    {
        var lesson = CreateLesson(
            groupId: 1,
            groupPart: GroupPart.WholeGroup,
            date: new DateOnly(2026, 9, 8),
            disciplineId: 1,
            timeSlotId: 4);

        var scheduledLessons = Enumerable.Range(1, 3)
            .Select(slotId => CreateLesson(
                groupId: 1,
                groupPart: GroupPart.WholeGroup,
                date: new DateOnly(2026, 9, 7),
                disciplineId: 1,
                timeSlotId: slotId))
            .ToList();

        var timeSlots = CreateDailyLimitTimeSlots(1, 2, 3, 4);

        bool result = _constraints.HasGroupDisciplineDailyLimitConflict(
            lesson, scheduledLessons, timeSlots);

        Assert.False(result);
    }

    [Fact]
    public void HasGroupDisciplineDailyLimitConflict_DifferentIdsWithSameTime_CountsOnce()
    {
        var date = new DateOnly(2026, 9, 7);

        var lesson = CreateLesson(
            groupId: 1,
            groupPart: GroupPart.WholeGroup,
            date: date,
            disciplineId: 1,
            timeSlotId: 7);

        var scheduledLessons = Enumerable.Range(0, 4)
            .Select(_ => CreateLesson(
                groupId: 1,
                groupPart: GroupPart.WholeGroup,
                date: date,
                disciplineId: 1,
                timeSlotId: 1))
            .ToList();

        var timeSlots = new[]
        {
            CreateSlot(8, 30, 10, 0, id: 1),
            CreateSlot(8, 30, 10, 0, id: 7)
        };

        bool result = _constraints.HasGroupDisciplineDailyLimitConflict(
            lesson, scheduledLessons, timeSlots);

        Assert.False(result);
    }

    [Fact]
    public void HasGroupDailyLimitConflict_DifferentSubgroupsInSameSlot_CountsOnce()
    {
        var date = new DateOnly(2026, 9, 7);

        var lesson = CreateLesson(
            1, GroupPart.SecondSubgroup, date, timeSlotId: 2);

        var scheduledLessons = new[]
        {
        CreateLesson(1, GroupPart.FirstSubgroup, date, timeSlotId: 1),
        CreateLesson(1, GroupPart.SecondSubgroup, date, timeSlotId: 1)
    };

        var timeSlots = CreateDailyLimitTimeSlots(1, 2);

        Assert.False(_constraints.HasGroupDailyLimitConflict(
            lesson, scheduledLessons, timeSlots));
    }


    [Fact]
    public void HasGroupDisciplineDailyLimitConflict_DuplicateTimeSlots_CountsOnce()
    {
        var date = new DateOnly(2026, 9, 7);

        var lesson = CreateLesson(
            1, GroupPart.WholeGroup, date,
            disciplineId: 1, timeSlotId: 7);

        var scheduledLessons = new[]
        {
        CreateLesson(1, GroupPart.WholeGroup, date,
            disciplineId: 1, timeSlotId: 1),
        CreateLesson(1, GroupPart.WholeGroup, date,
            disciplineId: 1, timeSlotId: 1),
        CreateLesson(1, GroupPart.WholeGroup, date,
            disciplineId: 1, timeSlotId: 2)
    };

        var timeSlots = new[]
        {
        CreateSlot(8, 30, 10, 0, id: 1),
        CreateSlot(10, 0, 11, 30, id: 2),
        CreateSlot(8, 30, 10, 0, id: 7)
    };

        Assert.False(_constraints.HasGroupDisciplineDailyLimitConflict(
            lesson, scheduledLessons, timeSlots));
    }

    #endregion

    #region Проверка учебных дней и границ семестра

    [Theory]
    [InlineData(DayOfWeek.Monday, false)]
    [InlineData(DayOfWeek.Tuesday, false)]
    [InlineData(DayOfWeek.Wednesday, false)]
    [InlineData(DayOfWeek.Thursday, false)]
    [InlineData(DayOfWeek.Friday, false)]
    [InlineData(DayOfWeek.Saturday, false)]
    [InlineData(DayOfWeek.Sunday, true)]
    public void HasInvalidStudyDay_ReturnsExpectedResult(
        DayOfWeek dayOfWeek,
        bool expected)
    {
        var date = new DateOnly(2026, 9, 7);

        while (date.DayOfWeek != dayOfWeek)
            date = date.AddDays(1);

        bool result = _constraints.HasInvalidStudyDay(date);

        Assert.Equal(expected, result);
    }

    [Fact]
    public void IsOutsideSemester_DateBeforeSemester_ReturnsTrue()
    {
        var lesson = CreateLesson(
            groupId: 1,
            groupPart: GroupPart.WholeGroup,
            date: new DateOnly(2026, 9, 6));

        bool result = _constraints.IsOutsideSemester(
            lesson,
            new DateOnly(2026, 9, 7),
            new DateOnly(2026, 12, 31));

        Assert.True(result);
    }

    [Fact]
    public void IsOutsideSemester_DateAfterSemester_ReturnsTrue()
    {
        var lesson = CreateLesson(
            groupId: 1,
            groupPart: GroupPart.WholeGroup,
            date: new DateOnly(2027, 1, 1));

        bool result = _constraints.IsOutsideSemester(
            lesson,
            new DateOnly(2026, 9, 7),
            new DateOnly(2026, 12, 31));

        Assert.True(result);
    }

    [Theory]
    [InlineData(2026, 9, 7)]
    [InlineData(2026, 12, 31)]
    [InlineData(2026, 11, 15)]
    public void IsOutsideSemester_DateInsideOrOnSemesterBoundary_ReturnsFalse(
        int year,
        int month,
        int day)
    {
        var lesson = CreateLesson(
            groupId: 1,
            groupPart: GroupPart.WholeGroup,
            date: new DateOnly(year, month, day));

        bool result = _constraints.IsOutsideSemester(
            lesson,
            new DateOnly(2026, 9, 7),
            new DateOnly(2026, 12, 31));

        Assert.False(result);
    }

    #endregion
}
