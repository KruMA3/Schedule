using ScheduleGenerator.Constraints;
using ScheduleGenerator.Models;
using ScheduleGenerator.Models.Input;
using ScheduleGenerator.Models.Internal;
using ScheduleGenerator.Preparation;

namespace ScheduleGenerator.Test.Preparation;

/// <summary>
/// Содержит тесты для проверки подбора аудиторий.
/// </summary>
public sealed class LessonRoomCandidatePreparationServiceTests
{
    private readonly LessonRoomCandidatePreparationService _service =
        new(new HardConstraints());

    #region Prepare — подбор подходящих аудиторий

    [Fact]
    public void Prepare_ValidInput_ReturnsCompatibleRooms()
    {
        var candidates = new List<LessonCandidate>
        {
            CreateCandidate()
        };

        var groups = new List<GroupInput>
        {
            CreateGroup(studentCount: 25)
        };

        var rooms = new List<RoomInput>
        {
            CreateRoom(id: 1, capacity: 20, roomTypeId: 2),
            CreateRoom(id: 2, capacity: 30, roomTypeId: 2),
            CreateRoom(id: 3, capacity: 40, roomTypeId: 2)
        };

        var result = _service.Prepare(candidates, groups, rooms);

        Assert.Equal(2, result.Count);
        Assert.DoesNotContain(result, x => x.Room.Id == 1);
    }

    [Fact]
    public void Prepare_RoomHasIncompatibleType_ExcludesRoom()
    {
        var candidates = new List<LessonCandidate>
        {
            CreateCandidate(LessonType.Practice)
        };

        var groups = new List<GroupInput>
        {
            CreateGroup(studentCount: 20)
        };

        var rooms = new List<RoomInput>
        {
            CreateRoom(id: 1, capacity: 30, roomTypeId: 1),
            CreateRoom(id: 2, capacity: 30, roomTypeId: 2)
        };

        var result = _service.Prepare(candidates, groups, rooms);

        Assert.Single(result);
        Assert.Equal(2, result[0].Room.Id);
    }

    [Fact]
    public void Prepare_RoomHasInsufficientCapacity_ExcludesRoom()
    {
        var candidates = new List<LessonCandidate>
        {
            CreateCandidate()
        };

        var groups = new List<GroupInput>
        {
            CreateGroup(studentCount: 30)
        };

        var rooms = new List<RoomInput>
        {
            CreateRoom(id: 1, capacity: 29, roomTypeId: 2),
            CreateRoom(id: 2, capacity: 30, roomTypeId: 2)
        };

        var result = _service.Prepare(candidates, groups, rooms);

        Assert.Single(result);
        Assert.Equal(2, result[0].Room.Id);
    }

    [Fact]
    public void Prepare_MultipleCandidates_CreatesOptionsForEachCandidate()
    {
        var candidates = new List<LessonCandidate>
        {
            CreateCandidate(),
            CreateCandidate(date: new DateOnly(2026, 9, 8))
        };

        var groups = new List<GroupInput>
        {
            CreateGroup(studentCount: 20)
        };

        var rooms = new List<RoomInput>
        {
            CreateRoom(id: 1, capacity: 30, roomTypeId: 2),
            CreateRoom(id: 2, capacity: 40, roomTypeId: 2)
        };

        var result = _service.Prepare(candidates, groups, rooms);

        Assert.Equal(4, result.Count);
    }

    [Fact]
    public void Prepare_NoSuitableRooms_ReturnsEmptyList()
    {
        var candidates = new List<LessonCandidate>
        {
            CreateCandidate()
        };

        var groups = new List<GroupInput>
        {
            CreateGroup(studentCount: 30)
        };

        var rooms = new List<RoomInput>
        {
            CreateRoom(id: 1, capacity: 20, roomTypeId: 1)
        };

        var result = _service.Prepare(candidates, groups, rooms);

        Assert.Empty(result);
    }

    #endregion

    #region Prepare — обработка пустых и некорректных данных

    [Fact]
    public void Prepare_EmptyCandidates_ReturnsEmptyList()
    {
        var result = _service.Prepare(
            new List<LessonCandidate>(),
            new List<GroupInput>(),
            new List<RoomInput>());

        Assert.Empty(result);
    }

    [Fact]
    public void Prepare_EmptyRooms_ReturnsEmptyList()
    {
        var result = _service.Prepare(
            new List<LessonCandidate> { CreateCandidate() },
            new List<GroupInput> { CreateGroup(20) },
            new List<RoomInput>());

        Assert.Empty(result);
    }

    [Fact]
    public void Prepare_CandidatesIsNull_ThrowsArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(() =>
            _service.Prepare(
                null!,
                new List<GroupInput>(),
                new List<RoomInput>()));
    }

    [Fact]
    public void Prepare_GroupsIsNull_ThrowsArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(() =>
            _service.Prepare(
                new List<LessonCandidate>(),
                null!,
                new List<RoomInput>()));
    }

    [Fact]
    public void Prepare_RoomsIsNull_ThrowsArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(() =>
            _service.Prepare(
                new List<LessonCandidate>(),
                new List<GroupInput>(),
                null!));
    }

    [Fact]
    public void Prepare_GroupDoesNotExist_ThrowsArgumentException()
    {
        Assert.Throws<ArgumentException>(() =>
            _service.Prepare(
                new List<LessonCandidate> { CreateCandidate() },
                new List<GroupInput>(),
                new List<RoomInput>()));
    }

    #endregion

    #region Вспомогательные методы

    private static LessonCandidate CreateCandidate(
        LessonType type = LessonType.Practice,
        DateOnly? date = null)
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
                    Type = type,
                    DurationAcademicHours = 2
                },
                WeekNumber = 1
            },
            Date = date ?? new DateOnly(2026, 9, 7),
            TimeSlot = new TimeSlot
            {
                Id = 1,
                Name = "Первая пара",
                SectorName = "А",
                NumberPair = 1,
                StartTime = new TimeOnly(8, 30),
                EndTime = new TimeOnly(10, 0)
            }
        };
    }

    private static GroupInput CreateGroup(int studentCount)
    {
        return new GroupInput
        {
            Id = 1,
            Name = "ИСП-23-1",
            StudentCount = studentCount
        };
    }

    private static RoomInput CreateRoom(
        int id,
        int capacity,
        int roomTypeId)
    {
        return new RoomInput
        {
            Id = id,
            Number = $"Аудитория {id}",
            Capacity = capacity,
            RoomTypeId = roomTypeId
        };
    }

    #endregion
}