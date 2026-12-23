namespace ScheduleGenerator.Models.Output;

/// <summary>
/// Содержит результат генерации расписания,
/// включая размещённые занятия, конфликты и предупреждения.
/// </summary>
public sealed class GenerationResult
{
    /// <summary>
    /// Итоговый статус генерации расписания.
    /// </summary>
    public required GenerationStatus Status { get; init; }

    /// <summary>
    /// Список занятий, размещённых генератором в расписании.
    /// </summary>
    public IReadOnlyList<GeneratedLesson> Lessons { get; init; }
        = Array.Empty<GeneratedLesson>();

    /// <summary>
    /// Список конфликтов, возникших в процессе генерации.
    /// </summary>
    public IReadOnlyList<GenerationConflict> Conflicts { get; init; }
        = Array.Empty<GenerationConflict>();

    /// <summary>
    /// Список предупреждений, не препятствующих генерации,
    /// но требующих внимания.
    /// </summary>
    public IReadOnlyList<GenerationWarning> Warnings { get; init; }
        = Array.Empty<GenerationWarning>();
}