
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.Text.Json.Serialization;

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
        [JsonIgnore]
        [ValidateNever]
        public TeacherSubjects TeacherSubjects { get; set; }

        /// <summary>
        /// Занятие расписания.
        /// </summary>
        [JsonIgnore]
        [ValidateNever]
        public Schedule Schedule { get; set; }
    }
}
