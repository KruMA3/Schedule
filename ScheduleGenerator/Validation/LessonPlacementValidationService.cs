using ScheduleGenerator.Models.Input;
using ScheduleGenerator.Models.Internal;
using ScheduleGenerator.Models.Output;

namespace ScheduleGenerator.Validation;

/// <summary>
/// Выполняет комплексную проверку возможности размещения занятия.
/// </summary>
public sealed class LessonPlacementValidationService
{
    private readonly LessonCandidateValidationService _candidateValidation;
    private readonly LessonRoomCandidateValidationService _roomValidation;

    /// <summary>
    /// Создаёт экземпляр сервиса комплексной проверки размещения.
    /// </summary>
    public LessonPlacementValidationService(
        LessonCandidateValidationService candidateValidation,
        LessonRoomCandidateValidationService roomValidation)
    {
        ArgumentNullException.ThrowIfNull(candidateValidation);
        ArgumentNullException.ThrowIfNull(roomValidation);

        _candidateValidation = candidateValidation;
        _roomValidation = roomValidation;
    }

    /// <summary>
    /// Проверяет возможность полного размещения занятия.
    /// </summary>
    public bool IsValid(
        LessonRoomCandidate candidate,
        StudyCalendar calendar,
        IReadOnlyCollection<GroupInput> groups,
        IReadOnlyList<TeacherInput> teachers,
        IReadOnlyList<TeacherSubjectInput> assignments,
        IReadOnlyList<TimeSlot> timeSlots,
        IReadOnlyList<GeneratedLesson> scheduledLessons)
    {
        ArgumentNullException.ThrowIfNull(candidate);

        ArgumentNullException.ThrowIfNull(calendar);
        ArgumentNullException.ThrowIfNull(groups);
        ArgumentNullException.ThrowIfNull(teachers);
        ArgumentNullException.ThrowIfNull(assignments);
        ArgumentNullException.ThrowIfNull(timeSlots);
        ArgumentNullException.ThrowIfNull(scheduledLessons);

        if (!_candidateValidation.IsValid(
                candidate.Candidate,
                calendar,
                teachers,
                assignments,
                timeSlots,
                scheduledLessons))
        {
            return false;
        }

        return _roomValidation.IsValid(
            candidate,
            groups,
            scheduledLessons,
            timeSlots);
    }
}