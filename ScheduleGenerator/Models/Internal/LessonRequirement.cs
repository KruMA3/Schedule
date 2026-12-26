namespace ScheduleGenerator.Models.Internal
{

    /// <summary>
    /// Описывает потребность в проведении занятий,
    /// сформированную на основе учебной нагрузки.
    /// </summary>
    public sealed class LessonRequirement
    {
        /// <summary>
        /// Идентификатор преподавателя, которому назначена нагрузка.
        /// </summary>
        public required int TeacherId { get; init; }

        /// <summary>
        /// Идентификатор учебной группы,
        /// для которой необходимо провести занятия.
        /// </summary>
        public required int GroupId { get; init; }

        /// <summary>
        /// Идентификатор учебной дисциплины,
        /// по которой необходимо провести занятия.
        /// </summary>
        public required int DisciplineId { get; init; }

        /// <summary>
        /// Вид занятия: лекция, практика или курсовая работа.
        /// </summary>
        public required LessonType Type { get; init; }

        /// <summary>
        /// Общее количество академических часов,
        /// которое необходимо распределить в течение семестра.
        /// </summary>
        public required int DurationAcademicHours { get; init; }
    }
}