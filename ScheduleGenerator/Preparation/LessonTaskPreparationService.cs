using ScheduleGenerator.Models.Internal;

namespace ScheduleGenerator.Preparation;

/// <summary>
/// Преобразует требования к учебной нагрузке
/// в отдельные задания на проведение занятий.
/// </summary>
public sealed class LessonTaskPreparationService
{
    /// <summary>
    /// Разделяет требования на отдельные задания продолжительностью по два академических часа.
    /// Остаток в один академический час сохраняется как отдельное задание.
    /// </summary>
    /// <param name="requirements">Список требований к занятиям.</param>
    /// <returns>Список подготовленных заданий.</returns>
    public IReadOnlyList<LessonTask> Prepare(
        IReadOnlyList<LessonRequirement> requirements)
    {
        ArgumentNullException.ThrowIfNull(requirements);

        var tasks = new List<LessonTask>();

        foreach (var requirement in requirements)
        {
            ArgumentNullException.ThrowIfNull(requirement);

            if (requirement.DurationAcademicHours <= 0)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(requirements),
                    "Количество академических часов должно быть больше нуля.");
            }

            int remainingHours = requirement.DurationAcademicHours;

            while (remainingHours >= 2)
            {
                tasks.Add(CreateTask(requirement, 2));
                remainingHours -= 2;
            }

            if (remainingHours == 1)
            {
                tasks.Add(CreateTask(requirement, 1));
            }
        }

        return tasks.AsReadOnly();
    }

    /// <summary>
    /// Создаёт отдельное задание на основе требования.
    /// </summary>
    private static LessonTask CreateTask(
        LessonRequirement requirement,
        int durationAcademicHours)
    {
        return new LessonTask
        {
            TeacherId = requirement.TeacherId,
            GroupId = requirement.GroupId,
            DisciplineId = requirement.DisciplineId,
            Type = requirement.Type,
            DurationAcademicHours = durationAcademicHours
        };
    }
}