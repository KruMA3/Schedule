
using Microsoft.EntityFrameworkCore;
using RestAPI.Data;
using ScheduleGenerator.Models.Input;

namespace RestAPI.Services.Generation;

/// <summary>
/// Формирует входные данные для генератора расписания
/// на основе данных базы данных и параметров запроса.
/// </summary>
public sealed class GenerationRequestFactory
{
    private readonly ScheduleDbContext _context;

    public GenerationRequestFactory(ScheduleDbContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        _context = context;
    }

    /// <summary>
    /// Создаёт запрос для генерации расписания.
    /// </summary>
    public async Task<GenerationRequest> CreateAsync(
        int academicTermNumber,
        DateOnly semesterStart,
        DateOnly semesterEnd,
        IReadOnlyList<TimeSlotInput> timeSlots,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(timeSlots);

        var groups = await _context.Group
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        var teachers = await _context.Teacher
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        var disciplines = await _context.Disciplines
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        var rooms = await _context.Rooms
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        var teachingAssignments = await _context.TeacherSubjects
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        return new GenerationRequest
        {
            AcademicTermNumber = academicTermNumber,
            SemesterStart = semesterStart,
            SemesterEnd = semesterEnd,

            Groups = groups
                .Select(group => new GroupInput
                {
                    Id = group.Id,
                    Name = group.Name,
                    StudentCount = group.Count
                })
                .ToList(),

            Teachers = teachers
                .Select(teacher => new TeacherInput
                {
                    Id = teacher.Id,
                    FullName = string.Join(
                        " ",
                        new[]
                        {
                            teacher.LastName,
                            teacher.FirstName,
                            teacher.MiddleName
                        }
                        .Where(name => !string.IsNullOrWhiteSpace(name))),

                    MaxPairsPerDay = 5
                })
                .ToList(),

            Disciplines = disciplines
                .Select(discipline => new DisciplineInput
                {
                    Id = discipline.Id,
                    Name = discipline.Name
                })
                .ToList(),

            Rooms = rooms
                .Select(room => new RoomInput
                {
                    Id = room.Id,
                    Number = room.Number,
                    Capacity = room.CountPlace,
                    RoomTypeId = room.TypeRoomsId
                })
                .ToList(),

            TimeSlots = timeSlots,

            TeachingAssignments = teachingAssignments
                .Select(assignment => new TeacherSubjectInput
                {
                    Id = assignment.Id,
                    TeacherId = assignment.TeacherId,
                    GroupId = assignment.GroupId,
                    DisciplineId = assignment.DisciplinesId,
                    LectureHours = assignment.LectureTime,
                    PracticeHours = assignment.PracticeTime,
                    CourseHours = assignment.CourseTime
                })
                .ToList()
        };
    }
}
