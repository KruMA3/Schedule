using ScheduleGenerator.Constraints;
using ScheduleGenerator.Models;
using ScheduleGenerator.Models.Input;
using ScheduleGenerator.Models.Internal;
using ScheduleGenerator.Models.Output;

namespace ScheduleGenerator.Validation;

/// <summary>
/// Проверяет возможность размещения задания в выбранную дату и временной интервал.
/// </summary>
public sealed class LessonCandidateValidationService
{
    private readonly HardConstraints _constraints;

    public LessonCandidateValidationService(HardConstraints constraints)
    {
        ArgumentNullException.ThrowIfNull(constraints);
        _constraints = constraints;
    }

    /// <summary>
    /// Проверяет кандидата с учётом календарных ограничений, доступности преподавателя и уже размещённых занятий.
    /// </summary>
    public bool IsValid(
        LessonCandidate candidate,
        StudyCalendar calendar,
        IReadOnlyList<TeacherInput> teachers,
        IReadOnlyList<TeacherSubjectInput> assignments,
        IReadOnlyList<TimeSlot> timeSlots,
        IReadOnlyList<GeneratedLesson> scheduledLessons)
    {
        ArgumentNullException.ThrowIfNull(candidate);
        ArgumentNullException.ThrowIfNull(calendar);
        ArgumentNullException.ThrowIfNull(teachers);
        ArgumentNullException.ThrowIfNull(assignments);
        ArgumentNullException.ThrowIfNull(timeSlots);
        ArgumentNullException.ThrowIfNull(scheduledLessons);

        ArgumentNullException.ThrowIfNull(candidate.WeeklyTask);
        ArgumentNullException.ThrowIfNull(candidate.WeeklyTask.Task);
        ArgumentNullException.ThrowIfNull(candidate.TimeSlot);

        var task = candidate.WeeklyTask.Task;

        int requiredDurationMinutes =
            task.DurationAcademicHours * 45;

        if (candidate.TimeSlot.DurationMinutes < requiredDurationMinutes)
            return false;

        if (_constraints.HasInvalidStudyDay(candidate.Date))
            return false;

        if (candidate.Date < calendar.SemesterStart ||
            candidate.Date > calendar.SemesterEnd)
            return false;

        var week = calendar.FindWeek(candidate.Date);

        if (week is null || week.Number != candidate.WeeklyTask.WeekNumber)
            return false;

        var teacher = teachers.FirstOrDefault(x => x.Id == task.TeacherId);

        if (teacher is null)
            return false;

        var assignment = assignments.FirstOrDefault(x =>
            x.TeacherId == task.TeacherId &&
            x.GroupId == task.GroupId &&
            x.DisciplineId == task.DisciplineId);

        if (assignment is null)
            return false;

        var lesson = CreateValidationLesson(candidate);

        if (_constraints.HasTeacherAssignmentConflict(lesson, assignment))
            return false;

        if (_constraints.HasTeacherAvailabilityConflict(lesson, teacher))
            return false;

        if (_constraints.HasGroupDailyLimitConflict(
                lesson, scheduledLessons, timeSlots))
            return false;

        if (_constraints.HasTeacherDailyLimitConflict(
                lesson, teacher, scheduledLessons, timeSlots))
            return false;

        if (_constraints.HasGroupDisciplineDailyLimitConflict(
                lesson, scheduledLessons, timeSlots))
            return false;

        foreach (var scheduledLesson in scheduledLessons)
        {
            var scheduledTimeSlot = timeSlots.FirstOrDefault(
                x => x.Id == scheduledLesson.TimeSlotId);

            if (scheduledTimeSlot is null)
            {
                throw new ArgumentException(
                    $"Временной интервал с ID {scheduledLesson.TimeSlotId} не найден.",
                    nameof(timeSlots));
            }

            if (_constraints.HasTeacherConflict(
                    lesson, scheduledLesson,
                    candidate.TimeSlot, scheduledTimeSlot))
                return false;

            if (_constraints.HasGroupConflict(
                    lesson, scheduledLesson,
                    candidate.TimeSlot, scheduledTimeSlot))
                return false;
        }

        return true;
    }

    /// <summary>
    /// Создаёт временный объект занятия для проверки ограничений.
    /// </summary>
    /// <param name="candidate">Проверяемый кандидат.</param>
    /// <returns>Занятие, подготовленное для проверки ограничений.</returns>
    private static GeneratedLesson CreateValidationLesson(
        LessonCandidate candidate)
    {
        var task = candidate.WeeklyTask.Task;

        return new GeneratedLesson
        {
            GroupId = task.GroupId,
            TeacherId = task.TeacherId,
            DisciplineId = task.DisciplineId,
            RoomId = 0,
            Date = candidate.Date,
            TimeSlotId = candidate.TimeSlot.Id,
            Type = task.Type,
            GroupPart = task.GroupPart
        };
    }
}