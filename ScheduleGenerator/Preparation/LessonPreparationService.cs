
using ScheduleGenerator.Models;
using ScheduleGenerator.Models.Input;
using ScheduleGenerator.Models.Internal;

namespace ScheduleGenerator.Preparation;

/// <summary>
/// Подготавливает учебную нагрузку для дальнейшей генерации расписания.
/// </summary>
public sealed class LessonPreparationService
{
    /// <summary>
    /// Преобразует семестровую нагрузку преподавателей
    /// в отдельные требования по каждому виду занятий.
    /// </summary>
    /// <param name="assignments">
    /// Список назначений преподавателей на дисциплины и группы.
    /// </param>
    /// <returns>
    /// Список требований с количеством академических часов
    /// отдельно для лекций, практик и курсовых работ.
    /// </returns>
    /// <exception cref="ArgumentNullException">
    /// Возникает, если список равен null или содержит null.
    /// </exception>
    /// <exception cref="ArgumentOutOfRangeException">
    /// Возникает, если количество академических часов отрицательное.
    /// </exception>
    public IReadOnlyList<LessonRequirement> Prepare(
        IReadOnlyList<TeacherSubjectInput> assignments)
    {
        ArgumentNullException.ThrowIfNull(assignments);

        var requirements = new List<LessonRequirement>();

        foreach (var assignment in assignments)
        {
            ArgumentNullException.ThrowIfNull(assignment);

            AddRequirement(
                assignment,
                LessonType.Lecture,
                assignment.LectureHours,
                requirements);

            AddRequirement(
                assignment,
                LessonType.Practice,
                assignment.PracticeHours,
                requirements);

            AddRequirement(
                assignment,
                LessonType.Course,
                assignment.CourseHours,
                requirements);
        }

        return requirements.AsReadOnly();
    }

    /// <summary>
    /// Добавляет требование для указанного вида занятий,
    /// если количество академических часов больше нуля.
    /// </summary>
    private static void AddRequirement(
        TeacherSubjectInput assignment,
        LessonType type,
        int academicHours,
        List<LessonRequirement> requirements)
    {
        if (academicHours < 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(academicHours),
                "Количество академических часов не может быть отрицательным.");
        }

        if (academicHours == 0)
            return;

        requirements.Add(new LessonRequirement
        {
            TeacherId = assignment.TeacherId,
            GroupId = assignment.GroupId,
            DisciplineId = assignment.DisciplineId,
            Type = type,
            DurationAcademicHours = academicHours
        });
    }

    /// <summary>
    /// Преобразует входные временные интервалы
    /// во внутренние модели генератора.
    /// </summary>
    /// <param name="timeSlots">Входные временные интервалы.</param>
    /// <returns>Список внутренних временных интервалов.</returns>
    /// <exception cref="ArgumentNullException">
    /// Возникает, если список или один из его элементов равен null.
    /// </exception>
    public IReadOnlyList<TimeSlot> PrepareTimeSlots(
        IReadOnlyList<TimeSlotInput> timeSlots)
    {
        ArgumentNullException.ThrowIfNull(timeSlots);

        var result = new List<TimeSlot>();

        foreach (var slot in timeSlots)
        {
            ArgumentNullException.ThrowIfNull(slot);

            result.Add(new TimeSlot
            {
                Id = slot.Id,
                Name = slot.Name,
                SectorName = slot.SectorName,
                NumberPair = slot.NumberPair,
                StartTime = slot.StartTime,
                EndTime = slot.EndTime
            });
        }

        return result.AsReadOnly();
    }
}
