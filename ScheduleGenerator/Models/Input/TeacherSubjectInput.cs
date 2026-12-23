namespace ScheduleGenerator.Models.Input
{

    /// <summary>
    /// Содержит информацию о распределении учебной нагрузки
    /// преподавателя по дисциплине и учебной группе.
    /// </summary>
    public sealed class TeacherSubjectInput
    {
        /// <summary>
        /// Уникальный идентификатор записи учебной нагрузки.
        /// </summary>
        public required int Id { get; init; }

        /// <summary>
        /// Идентификатор преподавателя,
        /// которому назначена учебная нагрузка.
        /// </summary>
        public required int TeacherId { get; init; }

        /// <summary>
        /// Идентификатор учебной группы,
        /// для которой проводится занятие.
        /// </summary>
        public required int GroupId { get; init; }

        /// <summary>
        /// Идентификатор учебной дисциплины,
        /// по которой назначена нагрузка.
        /// </summary>
        public required int DisciplineId { get; init; }

        /// <summary>
        /// Общее количество академических часов лекций
        /// по данной дисциплине для указанной группы.
        /// </summary>
        public required int LectureHours { get; init; }

        /// <summary>
        /// Общее количество академических часов практических занятий
        /// по данной дисциплине для указанной группы.
        /// </summary>
        public required int PracticeHours { get; init; }

        /// <summary>
        /// Общее количество академических часов курсовой работы
        /// по данной дисциплине для указанной группы.
        /// </summary>
        public required int CourseHours { get; init; }
    }
}