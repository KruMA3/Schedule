namespace ScheduleGenerator.Models.Output;

/// <summary>
/// Определяет результат выполнения генерации расписания.
/// </summary>
public enum GenerationStatus
{
    /// <summary>
    /// Расписание успешно сформировано.
    /// </summary>
    Success,

    /// <summary>
    /// Удалось сформировать только часть расписания.
    /// </summary>
    Partial,

    /// <summary>
    /// Не удалось сформировать расписание.
    /// </summary>
    Failed
}