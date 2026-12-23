namespace ScheduleGenerator.Models.Input
{
    /// <summary>
    /// Описывает доступный временной интервал учебного дня,
    /// в который может быть назначено занятие.
    /// </summary>
    public sealed class TimeSlotInput
    {
        /// <summary>
        /// Уникальный идентификатор временного интервала.
        /// </summary>
        public required int Id { get; init; }

        /// <summary>
        /// День недели, к которому относится временной интервал.
        /// </summary>
        public required DayOfWeek DayOfWeek { get; init; }

        /// <summary>
        /// Порядковый номер пары в течение учебного дня.
        /// </summary>
        public required int PairNumber { get; init; }

        /// <summary>
        /// Время начала учебного интервала.
        /// </summary>
        public required TimeOnly StartTime { get; init; }

        /// <summary>
        /// Время окончания учебного интервала.
        /// </summary>
        public required TimeOnly EndTime { get; init; }
    }
}