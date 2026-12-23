namespace ScheduleGenerator.Models.Output;

/// <summary>
/// Описывает предупреждение, возникшее во время генерации расписания.
/// </summary>
public sealed class GenerationWarning
{
    /// <summary>
    /// Код предупреждения, позволяющий определить его категорию
    /// и обработать соответствующим образом.
    /// </summary>
    public required string Code { get; init; }

    /// <summary>
    /// Текстовое описание предупреждения.
    /// </summary>
    public required string Message { get; init; }
}