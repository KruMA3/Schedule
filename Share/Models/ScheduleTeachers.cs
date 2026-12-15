
namespace Share.Models
{
    /// <summary>
    /// Представляет связь занятия с преподавателем и дисциплиной.
    /// </summary>
    public class ScheduleTeachers
    {
        /// <summary>
        /// Уникальный идентификатор связи.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Идентификатор преподавателя и дисциплины.
        /// </summary>
        public int TeacherSubjectsId { get; set; }

        /// <summary>
        /// Идентификатор занятия.
        /// </summary>
        public int ScheduleId { get; set; }

        /// <summary>
        /// Преподаватель и дисциплина.
        /// </summary>
        public TeacherSubjects TeacherSubjects { get; set; }

        /// <summary>
        /// Занятие расписания.
        /// </summary>
        public Schedule Schedule { get; set; }
    }
}
