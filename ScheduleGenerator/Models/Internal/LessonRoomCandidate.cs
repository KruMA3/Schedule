using ScheduleGenerator.Models.Input;

namespace ScheduleGenerator.Models.Internal
{
    /// <summary>
    /// Представляет вариант размещения кандидата
    /// в определённой учебной аудитории.
    /// </summary>
    public sealed class LessonRoomCandidate
    {
        /// <summary>
        /// Вариант размещения задания на определённую дату
        /// и временной интервал.
        /// </summary>
        public required LessonCandidate Candidate { get; init; }

        /// <summary>
        /// Аудитория, в которой может проводиться занятие.
        /// </summary>
        public required RoomInput Room { get; init; }
    }
}