
using ScheduleGenerator.Calendar;
using ScheduleGenerator.Constraints;
using ScheduleGenerator.Generation;
using ScheduleGenerator.Models;
using ScheduleGenerator.Models.Input;
using ScheduleGenerator.Models.Internal;
using ScheduleGenerator.Models.Output;
using ScheduleGenerator.Optimization;
using ScheduleGenerator.Validation;

namespace ScheduleGenerator.Test.Generation;

/// <summary>
/// Содержит тесты для проверки размещения занятий
/// с использованием поиска с возвратом.
/// </summary>
public sealed class SchedulePlacementServiceTests
{
    private readonly HardConstraints _constraints = new();

    #region Проверка успешного размещения

    [Fact]
    public void Generate_AllTasksCanBePlaced_ReturnsSuccess()
    {
        var data = CreateTestData();

        var service = CreateService();

        var result = service.Generate(
            data.Request,
            data.Preparation);

        Assert.Equal(GenerationStatus.Success, result.Status);
        Assert.Equal(2, result.Lessons.Count);
        Assert.Empty(result.Conflicts);
        Assert.Empty(result.UnplacedTasks);
        Assert.Empty(result.Warnings);
    }

    [Fact]
    public void Generate_TasksHaveDifferentGroupsAndTeachers_ReturnsSuccess()
    {
        var data = CreateTestData();

        var service = CreateService();

        var result = service.Generate(
            data.Request,
            data.Preparation);

        Assert.Equal(GenerationStatus.Success, result.Status);
        Assert.Equal(2, result.Lessons.Count);
        Assert.Empty(result.UnplacedTasks);

        Assert.Contains(result.Lessons,
            lesson => lesson.GroupId == 1 && lesson.TeacherId == 1);

        Assert.Contains(result.Lessons,
            lesson => lesson.GroupId == 2 && lesson.TeacherId == 2);
    }

    #endregion

    #region Проверка частичного размещения

    [Fact]
    public void Generate_OneTaskHasNoCandidates_ReturnsFailed()
    {
        var data = CreateTestData(
            includeSecondCandidate: false);

        var service = CreateService();

        var result = service.Generate(
            data.Request,
            data.Preparation);

        Assert.Equal(GenerationStatus.Failed, result.Status);
        Assert.Single(result.Lessons);
        Assert.Single(result.UnplacedTasks);

        Assert.Contains(result.Conflicts,
            conflict => conflict.Code == "NoPlacementCandidates");

        var unplacedTask = Assert.Single(result.UnplacedTasks);

        Assert.Equal(2, unplacedTask.WeeklyTaskId);
        Assert.Equal(1, unplacedTask.WeekNumber);
        Assert.Equal(2, unplacedTask.GroupId);
        Assert.Equal(2, unplacedTask.TeacherId);
        Assert.Equal(1, unplacedTask.DisciplineId);
        Assert.Equal(LessonType.Practice, unplacedTask.Type);
        Assert.Equal(GroupPart.WholeGroup, unplacedTask.GroupPart);
        Assert.Equal(2, unplacedTask.DurationAcademicHours);
    }

    [Fact]
    public void Generate_CannotPlaceAllTasks_PreservesBestPartialResult()
    {
        var data = CreateTestData();

        var firstTask = CreateWeeklyTask(
            id: 1,
            teacherId: 1,
            groupId: 1);

        var secondTask = CreateWeeklyTask(
            id: 2,
            teacherId: 1,
            groupId: 1);

        var firstCandidate = CreateRoomCandidate(
            firstTask,
            data.TimeSlots[0],
            data.Rooms[0]);

        var secondCandidate = CreateRoomCandidate(
            firstTask,
            data.TimeSlots[0],
            data.Rooms[1]);

        var thirdCandidate = CreateRoomCandidate(
            secondTask,
            data.TimeSlots[0],
            data.Rooms[1]);

        var preparation = CopyPreparation(
            data.Preparation,
            weeklyTasks: new[] { firstTask, secondTask },
            roomCandidates: new[]
            {
                firstCandidate,
                secondCandidate,
                thirdCandidate
            });

        var service = CreateService();

        var result = service.Generate(
            data.Request,
            preparation);

        Assert.Equal(GenerationStatus.Failed, result.Status);
        Assert.Single(result.Lessons);

        var unplacedTask = Assert.Single(result.UnplacedTasks);

        Assert.Equal(1, unplacedTask.WeeklyTaskId);
        Assert.Equal(1, unplacedTask.GroupId);
        Assert.Equal(1, unplacedTask.TeacherId);

        Assert.Contains(result.Conflicts,
            conflict => conflict.Code == "NoValidPlacement");
    }

    #endregion

    #region Проверка неуспешного размещения

    [Fact]
    public void Generate_CandidateIsOnSunday_ReturnsFailed()
    {
        var data = CreateTestData(
            includeSecondCandidate: false);

        var invalidCandidate = CreateRoomCandidate(
            data.Preparation.WeeklyTasks[0],
            data.TimeSlots[0],
            data.Rooms[0],
            new DateOnly(2026, 9, 6));

        var preparation = CopyPreparation(
            data.Preparation,
            roomCandidates: new[] { invalidCandidate });

        var service = CreateService();

        var result = service.Generate(
            data.Request,
            preparation);

        Assert.Equal(GenerationStatus.Failed, result.Status);
        Assert.Empty(result.Lessons);
        Assert.Equal(2, result.UnplacedTasks.Count);

        Assert.Contains(result.Conflicts,
            conflict => conflict.Code == "NoValidPlacement");

        Assert.Contains(result.Conflicts,
            conflict => conflict.Code == "NoPlacementCandidates");
    }

    [Fact]
    public void Generate_NoCandidatesForAnyTask_ReturnsFailed()
    {
        var data = CreateTestData();

        var preparation = CopyPreparation(
            data.Preparation,
            roomCandidates: Array.Empty<LessonRoomCandidate>());

        var service = CreateService();

        var result = service.Generate(
            data.Request,
            preparation);

        Assert.Equal(GenerationStatus.Failed, result.Status);
        Assert.Empty(result.Lessons);
        Assert.Equal(2, result.UnplacedTasks.Count);
        Assert.Equal(2, result.Conflicts.Count);

        Assert.All(result.Conflicts,
            conflict => Assert.Equal(
                "NoPlacementCandidates",
                conflict.Code));

        Assert.All(result.UnplacedTasks,
            task => Assert.True(task.WeeklyTaskId > 0));
    }

    #endregion

    #region Проверка обработки некорректных аргументов

    [Fact]
    public void Generate_NullRequest_ThrowsArgumentNullException()
    {
        var data = CreateTestData();

        var service = CreateService();

        Assert.Throws<ArgumentNullException>(() =>
            service.Generate(null!, data.Preparation));
    }

    [Fact]
    public void Generate_NullPreparation_ThrowsArgumentNullException()
    {
        var data = CreateTestData();

        var service = CreateService();

        Assert.Throws<ArgumentNullException>(() =>
            service.Generate(data.Request, null!));
    }

    #endregion

    #region Вспомогательные методы

    /// <summary>
    /// Создаёт сервис размещения с настоящими сервисами проверки.
    /// </summary>
    private SchedulePlacementService CreateService()
    {
        var candidateValidation =
            new LessonCandidateValidationService(_constraints);

        var roomValidation =
            new LessonRoomCandidateValidationService(_constraints);

        var placementValidation =
            new LessonPlacementValidationService(
                candidateValidation,
                roomValidation);

        var placementScoring =
            new LessonPlacementScoringService();

        return new SchedulePlacementService(
            placementValidation,
            placementScoring);
    }

    /// <summary>
    /// Создаёт полный набор тестовых данных для генерации расписания.
    /// </summary>
    private static TestData CreateTestData(
        bool includeSecondCandidate = true)
    {
        var semesterStart = new DateOnly(2026, 9, 1);
        var semesterEnd = new DateOnly(2026, 9, 30);

        var groups = new[]
        {
            CreateGroup(1),
            CreateGroup(2)
        };

        var teachers = new[]
        {
            CreateTeacher(1),
            CreateTeacher(2)
        };

        var disciplines = new[]
        {
            new DisciplineInput
            {
                Id = 1,
                Name = "Программирование"
            }
        };

        var rooms = new[]
        {
            CreateRoom(1),
            CreateRoom(2)
        };

        var timeSlots = new[]
        {
            CreateTimeSlot(1, new TimeOnly(8, 30)),
            CreateTimeSlot(2, new TimeOnly(10, 0))
        };

        var assignments = new[]
        {
            CreateAssignment(1, 1, 1),
            CreateAssignment(2, 2, 2)
        };

        var weeklyTasks = new[]
        {
            CreateWeeklyTask(1, 1, 1),
            CreateWeeklyTask(2, 2, 2)
        };

        var roomCandidates = new List<LessonRoomCandidate>
        {
            CreateRoomCandidate(
                weeklyTasks[0],
                timeSlots[0],
                rooms[0])
        };

        if (includeSecondCandidate)
        {
            roomCandidates.Add(
                CreateRoomCandidate(
                    weeklyTasks[1],
                    timeSlots[1],
                    rooms[1]));
        }

        var request = new GenerationRequest
        {
            AcademicTermNumber = 1,
            SemesterStart = semesterStart,
            SemesterEnd = semesterEnd,
            Groups = groups,
            Teachers = teachers,
            Disciplines = disciplines,
            Rooms = rooms,
            TimeSlots = new[]
            {
                CreateTimeSlotInput(1, new TimeOnly(8, 30)),
                CreateTimeSlotInput(2, new TimeOnly(10, 0))
            },
            TeachingAssignments = assignments
        };

        var preparation = new LessonGenerationPreparationResult
        {
            Requirements = Array.Empty<LessonRequirement>(),
            Tasks = weeklyTasks.Select(task => task.Task).ToArray(),
            Calendar = new StudyCalendarService().Build(
                semesterStart,
                semesterEnd),
            WeeklyTasks = weeklyTasks,
            Candidates = Array.Empty<LessonCandidate>(),
            RoomCandidates = roomCandidates,
            TimeSlots = timeSlots
        };

        return new TestData(
            request,
            preparation,
            rooms,
            timeSlots);
    }

    /// <summary>
    /// Создаёт тестовую учебную группу.
    /// </summary>
    private static GroupInput CreateGroup(int id)
    {
        return new GroupInput
        {
            Id = id,
            Name = $"Группа {id}",
            StudentCount = 20
        };
    }

    /// <summary>
    /// Создаёт тестового преподавателя.
    /// </summary>
    private static TeacherInput CreateTeacher(int id)
    {
        return new TeacherInput
        {
            Id = id,
            FullName = $"Преподаватель {id}",
            MaxPairsPerDay = 5,
            AvailableTimeSlotIds = null
        };
    }

    /// <summary>
    /// Создаёт тестовую аудиторию.
    /// </summary>
    private static RoomInput CreateRoom(int id)
    {
        return new RoomInput
        {
            Id = id,
            Number = $"10{id}",
            Capacity = 30,
            RoomTypeId = 2
        };
    }

    /// <summary>
    /// Создаёт тестовое назначение учебной нагрузки преподавателя.
    /// </summary>
    private static TeacherSubjectInput CreateAssignment(
        int id,
        int teacherId,
        int groupId)
    {
        return new TeacherSubjectInput
        {
            Id = id,
            TeacherId = teacherId,
            GroupId = groupId,
            DisciplineId = 1,
            LectureHours = 0,
            PracticeHours = 2,
            CourseHours = 0
        };
    }

    /// <summary>
    /// Создаёт задание на проведение практического занятия.
    /// </summary>
    private static LessonTask CreateTask(
        int teacherId,
        int groupId)
    {
        return new LessonTask
        {
            TeacherId = teacherId,
            GroupId = groupId,
            DisciplineId = 1,
            Type = LessonType.Practice,
            DurationAcademicHours = 2,
            GroupPart = GroupPart.WholeGroup
        };
    }

    /// <summary>
    /// Создаёт задание, привязанное к учебной неделе.
    /// </summary>
    private static WeeklyLessonTask CreateWeeklyTask(
        int id,
        int teacherId,
        int groupId)
    {
        return new WeeklyLessonTask
        {
            Id = id,
            Task = CreateTask(teacherId, groupId),
            WeekNumber = 1
        };
    }

    /// <summary>
    /// Создаёт внутреннее представление временного интервала.
    /// </summary>
    private static TimeSlot CreateTimeSlot(
        int id,
        TimeOnly startTime)
    {
        return new TimeSlot
        {
            Id = id,
            Name = $"Пара {id}",
            SectorName = "А",
            NumberPair = id,
            StartTime = startTime,
            EndTime = startTime.AddMinutes(90)
        };
    }

    /// <summary>
    /// Создаёт входное представление временного интервала.
    /// </summary>
    private static TimeSlotInput CreateTimeSlotInput(
        int id,
        TimeOnly startTime)
    {
        return new TimeSlotInput
        {
            Id = id,
            Name = $"Пара {id}",
            SectorName = "А",
            NumberPair = id,
            StartTime = startTime,
            EndTime = startTime.AddMinutes(90)
        };
    }

    /// <summary>
    /// Создаёт вариант размещения задания в конкретной аудитории.
    /// </summary>
    private static LessonRoomCandidate CreateRoomCandidate(
        WeeklyLessonTask task,
        TimeSlot timeSlot,
        RoomInput room,
        DateOnly? date = null)
    {
        return new LessonRoomCandidate
        {
            Candidate = new LessonCandidate
            {
                WeeklyTask = task,
                Date = date ?? new DateOnly(2026, 9, 1),
                TimeSlot = timeSlot
            },
            Room = room
        };
    }

    /// <summary>
    /// Создаёт копию результата подготовки с возможностью
    /// заменить список заданий или вариантов размещения.
    /// </summary>
    private static LessonGenerationPreparationResult CopyPreparation(
        LessonGenerationPreparationResult source,
        IReadOnlyList<WeeklyLessonTask>? weeklyTasks = null,
        IReadOnlyList<LessonRoomCandidate>? roomCandidates = null)
    {
        return new LessonGenerationPreparationResult
        {
            Requirements = source.Requirements,
            Tasks = source.Tasks,
            Calendar = source.Calendar,
            WeeklyTasks = weeklyTasks ?? source.WeeklyTasks,
            Candidates = source.Candidates,
            RoomCandidates = roomCandidates ?? source.RoomCandidates,
            TimeSlots = source.TimeSlots
        };
    }

    /// <summary>
    /// Содержит тестовые данные, необходимые для проверки генерации.
    /// </summary>
    private sealed record TestData(
        GenerationRequest Request,
        LessonGenerationPreparationResult Preparation,
        RoomInput[] Rooms,
        TimeSlot[] TimeSlots);

    #endregion
}
