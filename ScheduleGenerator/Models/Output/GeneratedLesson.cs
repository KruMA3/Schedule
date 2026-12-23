namespace ScheduleGenerator.Models.Output
{
    /// <summary>
    /// Содержит информацию о занятии,
    /// успешно размещённом генератором в расписании.
    /// </summary>
    public sealed class GeneratedLesson
    {
        /// <summary>
        /// Идентификатор учебной группы.
        /// </summary>
        public required int GroupId { get; init; }

        /// <summary>
        /// Идентификатор преподавателя, проводящего занятие.
        /// </summary>
        public required int TeacherId { get; init; }

        /// <summary>
        /// Идентификатор учебной дисциплины.
        /// </summary>
        public required int DisciplineId { get; init; }

        /// <summary>
        /// Идентификатор аудитории, в которой проводится занятие.
        /// </summary>
        public required int RoomId { get; init; }

        /// <summary>
        /// Конкретная дата проведения занятия.
        /// </summary>
        public required DateOnly Date { get; init; }

        /// <summary>
        /// Идентификатор временного интервала,
        /// в который назначено занятие.
        /// </summary>
        public required int TimeSlotId { get; init; }

        /// <summary>
        /// Вид учебного занятия: лекция, практика или курсовая работа.
        /// </summary>
        public required LessonType Type { get; init; }

        /// <summary>
        /// Часть группы, для которой проводится занятие.
        /// </summary>
        public required GroupPart GroupPart { get; init; }
    }
}