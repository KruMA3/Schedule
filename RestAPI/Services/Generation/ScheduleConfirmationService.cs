using Microsoft.EntityFrameworkCore;
using RestAPI.Data;
using RestAPI.Models.Generation;
using ScheduleGenerator.Models;
using Share.Models;

namespace RestAPI.Services.Generation;

/// <summary>
/// Проверяет данные занятий перед подтверждением расписания.
/// </summary>
public sealed class ScheduleConfirmationService
{
    private readonly ScheduleDbContext _context;

    public ScheduleConfirmationService(ScheduleDbContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        _context = context;
    }

    /// <summary>
    /// Проверяет существование связанных сущностей
    /// и корректность связи преподавателя с группой и дисциплиной.
    /// </summary>
    public async Task<IReadOnlyList<string>> ValidateAsync(
        ConfirmScheduleRequestDto request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        if (request.Lessons is null || request.Lessons.Count == 0)
        {
            return new[] { "Список занятий пуст." };
        }

        var errors = new List<string>();

        var groupIds = request.Lessons
            .Select(x => x.GroupId)
            .Distinct()
            .ToArray();

        var teacherIds = request.Lessons
            .Select(x => x.TeacherId)
            .Distinct()
            .ToArray();

        var disciplineIds = request.Lessons
            .Select(x => x.DisciplineId)
            .Distinct()
            .ToArray();

        var roomIds = request.Lessons
            .Select(x => x.RoomId)
            .Distinct()
            .ToArray();

        var sectorIds = request.Lessons
            .Select(x => x.TimeSlotId)
            .Distinct()
            .ToArray();

        var groups = await _context.Group
            .AsNoTracking()
            .Where(x => groupIds.Contains(x.Id))
            .ToDictionaryAsync(x => x.Id, cancellationToken);

        var teachers = await _context.Teacher
            .AsNoTracking()
            .Where(x => teacherIds.Contains(x.Id))
            .Select(x => x.Id)
            .ToHashSetAsync(cancellationToken);

        var disciplines = await _context.Disciplines
            .AsNoTracking()
            .Where(x => disciplineIds.Contains(x.Id))
            .Select(x => x.Id)
            .ToHashSetAsync(cancellationToken);

        var rooms = await _context.Rooms
            .AsNoTracking()
            .Where(x => roomIds.Contains(x.Id))
            .ToDictionaryAsync(x => x.Id, cancellationToken);

        var sectors = await _context.Sectors
            .AsNoTracking()
            .Where(x => sectorIds.Contains(x.Id))
            .ToDictionaryAsync(x => x.Id, cancellationToken);

        foreach (var sector in sectors.Values)
        {
            if (sector.StartTime >= sector.EndTime)
            {
                errors.Add(
                    $"Временной интервал {sector.Id} задан некорректно: " +
                    "время окончания должно быть позже времени начала.");
            }
        }

        var assignments = await _context.TeacherSubjects
            .AsNoTracking()
            .Where(x =>
                groupIds.Contains(x.GroupId) &&
                teacherIds.Contains(x.TeacherId) &&
                disciplineIds.Contains(x.DisciplinesId))
            .ToListAsync(cancellationToken);

        var assignmentsByKey = assignments
            .GroupBy(x => (x.GroupId, x.TeacherId, x.DisciplinesId))
            .ToDictionary(x => x.Key, x => x.ToList());

        foreach (var lesson in request.Lessons)
        {
            var prefix = $"Занятие: группа {lesson.GroupId}, " +
                         $"дата {lesson.Date}, временной интервал {lesson.TimeSlotId}.";

            if (!groups.TryGetValue(lesson.GroupId, out var group))
            {
                errors.Add($"{prefix} Группа не найдена.");
            }

            if (!teachers.Contains(lesson.TeacherId))
            {
                errors.Add($"{prefix} Преподаватель не найден.");
            }

            if (!disciplines.Contains(lesson.DisciplineId))
            {
                errors.Add($"{prefix} Дисциплина не найдена.");

            }

            if (!rooms.TryGetValue(lesson.RoomId, out var room))
            {
                errors.Add($"{prefix} Аудитория не найдена.");
            }

            if (!sectors.ContainsKey(lesson.TimeSlotId))
                errors.Add($"{prefix} Временной интервал не найден.");

            var assignmentKey = (
                lesson.GroupId,
                lesson.TeacherId,
                lesson.DisciplineId);

            if (!assignmentsByKey.TryGetValue(assignmentKey, out var matchingAssignments))
            {
                errors.Add(
                    $"{prefix} Преподаватель не закреплён за этой группой и дисциплиной.");
            }
            else if (matchingAssignments.Count > 1)
            {
                errors.Add(
                    $"{prefix} Найдено несколько одинаковых связей преподавателя, группы и дисциплины.");
            }

            if (group is not null &&
                room is not null &&
                lesson.GroupPart == GroupPart.WholeGroup &&
                room.CountPlace < group.Count)
            {
                errors.Add(
                    $"{prefix} Вместимость аудитории ({room.CountPlace}) " +
                    $"меньше количества студентов в группе ({group.Count}).");
            }
        }

        for (int i = 0; i < request.Lessons.Count; i++)
        {
            for (int j = i + 1; j < request.Lessons.Count; j++)
            {
                var first = request.Lessons[i];
                var second = request.Lessons[j];

                if (first.Date != second.Date)
                    continue;

                if (!sectors.TryGetValue(first.TimeSlotId, out var firstSector) ||
                    !sectors.TryGetValue(second.TimeSlotId, out var secondSector))
                {
                    continue;
                }

                if (firstSector.StartTime >= firstSector.EndTime ||
                    secondSector.StartTime >= secondSector.EndTime)
                {
                    continue;
                }

                bool timeOverlap =
                    firstSector.StartTime < secondSector.EndTime &&
                    secondSector.StartTime < firstSector.EndTime;

                if (!timeOverlap)
                    continue;

                bool sameGroup =
                    first.GroupId == second.GroupId &&
                    (first.GroupPart == GroupPart.WholeGroup ||
                     second.GroupPart == GroupPart.WholeGroup ||
                     first.GroupPart == second.GroupPart);

                if (sameGroup)
                {
                    errors.Add(
                        $"Конфликт группы {first.GroupId}: " +
                        $"занятия {first.Date} пересекаются по времени.");
                }

                if (first.TeacherId == second.TeacherId)
                {
                    errors.Add(
                        $"Конфликт преподавателя {first.TeacherId}: " +
                        $"занятия {first.Date} пересекаются по времени.");
                }

                if (first.RoomId == second.RoomId)
                {
                    errors.Add(
                        $"Конфликт аудитории {first.RoomId}: " +
                        $"занятия {first.Date} пересекаются по времени.");
                }
            }
        }

        return errors;
    }
    /// <summary>
    /// Проверяет и сохраняет подтверждённое расписание.
    /// Все записи сохраняются одной транзакцией.
    /// </summary>
    public async Task<ConfirmScheduleResponseDto> SaveAsync(
        ConfirmScheduleRequestDto request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        var validationErrors = await ValidateAsync(request, cancellationToken);

        if (validationErrors.Count > 0)
        {
            return new ConfirmScheduleResponseDto
            {
                Success = false,
                Message = "Расписание не прошло проверку.",
                Errors = validationErrors.ToList()
            };
        }

        var requestedDates = request.Lessons
            .Select(x => x.Date)
            .Distinct()
            .ToArray();

        var minDate = requestedDates.Min().ToDateTime(TimeOnly.MinValue);
        var maxDateExclusive = requestedDates.Max()
            .AddDays(1)
            .ToDateTime(TimeOnly.MinValue);

        var existingSchedules = await _context.Schedule
            .AsNoTracking()
            .Where(s =>
                s.AcademicTerm == request.AcademicTermNumber &&
                s.Date >= minDate &&
                s.Date < maxDateExclusive)
            .Include(s => s.ScheduleTeachers)
                .ThenInclude(st => st.TeacherSubjects)
            .ToListAsync(cancellationToken);

        foreach (var lesson in request.Lessons)
        {
            var incomingGroupScope = lesson.GroupPart switch
            {
                GroupPart.WholeGroup => Share.Enum.GroupScope.WholeGroup,
                GroupPart.FirstSubgroup => Share.Enum.GroupScope.FirstSubgroup,
                GroupPart.SecondSubgroup => Share.Enum.GroupScope.SecondSubgroup,
                _ => throw new ArgumentOutOfRangeException(nameof(lesson.GroupPart))
            };

            bool alreadyExists = existingSchedules.Any(s =>
                s.Date.Date == lesson.Date.ToDateTime(TimeOnly.MinValue).Date &&
                s.NumberPair == lesson.NumberPair &&
                s.ScheduleTeachers.Any(st =>
                    st.TeacherSubjects.GroupId == lesson.GroupId) &&
                (
                    s.GroupScope == Share.Enum.GroupScope.WholeGroup ||
                    incomingGroupScope == Share.Enum.GroupScope.WholeGroup ||
                    s.GroupScope == incomingGroupScope
                ));

            if (alreadyExists)
            {
                return new ConfirmScheduleResponseDto
                {
                    Success = false,
                    Message = "Расписание уже содержит занятия на указанную дату и пару.",
                    Errors = new List<string>
            {
                $"Для группы {lesson.GroupId} уже сохранено занятие " +
                $"на дату {lesson.Date}, пара {lesson.NumberPair}."
            }
                };
            }
        }

        var groupIds = request.Lessons
            .Select(x => x.GroupId)
            .Distinct()
            .ToArray();

        var teacherIds = request.Lessons
            .Select(x => x.TeacherId)
            .Distinct()
            .ToArray();

        var disciplineIds = request.Lessons
            .Select(x => x.DisciplineId)
            .Distinct()
            .ToArray();

        var assignments = await _context.TeacherSubjects
            .AsNoTracking()
            .Where(x =>
                groupIds.Contains(x.GroupId) &&
                teacherIds.Contains(x.TeacherId) &&
                disciplineIds.Contains(x.DisciplinesId))
            .ToListAsync(cancellationToken);

        var assignmentsByKey = assignments
            .GroupBy(x => (x.GroupId, x.TeacherId, x.DisciplinesId))
            .ToDictionary(x => x.Key, x => x.ToList());

        await using var transaction =
            await _context.Database.BeginTransactionAsync(cancellationToken);

        try
        {
            foreach (var lesson in request.Lessons)
            {
                var assignmentKey = (
                    lesson.GroupId,
                    lesson.TeacherId,
                    lesson.DisciplineId);

                if (!assignmentsByKey.TryGetValue(
                        assignmentKey, out var matchingAssignments) ||
                    matchingAssignments.Count != 1)
                {
                    throw new InvalidOperationException(
                        "Не удалось однозначно определить связь преподавателя, группы и дисциплины.");
                }

                var assignment = matchingAssignments[0];

                var groupScope = lesson.GroupPart switch
                {
                    GroupPart.WholeGroup => Share.Enum.GroupScope.WholeGroup,
                    GroupPart.FirstSubgroup => Share.Enum.GroupScope.FirstSubgroup,
                    GroupPart.SecondSubgroup => Share.Enum.GroupScope.SecondSubgroup,
                    _ => throw new ArgumentOutOfRangeException(
                        nameof(lesson.GroupPart))
                };

                var pairType = lesson.Type switch
                {
                    LessonType.Lecture => Share.Enum.PairType.LectureTime,
                    LessonType.Practice => Share.Enum.PairType.PracticeTime,
                    LessonType.Course => Share.Enum.PairType.CourseTime,
                    _ => throw new ArgumentOutOfRangeException(
                        nameof(lesson.Type))
                };

                var schedule = new Schedule
                {
                    NumberPair = lesson.NumberPair,
                    AcademicTerm = request.AcademicTermNumber,
                    GroupScope = groupScope,

                    DayOfWeek = ((int)lesson.Date.DayOfWeek + 6) % 7 + 1,

                    TypeWeek = Share.Enum.TypeWeek.EveryWeek,

                    Date = lesson.Date.ToDateTime(TimeOnly.MinValue),
                    PairType = pairType,

                    ScheduleRooms = new List<ScheduleRooms>
                {
                    new ScheduleRooms
                    {
                        RoomId = lesson.RoomId
                    }
                },

                    ScheduleTeachers = new List<ScheduleTeachers>
                {
                    new ScheduleTeachers
                    {
                        TeacherSubjectsId = assignment.Id
                    }
                }
                };

                _context.Schedule.Add(schedule);
            }

            await _context.SaveChangesAsync(cancellationToken);

            await transaction.CommitAsync(cancellationToken);

            return new ConfirmScheduleResponseDto
            {
                Success = true,
                Message = "Расписание успешно сохранено.",
                SavedLessonsCount = request.Lessons.Count
            };
        }
        catch
        {
            await transaction.RollbackAsync(cancellationToken);
            throw;
        }
    }
}