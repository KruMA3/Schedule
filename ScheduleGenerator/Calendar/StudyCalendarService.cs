using ScheduleGenerator.Models.Internal;

namespace ScheduleGenerator.Calendar
{
    /// <summary>
    /// Формирует учебный календарь на основе дат семестра.
    /// </summary>
    public class StudyCalendarService
    {
        /// <summary>
        /// Создает учебный календарь семестра с последовательной нумерацией учебных недель.
        /// </summary>
        /// <param name="semesterStart">Дата начала семестра</param>
        /// <param name="semesterEnd">Дата окончания семестра</param>
        /// <returns>Сформированный учебный календарь.</returns>
        /// <exception cref="ArgumentException">
        /// Возникает, если дата начала семестра позже даты окончания.
        /// </exception>
        public StudyCalendar Build(
            DateOnly semesterStart,
            DateOnly semesterEnd)
        {
            if(semesterStart > semesterEnd)
            {
                throw new ArgumentException(
                    "Дата начала семестра не может быть позже даты окончания.");
            }

            var weeks = new List<StudyWeek>();

            var currentStart = semesterStart;
            var weekNumber = 1;

            while(currentStart <= semesterEnd)
            {
                int dayUntilSunday = ((int)DayOfWeek.Sunday - (int)currentStart.DayOfWeek + 7) % 7;

                var currentEnd = currentStart.AddDays(dayUntilSunday);

                if (currentEnd > semesterEnd)
                    currentEnd = semesterEnd;

                weeks.Add(new StudyWeek
                {
                    Number = weekNumber,
                    DateStart = currentStart,
                    DateEnd = currentEnd,
                });

                currentStart = currentEnd.AddDays(1);
                weekNumber++;
            }
            return new StudyCalendar
            {
                SemesterStart = semesterStart,
                SemesterEnd = semesterEnd,
                Weeks = weeks.AsReadOnly()
            };
        }


        /// <summary>
        /// Возвращает список учебных дат недели, исключая воскресенье.
        /// </summary>
        /// <param name="week">Учебная неделя.</param>
        /// <returns>Список учебных дат с понедельника по субботу.</returns>
        public IReadOnlyList<DateOnly> GetStudyDates(StudyWeek week)
        {
            ArgumentNullException.ThrowIfNull(week);

            var studyDates = new List<DateOnly>();

            for (var date = week.DateStart;
                 date <= week.DateEnd;
                 date = date.AddDays(1))
            {
                if (date.DayOfWeek == DayOfWeek.Sunday)
                    continue;

                studyDates.Add(date);
            }

            return studyDates.AsReadOnly();
        }
    }
}
