using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.Text.Json.Serialization;

namespace Share.Models
{
    /// <summary>
    /// Представляет связь замены занятия с преподавателем и дисциплиной.
    /// </summary>
    public class SubstitutionTeachers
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
        /// Идентификатор замены.
        /// </summary>
        public int SubstitutionId { get; set; }

        /// <summary>
        /// Связь преподавателя с дисциплиной.
        /// </summary>
        [ValidateNever]
        public TeacherSubjects TeacherSubjects { get; set; }

        /// <summary>
        /// Замена, к которой относится преподаватель.
        /// </summary>
        [JsonIgnore]
        [ValidateNever]
        public Substitution Substitution { get; set; }
    }
}
