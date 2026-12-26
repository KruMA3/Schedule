namespace ScheduleGenerator.Models.Input
{

    /// <summary>
    /// Содержит входные данные о преподавателе,
    /// необходимые для генерации расписания.
    /// </summary>
    public sealed class TeacherInput
    {
        /// <summary>
        /// Уникальный идентификатор преподавателя.
        /// </summary>
        public required int Id { get; init; }

        /// <summary>
        /// Полное имя преподавателя.
        /// </summary>
        public required string FullName { get; init; }

        /// <summary>
        /// Максимальное допустимое количество пар преподавателя в день.
        /// </summary>
        public required int MaxPairsPerDay { get; init; }

        /// <summary>
        /// Идентификаторы временных интервалов,
        /// в которые преподаватель может проводить занятия.
        /// Null означает, что ограничения доступности не переданы.
        /// Пустая коллекция означает отсутствие доступных интервалов.
        /// </summary>
        public IReadOnlyList<int>? AvailableTimeSlotIds { get; init; }

        /// <summary>
        /// Идентификаторы предпочтительных временных интервалов.
        /// Используются как мягкое ограничение.
        /// </summary>
        public IReadOnlyList<int>? PreferredTimeSlotIds { get; init; }
            = Array.Empty<int>();
    }
}