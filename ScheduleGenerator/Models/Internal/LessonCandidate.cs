namespace ScheduleGenerator.Models.Internal
{

    /// <summary>
    /// Представляет возможный вариант размещения задания
    /// на определённую дату и временной интервал.
    /// </summary>
    public sealed class LessonCandidate
    {
        /// <summary>
        /// Задание, для которого формируется вариант размещения,
        /// вместе с номером назначенной учебной недели.
        /// </summary>
        public required WeeklyLessonTask WeeklyTask { get; init; }

        /// <summary>
        /// Конкретная дата предполагаемого проведения занятия.
        /// </summary>
        public required DateOnly Date { get; init; }

        /// <summary>
        /// Временной интервал, в который может быть размещено занятие.
        /// </summary>
        public required TimeSlot TimeSlot { get; init; }
    }

}