namespace ScheduleGenerator.Models.Output;

/// <summary>
/// Описывает конфликт, обнаруженный во время генерации расписания.
/// </summary>
public sealed class GenerationConflict
{
    /// <summary>
    /// Код конфликта, позволяющий определить его категорию
    /// и обработать соответствующим образом.
    /// </summary>
    public required string Code { get; init; }

    /// <summary>
    /// Текстовое описание возникшего конфликта.
    /// </summary>
    public required string Message { get; init; }
}