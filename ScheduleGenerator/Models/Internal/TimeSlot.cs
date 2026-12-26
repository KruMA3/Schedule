namespace ScheduleGenerator.Models.Internal
{
    /// <summary>
    /// Внутреннее представление временного интервала,
    /// используемого при генерации расписания.
    /// </summary>
    public sealed class TimeSlot
    {
        /// <summary>
        /// Идентификатор временного интервала из исходных данных.
        /// </summary>
        public int Id { get; init; }

        /// <summary>
        /// Название временного интервала.
        /// </summary>
        public required string Name { get; init; }

        /// <summary>
        /// Название сектора, к которому относится интервал.
        /// </summary>
        public required string SectorName { get; init; }

        /// <summary>
        /// Номер учебной пары.
        /// </summary>
        public int NumberPair { get; init; }

        /// <summary>
        /// Время начала интервала.
        /// </summary>
        public TimeOnly StartTime { get; init; }

        /// <summary>
        /// Время окончания интервала.
        /// </summary>
        public TimeOnly EndTime { get; init; }

        /// <summary>
        /// Продолжительность временного интервала в минутах.
        /// </summary>
        public int DurationMinutes =>
            (int)(EndTime - StartTime).TotalMinutes;
    }
}
