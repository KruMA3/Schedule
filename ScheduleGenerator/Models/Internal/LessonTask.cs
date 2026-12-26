namespace ScheduleGenerator.Models.Internal
{
    /// <summary>
    /// Представляет отдельное задание на проведение занятия,
    /// ещё не размещённое в расписании.
    /// </summary>
    public sealed class LessonTask
    {
        /// <summary>
        /// Идентификатор преподавателя.
        /// </summary>
        public required int TeacherId { get; init; }

        /// <summary>
        /// Идентификатор учебной группы.
        /// </summary>
        public required int GroupId { get; init; }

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
        /// По умолчанию занятие проводится для всей группы.
        /// </summary>
        public GroupPart GroupPart { get; init; } = GroupPart.WholeGroup;

        /// <summary>
        /// Количество академических часов,
        /// которое необходимо провести в рамках задания.
        /// </summary>
        public required int DurationAcademicHours { get; init; }
    }
}