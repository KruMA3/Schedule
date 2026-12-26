namespace ScheduleGenerator.Models.Internal
{
    /// <summary>
    /// Предоставляет учебный календарь семестра.
    /// </summary>
    public sealed class StudyCalendar
    {
        /// <summary>
        /// Дата начала семестра.
        /// </summary>
        public DateOnly SemesterStart { get; init; }

        /// <summary>
        /// Дата конца семестра.
        /// </summary>
        public DateOnly SemesterEnd { get; init; }

        /// <summary>
        /// Список учебных недель семестра.
        /// </summary>
        public IReadOnlyList<StudyWeek> Weeks { get; init; }
            = Array.Empty<StudyWeek>();

        /// <summary>
        /// Общее количество учебных недель семестра.
        /// </summary>
        public int WeekCount => Weeks.Count;

        /// <summary>
        /// Находит учебную неделю, в которую входит указанная дата.
        /// </summary>
        /// <param name="date">Дата, для которой требуется найти учебную неделю.</param>
        /// <returns>
        /// Найденная учебная неделя или null, если дата не относится ни к одной учебной неделе семестра.
        /// </returns>
        public StudyWeek? FindWeek(DateOnly date)
        {
            return Weeks.FirstOrDefault(week =>
                date >= week.DateStart && date <= week.DateEnd);
        }
    }
}
