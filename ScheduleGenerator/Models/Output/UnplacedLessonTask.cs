namespace ScheduleGenerator.Models.Output
{
    /// <summary>
    /// Описывает задание на занятие, которое не удалось разместить.
    /// </summary>
    public sealed class UnplacedLessonTask
    {
        /// <summary>
        /// Идентификатор задания на конкретную учебную неделю.
        /// </summary>
        public required int WeeklyTaskId { get; init; }

        /// <summary>
        /// Номер учебной недели.
        /// </summary>
        public required int WeekNumber { get; init; }

        /// <summary>
        /// Идентификатор группы.
        /// </summary>
        public required int GroupId { get; init; }

        /// <summary>
        /// Идентификатор преподавателя.
        /// </summary>
        public required int TeacherId { get; init; }

        /// <summary>
        /// Идентификатор дисциплины.
        /// </summary>
        public required int DisciplineId { get; init; }

        /// <summary>
        /// Тип занятия.
        /// </summary>
        public required LessonType Type { get; init; }

        /// <summary>
        /// Часть группы, для которой предназначено занятие.
        /// </summary>
        public required GroupPart GroupPart { get; init; }

        /// <summary>
        /// Продолжительность занятия в академических часах.
        /// </summary>
        public required int DurationAcademicHours { get; init; }
    }
}
