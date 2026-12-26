namespace ScheduleGenerator.Models.Output;

/// <summary>
/// Определяет результат выполнения генерации расписания.
/// </summary>
public enum GenerationStatus
{
    /// <summary>
    /// Все занятия успешно размещены.
    /// </summary>
    Success,

    /// <summary>
    /// Все занятия размещены, но некоторые пожелания не выполнены.
    /// </summary>
    SuccessWithWarnings,

    /// <summary>
    /// Не удалось разместить все занятия с соблюдением строгих ограничений.
    /// </summary>
    Failed
}