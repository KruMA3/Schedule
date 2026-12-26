using ScheduleGenerator.Constraints;
using ScheduleGenerator.Models;
using ScheduleGenerator.Models.Input;
using ScheduleGenerator.Models.Internal;
using ScheduleGenerator.Models.Output;

namespace ScheduleGenerator.Validation;

/// <summary>
/// Проверяет возможность размещения занятия
/// в выбранной учебной аудитории.
/// </summary>
public sealed class LessonRoomCandidateValidationService
{
    private readonly HardConstraints _constraints;

    /// <summary>
    /// Создаёт экземпляр сервиса проверки размещения аудитории.
    /// </summary>
    /// <param name="constraints">Набор строгих ограничений.</param>
    public LessonRoomCandidateValidationService(
        HardConstraints constraints)
    {
        ArgumentNullException.ThrowIfNull(constraints);

        _constraints = constraints;
    }

    /// <summary>
    /// Проверяет, допустимо ли назначить аудиторию кандидату.
    /// </summary>
    /// <param name="candidate">Кандидат с выбранной аудиторией.</param>
    /// <param name="groups">Учебные группы.</param>
    /// <param name="scheduledLessons">Уже размещённые занятия.</param>
    /// <param name="timeSlots">Доступные временные интервалы.</param>
    /// <returns>
    /// true, если аудиторию можно назначить;
    /// иначе false.
    /// </returns>
    public bool IsValid(
        LessonRoomCandidate candidate,
        IReadOnlyCollection<GroupInput> groups,
        IReadOnlyCollection<GeneratedLesson> scheduledLessons,
        IReadOnlyCollection<TimeSlot> timeSlots)
    {
        ArgumentNullException.ThrowIfNull(candidate);
        ArgumentNullException.ThrowIfNull(groups);
        ArgumentNullException.ThrowIfNull(scheduledLessons);
        ArgumentNullException.ThrowIfNull(timeSlots);

        ArgumentNullException.ThrowIfNull(candidate.Candidate);
        ArgumentNullException.ThrowIfNull(candidate.Candidate.WeeklyTask);
        ArgumentNullException.ThrowIfNull(candidate.Candidate.TimeSlot);
        ArgumentNullException.ThrowIfNull(candidate.Candidate.WeeklyTask.Task);
        ArgumentNullException.ThrowIfNull(candidate.Room);

        var lessonTask = candidate.Candidate.WeeklyTask.Task;

        var group = groups.FirstOrDefault(
            item => item.Id == lessonTask.GroupId);

        if (group is null)
            return false;
        var lesson = new GeneratedLesson
        {
            GroupId = lessonTask.GroupId,
            TeacherId = lessonTask.TeacherId,
            DisciplineId = lessonTask.DisciplineId,
            RoomId = candidate.Room.Id,
            Date = candidate.Candidate.Date,
            TimeSlotId = candidate.Candidate.TimeSlot.Id,
            Type = lessonTask.Type,
            GroupPart = GroupPart.WholeGroup
        };

        if (_constraints.HasRoomCapacityConflict(
                lesson,
                group,
                candidate.Room))
        {
            return false;
        }

        if (_constraints.HasRoomTypeConflict(lesson, candidate.Room))
            return false;

        foreach (var scheduledLesson in scheduledLessons)
        {
            var scheduledTimeSlot = timeSlots.FirstOrDefault(
                slot => slot.Id == scheduledLesson.TimeSlotId);

            if (scheduledTimeSlot is null)
            {
                throw new InvalidOperationException(
                    $"Не найден временной интервал с ID " +
                    $"{scheduledLesson.TimeSlotId}.");
            }

            if (_constraints.HasRoomConflict(
                    lesson,
                    scheduledLesson,
                    candidate.Candidate.TimeSlot,
                    scheduledTimeSlot))
            {
                return false;
            }
        }

        return true;
    }
}