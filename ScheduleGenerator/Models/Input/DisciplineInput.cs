namespace ScheduleGenerator.Models.Input
{
    /// <summary>
    /// Содержит входные данные об учебной дисциплине,
    /// необходимые для генерации расписания.
    /// </summary>
    public sealed class DisciplineInput
    {
        /// <summary>
        /// Уникальный идентификатор дисциплины.
        /// </summary>
        public required int Id { get; init; }

        /// <summary>
        /// Название учебной дисциплины.
        /// </summary>
        public required string Name { get; init; }
    }
}