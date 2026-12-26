namespace ScheduleGenerator.Models.Input
{
    /// <summary>
    /// Содержит входные данные об учебной группе,
    /// необходимые для генерации расписания.
    /// </summary>
    public sealed class GroupInput
    {
        /// <summary>
        /// Уникальный идентификатор учебной группы.
        /// </summary>
        public required int Id { get; init; }

        /// <summary>
        /// Название или обозначение учебной группы.
        /// </summary>
        public required string Name { get; init; }

        /// <summary>
        /// Количество студентов в учебной группе.
        /// Используется при подборе аудиторий по вместимости.
        /// </summary>
        public required int StudentCount { get; init; }
    }
}