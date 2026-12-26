namespace ScheduleGenerator.Models.Input;

/// <summary>
/// Описывает доступный временной интервал,
/// полученный из таблицы Sectors.
/// </summary>
public sealed class TimeSlotInput
{
    /// <summary>
    /// Уникальный идентификатор временного интервала.
    /// </summary>
    public required int Id { get; init; }

    /// <summary>
    /// Название временного интервала.
    /// </summary>
    public required string Name { get; init; }

    /// <summary>
    /// Название сектора, к которому относится интервал.
    /// </summary>
    public required string SectorName { get; init; }

    /// <summary>
    /// Номер пары, соответствующий временному интервалу.
    /// </summary>
    public required int NumberPair { get; init; }

    /// <summary>
    /// Время начала временного интервала.
    /// </summary>
    public required TimeOnly StartTime { get; init; }

    /// <summary>
    /// Время окончания временного интервала.
    /// </summary>
    public required TimeOnly EndTime { get; init; }
}