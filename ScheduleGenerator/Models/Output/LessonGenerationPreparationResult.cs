using ScheduleGenerator.Models.Internal;

namespace ScheduleGenerator.Models.Output
{ 
    /// <summary>
    /// Содержит результаты подготовки данных перед генерацией расписания.
    /// </summary>
    public sealed class LessonGenerationPreparationResult
    {
        /// <summary>
        /// Подготовленные требования к проведению занятий.
        /// </summary>
        public required IReadOnlyList<LessonRequirement> Requirements { get; init; }

        /// <summary>
        /// Отдельные задания на проведение занятий.
        /// </summary>
        public required IReadOnlyList<LessonTask> Tasks { get; init; }

        /// <summary>
        /// Учебный календарь семестра.
        /// </summary>
        public required StudyCalendar Calendar { get; init; }

        /// <summary>
        /// Задания, распределённые по учебным неделям.
        /// </summary>
        public required IReadOnlyList<WeeklyLessonTask> WeeklyTasks { get; init; }

        /// <summary>
        /// Возможные варианты размещения заданий по датам и времени.
        /// </summary>
        public required IReadOnlyList<LessonCandidate> Candidates { get; init; }

        /// <summary>
        /// Варианты размещения заданий с подходящими аудиториями.
        /// </summary>
        public required IReadOnlyList<LessonRoomCandidate> RoomCandidates { get; init; }

        /// <summary>
        /// Временные интервалы, преобразованные во внутренние модели.
        /// </summary>
        public required IReadOnlyList<TimeSlot> TimeSlots { get; init; }
    }
}
