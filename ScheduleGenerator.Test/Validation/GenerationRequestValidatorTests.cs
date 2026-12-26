
using ScheduleGenerator.Models.Input;
using ScheduleGenerator.Validation;

namespace ScheduleGenerator.Test.Validation;

/// <summary>
/// Проверяет корректность входных данных для генерации расписания.
/// </summary>
public sealed class GenerationRequestValidatorTests
{
    private readonly GenerationRequestValidator _validator = new();

    [Fact]
    public void Validate_NullRequest_ThrowsArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(() =>
            _validator.Validate(null!));
    }

    [Fact]
    public void Validate_ValidRequest_DoesNotThrow()
    {
        var request = CreateValidRequest();

        var exception = Record.Exception(() =>
            _validator.Validate(request));

        Assert.Null(exception);
    }

    [Fact]
    public void Validate_EmptyGroups_ThrowsArgumentException()
    {
        var request = CreateValidRequest(groups: []);

        Assert.Throws<ArgumentException>(() =>
            _validator.Validate(request));
    }

    [Fact]
    public void Validate_EmptyTeachers_ThrowsArgumentException()
    {
        var request = CreateValidRequest(teachers: []);

        Assert.Throws<ArgumentException>(() =>
            _validator.Validate(request));
    }

    [Fact]
    public void Validate_EmptyDisciplines_ThrowsArgumentException()
    {
        var request = CreateValidRequest(disciplines: []);

        Assert.Throws<ArgumentException>(() =>
            _validator.Validate(request));
    }

    [Fact]
    public void Validate_EmptyRooms_ThrowsArgumentException()
    {
        var request = CreateValidRequest(rooms: []);

        Assert.Throws<ArgumentException>(() =>
            _validator.Validate(request));
    }

    [Fact]
    public void Validate_EmptyTimeSlots_ThrowsArgumentException()
    {
        var request = CreateValidRequest(timeSlots: []);

        Assert.Throws<ArgumentException>(() =>
            _validator.Validate(request));
    }

    [Fact]
    public void Validate_EmptyTeachingAssignments_ThrowsArgumentException()
    {
        var request = CreateValidRequest(teachingAssignments: []);

        Assert.Throws<ArgumentException>(() =>
            _validator.Validate(request));
    }

    [Fact]
    public void Validate_InvalidAcademicTermNumber_ThrowsArgumentException()
    {
        var request = CreateValidRequest(academicTermNumber: 0);

        Assert.Throws<ArgumentException>(() =>
            _validator.Validate(request));
    }

    [Fact]
    public void Validate_SemesterStartAfterSemesterEnd_ThrowsArgumentException()
    {
        var request = CreateValidRequest(
            semesterStart: new DateOnly(2026, 10, 1),
            semesterEnd: new DateOnly(2026, 9, 1));

        Assert.Throws<ArgumentException>(() =>
            _validator.Validate(request));
    }

    [Fact]
    public void Validate_DuplicateGroupIds_ThrowsArgumentException()
    {
        var request = CreateValidRequest(
            groups: [CreateGroup(1), CreateGroup(1)]);

        Assert.Throws<ArgumentException>(() =>
            _validator.Validate(request));
    }

    [Fact]
    public void Validate_DuplicateTeacherIds_ThrowsArgumentException()
    {
        var request = CreateValidRequest(
            teachers: [CreateTeacher(1), CreateTeacher(1)]);

        Assert.Throws<ArgumentException>(() =>
            _validator.Validate(request));
    }

    [Fact]
    public void Validate_DuplicateDisciplineIds_ThrowsArgumentException()
    {
        var request = CreateValidRequest(
            disciplines: [
                CreateDiscipline(1),
                CreateDiscipline(1)
            ]);

        Assert.Throws<ArgumentException>(() =>
            _validator.Validate(request));
    }

    [Fact]
    public void Validate_DuplicateRoomIds_ThrowsArgumentException()
    {
        var request = CreateValidRequest(
            rooms: [CreateRoom(1), CreateRoom(1)]);

        Assert.Throws<ArgumentException>(() =>
            _validator.Validate(request));
    }

    [Fact]
    public void Validate_DuplicateTimeSlotIds_ThrowsArgumentException()
    {
        var request = CreateValidRequest(
            timeSlots: [
                CreateTimeSlot(1),
                CreateTimeSlot(1)
            ]);

        Assert.Throws<ArgumentException>(() =>
            _validator.Validate(request));
    }

    [Fact]
    public void Validate_DuplicateTeachingAssignmentIds_ThrowsArgumentException()
    {
        var request = CreateValidRequest(
            teachingAssignments: [
                CreateAssignment(1),
                CreateAssignment(1)
            ]);

        Assert.Throws<ArgumentException>(() =>
            _validator.Validate(request));
    }

    [Fact]
    public void Validate_AssignmentReferencesUnknownTeacher_ThrowsArgumentException()
    {
        var request = CreateValidRequest(
            teachingAssignments: [
                CreateAssignment(1, teacherId: 999)
            ]);

        Assert.Throws<ArgumentException>(() =>
            _validator.Validate(request));
    }

    [Fact]
    public void Validate_AssignmentReferencesUnknownGroup_ThrowsArgumentException()
    {
        var request = CreateValidRequest(
            teachingAssignments: [
                CreateAssignment(1, groupId: 999)
            ]);

        Assert.Throws<ArgumentException>(() =>
            _validator.Validate(request));
    }

    [Fact]
    public void Validate_AssignmentReferencesUnknownDiscipline_ThrowsArgumentException()
    {
        var request = CreateValidRequest(
            teachingAssignments: [
                CreateAssignment(1, disciplineId: 999)
            ]);

        Assert.Throws<ArgumentException>(() =>
            _validator.Validate(request));
    }

    [Fact]
    public void Validate_TeacherAvailabilityReferencesUnknownTimeSlot_ThrowsArgumentException()
    {
        var request = CreateValidRequest(
            teachers: [
                CreateTeacher(1, availableTimeSlotIds: [999])
            ]);

        Assert.Throws<ArgumentException>(() =>
            _validator.Validate(request));
    }

    [Fact]
    public void Validate_TeacherPreferencesReferenceUnknownTimeSlot_ThrowsArgumentException()
    {
        var request = CreateValidRequest(
            teachers: [
                CreateTeacher(1, preferredTimeSlotIds: [999])
            ]);

        Assert.Throws<ArgumentException>(() =>
            _validator.Validate(request));
    }

    [Fact]
    public void Validate_DuplicateTeacherAvailabilityTimeSlotIds_ThrowsArgumentException()
    {
        var request = CreateValidRequest(
            teachers: [
                CreateTeacher(1, availableTimeSlotIds: [1, 1])
            ]);

        Assert.Throws<ArgumentException>(() =>
            _validator.Validate(request));
    }

    [Fact]
    public void Validate_DuplicateTeacherPreferenceTimeSlotIds_ThrowsArgumentException()
    {
        var request = CreateValidRequest(
            teachers: [
                CreateTeacher(1, preferredTimeSlotIds: [1, 1])
            ]);

        Assert.Throws<ArgumentException>(() =>
            _validator.Validate(request));
    }


    [Fact]
    public void Validate_GroupHasInvalidId_ThrowsArgumentException()
    {
        var request = CreateValidRequest(
            groups: [CreateGroup(0)]);

        Assert.Throws<ArgumentException>(() =>
            _validator.Validate(request));
    }

    [Fact]
    public void Validate_GroupHasEmptyName_ThrowsArgumentException()
    {
        var request = CreateValidRequest(
            groups:
            [
                new GroupInput
            {
                Id = 1,
                Name = " ",
                StudentCount = 25
            }
            ]);

        Assert.Throws<ArgumentException>(() =>
            _validator.Validate(request));
    }

    [Fact]
    public void Validate_GroupHasInvalidStudentCount_ThrowsArgumentException()
    {
        var request = CreateValidRequest(
            groups:
            [
                new GroupInput
            {
                Id = 1,
                Name = "ИСП-23-1",
                StudentCount = 0
            }
            ]);

        Assert.Throws<ArgumentException>(() =>
            _validator.Validate(request));
    }

    [Fact]
    public void Validate_TeacherHasInvalidId_ThrowsArgumentException()
    {
        var request = CreateValidRequest(
            teachers: [CreateTeacher(0)]);

        Assert.Throws<ArgumentException>(() =>
            _validator.Validate(request));
    }

    [Fact]
    public void Validate_TeacherHasEmptyFullName_ThrowsArgumentException()
    {
        var request = CreateValidRequest(
            teachers:
            [
                new TeacherInput
            {
                Id = 1,
                FullName = " ",
                MaxPairsPerDay = 5
            }
            ]);

        Assert.Throws<ArgumentException>(() =>
            _validator.Validate(request));
    }

    [Fact]
    public void Validate_TeacherHasInvalidMaxPairsPerDay_ThrowsArgumentException()
    {
        var request = CreateValidRequest(
            teachers:
            [
                new TeacherInput
            {
                Id = 1,
                FullName = "Иванов Иван Иванович",
                MaxPairsPerDay = 0
            }
            ]);

        Assert.Throws<ArgumentException>(() =>
            _validator.Validate(request));
    }

    [Fact]
    public void Validate_DisciplineHasInvalidId_ThrowsArgumentException()
    {
        var request = CreateValidRequest(
            disciplines: [CreateDiscipline(0)]);

        Assert.Throws<ArgumentException>(() =>
            _validator.Validate(request));
    }

    [Fact]
    public void Validate_DisciplineHasEmptyName_ThrowsArgumentException()
    {
        var request = CreateValidRequest(
            disciplines:
            [
                new DisciplineInput
            {
                Id = 1,
                Name = " "
            }
            ]);

        Assert.Throws<ArgumentException>(() =>
            _validator.Validate(request));
    }

    [Fact]
    public void Validate_DisciplineHasNullName_ThrowsArgumentException()
    {
        var request = CreateValidRequest(
            disciplines:
            [
                new DisciplineInput
            {
                Id = 1,
                Name = null!
            }
            ]);

        Assert.Throws<ArgumentException>(() =>
            _validator.Validate(request));
    }

    [Fact]
    public void Validate_RoomHasInvalidId_ThrowsArgumentException()
    {
        var request = CreateValidRequest(
            rooms: [CreateRoom(0)]);

        Assert.Throws<ArgumentException>(() =>
            _validator.Validate(request));
    }

    [Fact]
    public void Validate_RoomHasEmptyNumber_ThrowsArgumentException()
    {
        var request = CreateValidRequest(
            rooms:
            [
                new RoomInput
            {
                Id = 1,
                Number = " ",
                Capacity = 30,
                RoomTypeId = 1
            }
            ]);

        Assert.Throws<ArgumentException>(() =>
            _validator.Validate(request));
    }

    [Fact]
    public void Validate_RoomHasInvalidCapacity_ThrowsArgumentException()
    {
        var request = CreateValidRequest(
            rooms:
            [
                new RoomInput
            {
                Id = 1,
                Number = "101",
                Capacity = 0,
                RoomTypeId = 1
            }
            ]);

        Assert.Throws<ArgumentException>(() =>
            _validator.Validate(request));
    }

    [Fact]
    public void Validate_TimeSlotHasInvalidId_ThrowsArgumentException()
    {
        var request = CreateValidRequest(
            timeSlots: [CreateTimeSlot(0)]);

        Assert.Throws<ArgumentException>(() =>
            _validator.Validate(request));
    }

    [Fact]
    public void Validate_TimeSlotHasInvalidPairNumber_ThrowsArgumentException()
    {
        var slot = new TimeSlotInput
        {
            Id = 1,
            Name = "Первая пара",
            SectorName = "А",
            NumberPair = 0,
            StartTime = new TimeOnly(8, 30),
            EndTime = new TimeOnly(10, 0)
        };

        var request = CreateValidRequest(timeSlots: [slot]);

        Assert.Throws<ArgumentException>(() =>
            _validator.Validate(request));
    }

    [Fact]
    public void Validate_TimeSlotHasEmptySectorName_ThrowsArgumentException()
    {
        var slot = new TimeSlotInput
        {
            Id = 1,
            Name = "Первая пара",
            SectorName = " ",
            NumberPair = 1,
            StartTime = new TimeOnly(8, 30),
            EndTime = new TimeOnly(10, 0)
        };

        var request = CreateValidRequest(timeSlots: [slot]);

        Assert.Throws<ArgumentException>(() =>
            _validator.Validate(request));
    }

    [Fact]
    public void Validate_TimeSlotStartTimeIsAfterEndTime_ThrowsArgumentException()
    {
        var slot = new TimeSlotInput
        {
            Id = 1,
            Name = "Первая пара",
            SectorName = "А",
            NumberPair = 1,
            StartTime = new TimeOnly(10, 0),
            EndTime = new TimeOnly(8, 30)
        };

        var request = CreateValidRequest(timeSlots: [slot]);

        Assert.Throws<ArgumentException>(() =>
            _validator.Validate(request));
    }

    [Fact]
    public void Validate_AssignmentHasInvalidId_ThrowsArgumentException()
    {
        var request = CreateValidRequest(
            teachingAssignments: [CreateAssignment(0)]);

        Assert.Throws<ArgumentException>(() =>
            _validator.Validate(request));
    }

    [Fact]
    public void Validate_AssignmentHasInvalidTeacherId_ThrowsArgumentException()
    {
        var assignment = CreateAssignment(1, teacherId: 0);

        var request = CreateValidRequest(
            teachingAssignments: [assignment]);

        Assert.Throws<ArgumentException>(() =>
            _validator.Validate(request));
    }

    [Fact]
    public void Validate_AssignmentHasInvalidGroupId_ThrowsArgumentException()
    {
        var assignment = CreateAssignment(1, groupId: 0);

        var request = CreateValidRequest(
            teachingAssignments: [assignment]);

        Assert.Throws<ArgumentException>(() =>
            _validator.Validate(request));
    }

    [Fact]
    public void Validate_AssignmentHasInvalidDisciplineId_ThrowsArgumentException()
    {
        var assignment = CreateAssignment(1, disciplineId: 0);

        var request = CreateValidRequest(
            teachingAssignments: [assignment]);

        Assert.Throws<ArgumentException>(() =>
            _validator.Validate(request));
    }

    [Fact]
    public void Validate_AssignmentHasNegativeLectureHours_ThrowsArgumentException()
    {
        var assignment = new TeacherSubjectInput
        {
            Id = 1,
            TeacherId = 1,
            GroupId = 1,
            DisciplineId = 1,
            LectureHours = -1,
            PracticeHours = 0,
            CourseHours = 0
        };

        var request = CreateValidRequest(
            teachingAssignments: [assignment]);

        Assert.Throws<ArgumentException>(() =>
            _validator.Validate(request));
    }

    [Fact]
    public void Validate_AssignmentHasNegativePracticeHours_ThrowsArgumentException()
    {
        var assignment = new TeacherSubjectInput
        {
            Id = 1,
            TeacherId = 1,
            GroupId = 1,
            DisciplineId = 1,
            LectureHours = 0,
            PracticeHours = -1,
            CourseHours = 0
        };

        var request = CreateValidRequest(
            teachingAssignments: [assignment]);

        Assert.Throws<ArgumentException>(() =>
            _validator.Validate(request));
    }

    [Fact]
    public void Validate_AssignmentHasNegativeCourseHours_ThrowsArgumentException()
    {
        var assignment = new TeacherSubjectInput
        {
            Id = 1,
            TeacherId = 1,
            GroupId = 1,
            DisciplineId = 1,
            LectureHours = 0,
            PracticeHours = 0,
            CourseHours = -1
        };

        var request = CreateValidRequest(
            teachingAssignments: [assignment]);

        Assert.Throws<ArgumentException>(() =>
            _validator.Validate(request));
    }


    [Fact]
    public void Validate_TeacherAvailabilityContainsNegativeTimeSlotId_ThrowsArgumentException()
    {
        var request = CreateValidRequest(
            teachers: [
                CreateTeacher(1, availableTimeSlotIds: [-1])
            ]);

        Assert.Throws<ArgumentException>(() =>
            _validator.Validate(request));
    }

    [Fact]
    public void Validate_TeacherPreferencesContainNegativeTimeSlotId_ThrowsArgumentException()
    {
        var request = CreateValidRequest(
            teachers: [
                CreateTeacher(1, preferredTimeSlotIds: [-1])
            ]);

        Assert.Throws<ArgumentException>(() =>
            _validator.Validate(request));
    }

    [Fact]
    public void Validate_TeacherAvailabilityIsNull_DoesNotThrow()
    {
        var request = CreateValidRequest(
            teachers: [
                CreateTeacher(1, availableTimeSlotIds: null)
            ]);

        var exception = Record.Exception(() =>
            _validator.Validate(request));

        Assert.Null(exception);
    }

    [Fact]
    public void Validate_TeacherPreferencesAreNull_DoesNotThrow()
    {
        var request = CreateValidRequest(
            teachers: [
                CreateTeacher(1, preferredTimeSlotIds: null)
            ]);

        var exception = Record.Exception(() =>
            _validator.Validate(request));

        Assert.Null(exception);
    }

    [Fact]
    public void Validate_TeacherAvailabilityIsEmpty_DoesNotThrow()
    {
        var request = CreateValidRequest(
            teachers: [
                CreateTeacher(1, availableTimeSlotIds: [])
            ]);

        var exception = Record.Exception(() =>
            _validator.Validate(request));

        Assert.Null(exception);
    }

    [Fact]
    public void Validate_TeacherPreferencesAreEmpty_DoesNotThrow()
    {
        var request = CreateValidRequest(
            teachers: [
                CreateTeacher(1, preferredTimeSlotIds: [])
            ]);

        var exception = Record.Exception(() =>
            _validator.Validate(request));

        Assert.Null(exception);
    }

    [Fact]
    public void Validate_TeacherAvailabilityContainsExistingTimeSlot_DoesNotThrow()
    {
        var request = CreateValidRequest(
            teachers: [
                CreateTeacher(1, availableTimeSlotIds: [1])
            ]);

        var exception = Record.Exception(() =>
            _validator.Validate(request));

        Assert.Null(exception);
    }

    [Fact]
    public void Validate_TeacherPreferencesContainExistingTimeSlot_DoesNotThrow()
    {
        var request = CreateValidRequest(
            teachers: [
                CreateTeacher(1, preferredTimeSlotIds: [1])
            ]);

        var exception = Record.Exception(() =>
            _validator.Validate(request));

        Assert.Null(exception);
    }

    [Fact]
    public void Validate_SemesterStartEqualsSemesterEnd_DoesNotThrow()
    {
        var date = new DateOnly(2026, 9, 7);

        var request = CreateValidRequest(
            semesterStart: date,
            semesterEnd: date);

        var exception = Record.Exception(() =>
            _validator.Validate(request));

        Assert.Null(exception);
    }

    [Fact]
    public void Validate_TimeSlotHasEmptyName_ThrowsArgumentException()
    {
        var slot = new TimeSlotInput
        {
            Id = 1,
            Name = " ",
            SectorName = "А",
            NumberPair = 1,
            StartTime = new TimeOnly(8, 30),
            EndTime = new TimeOnly(10, 0)
        };

        var request = CreateValidRequest(timeSlots: [slot]);

        Assert.Throws<ArgumentException>(() =>
            _validator.Validate(request));
    }

    [Fact]
    public void Validate_TimeSlotHasEqualStartAndEndTime_ThrowsArgumentException()
    {
        var slot = new TimeSlotInput
        {
            Id = 1,
            Name = "Первая пара",
            SectorName = "А",
            NumberPair = 1,
            StartTime = new TimeOnly(8, 30),
            EndTime = new TimeOnly(8, 30)
        };

        var request = CreateValidRequest(timeSlots: [slot]);

        Assert.Throws<ArgumentException>(() =>
            _validator.Validate(request));
    }


    [Fact]
    public void Validate_AssignmentHasZeroHours_ThrowsArgumentException()
    {
        var assignment = new TeacherSubjectInput
        {
            Id = 1,
            TeacherId = 1,
            GroupId = 1,
            DisciplineId = 1,
            LectureHours = 0,
            PracticeHours = 0,
            CourseHours = 0
        };

        var request = CreateValidRequest(
            teachingAssignments: [assignment]);

        Assert.Throws<ArgumentException>(() =>
            _validator.Validate(request));
    }

    private static GenerationRequest CreateValidRequest(
        IReadOnlyList<GroupInput>? groups = null,
        IReadOnlyList<TeacherInput>? teachers = null,
        IReadOnlyList<DisciplineInput>? disciplines = null,
        IReadOnlyList<RoomInput>? rooms = null,
        IReadOnlyList<TimeSlotInput>? timeSlots = null,
        IReadOnlyList<TeacherSubjectInput>? teachingAssignments = null,
        int academicTermNumber = 1,
        DateOnly? semesterStart = null,
        DateOnly? semesterEnd = null)
    {
        return new GenerationRequest
        {
            AcademicTermNumber = academicTermNumber,
            SemesterStart = semesterStart ?? new DateOnly(2026, 9, 7),
            SemesterEnd = semesterEnd ?? new DateOnly(2026, 9, 13),

            Groups = groups ?? [CreateGroup(1)],
            Teachers = teachers ?? [CreateTeacher(1)],
            Disciplines = disciplines ?? [CreateDiscipline(1)],
            Rooms = rooms ?? [CreateRoom(1)],
            TimeSlots = timeSlots ?? [CreateTimeSlot(1)],
            TeachingAssignments = teachingAssignments ?? [CreateAssignment(1)]
        };
    }

    private static GroupInput CreateGroup(int id)
    {
        return new GroupInput
        {
            Id = id,
            Name = "ИСП-23-1",
            StudentCount = 25
        };
    }

    private static TeacherInput CreateTeacher(
        int id,
        IReadOnlyList<int>? availableTimeSlotIds = null,
        IReadOnlyList<int>? preferredTimeSlotIds = null)
    {
        return new TeacherInput
        {
            Id = id,
            FullName = "Иванов Иван Иванович",
            MaxPairsPerDay = 5,
            AvailableTimeSlotIds = availableTimeSlotIds,
            PreferredTimeSlotIds = preferredTimeSlotIds
        };
    }

    private static DisciplineInput CreateDiscipline(int id)
    {
        return new DisciplineInput
        {
            Id = id,
            Name = "Программирование"
        };
    }

    private static RoomInput CreateRoom(int id)
    {
        return new RoomInput
        {
            Id = id,
            Number = "101",
            Capacity = 30,
            RoomTypeId = 1
        };
    }

    private static TimeSlotInput CreateTimeSlot(int id)
    {
        return new TimeSlotInput
        {
            Id = id,
            Name = "Первая пара",
            SectorName = "А",
            NumberPair = 1,
            StartTime = new TimeOnly(8, 30),
            EndTime = new TimeOnly(10, 0)
        };
    }

    private static TeacherSubjectInput CreateAssignment(
        int id,
        int teacherId = 1,
        int groupId = 1,
        int disciplineId = 1)
    {
        return new TeacherSubjectInput
        {
            Id = id,
            TeacherId = teacherId,
            GroupId = groupId,
            DisciplineId = disciplineId,
            LectureHours = 2,
            PracticeHours = 0,
            CourseHours = 0
        };
    }
}
