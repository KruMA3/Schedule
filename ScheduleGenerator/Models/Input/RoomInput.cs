namespace ScheduleGenerator.Models.Input
{

    /// <summary>
    /// Содержит входные данные об аудитории,
    /// необходимые для генерации расписания.
    /// </summary>
    public sealed class RoomInput
    {
        /// <summary>
        /// Уникальный идентификатор аудитории.
        /// </summary>
        public required int Id { get; init; }

        /// <summary>
        /// Номер или обозначение аудитории.
        /// </summary>
        public required string Number { get; init; }

        /// <summary>
        /// Максимальное количество студентов,
        /// которое может вместить аудитория.
        /// </summary>
        public required int Capacity { get; init; }

        /// <summary>
        /// Идентификатор типа аудитории.
        /// Используется для проверки соответствия аудитории
        /// требованиям учебного занятия.
        /// </summary>
        public required int RoomTypeId { get; init; }
    }
}