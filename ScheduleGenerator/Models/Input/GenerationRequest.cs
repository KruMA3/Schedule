namespace ScheduleGenerator.Models.Input
{

    /// <summary>
    /// Содержит полный набор входных данных,
    /// необходимых для генерации расписания на семестр.
    /// </summary>
    public sealed class GenerationRequest
    {
        /// <summary>
        /// Номер учебного семестра.
        /// </summary>
        public required int AcademicTermNumber { get; init; }

        /// <summary>
        /// Дата начала учебного семестра.
        /// </summary>
        public required DateOnly SemesterStart { get; init; }

        /// <summary>
        /// Дата окончания учебного семестра.
        /// </summary>
        public required DateOnly SemesterEnd { get; init; }

        /// <summary>
        /// Список учебных групп, для которых необходимо составить расписание.
        /// </summary>
        public required IReadOnlyList<GroupInput> Groups { get; init; }

        /// <summary>
        /// Список преподавателей, участвующих в составлении расписания.
        /// </summary>
        public required IReadOnlyList<TeacherInput> Teachers { get; init; }

        /// <summary>
        /// Список дисциплин, по которым необходимо распределить занятия.
        /// </summary>
        public required IReadOnlyList<DisciplineInput> Disciplines { get; init; }

        /// <summary>
        /// Список аудиторий, доступных для проведения занятий.
        /// </summary>
        public required IReadOnlyList<RoomInput> Rooms { get; init; }

        /// <summary>
        /// Список временных интервалов, доступных для проведения занятий.
        /// </summary>
        public required IReadOnlyList<TimeSlotInput> TimeSlots { get; init; }

        /// <summary>
        /// Список назначений учебной нагрузки преподавателям и группам.
        /// </summary>
        public required IReadOnlyList<TeacherSubjectInput> TeachingAssignments { get; init; }
    }
}