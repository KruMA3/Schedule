namespace ScheduleGenerator.Models.Internal
{
    /// <summary>
    /// Предоставляет одну учебную неделю семестра. 
    /// </summary>
    public sealed class StudyWeek
    {
        /// <summary>
        ///  Порядковый номер учебной недели семестра
        ///</summary>
        public int Number { get; init; }

        /// <summary>
        ///  Дата начала учебной недели.
        ///</summary>
        public DateOnly DateStart { get; init; }

        /// <summary>
        ///  Дата конца учебной недели.
        ///</summary>
        public DateOnly DateEnd { get; init; }

        /// <summary>
        ///  Определение четности недели
        ///</summary>
        public bool IsEven => Number % 2 == 0;

    }
}
