using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.Text.Json.Serialization;

namespace Share.Models
{
    /// <summary>
    /// Представляет связь преподавателя, дисциплины и группы.
    /// </summary>
    public class TeacherSubjects
    {
        /// <summary>
        /// Уникальный идентификатор связи.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Идентификатор дисциплины.
        /// </summary>
        public int DisciplinesId { get; set; }

        /// <summary>
        /// Идентификатор преподавателя.
        /// </summary>
        public int TeacherId { get; set; }

        /// <summary>
        /// Идентификатор группы.
        /// </summary>
        public int GroupId { get; set; }

        /// <summary>
        /// Количество часов практических занятий.
        /// </summary>
        public int PracticeTime { get; set; }

        /// <summary>
        /// Количество часов лекций.
        /// </summary>
        public int LectureTime { get; set; }

        /// <summary>
        /// Количество часов курсовой работы.
        /// </summary>
        public int CourseTime { get; set; }

        /// <summary>
        /// Дисциплина.
        /// </summary>
        [ValidateNever]
        public Disciplines Disciplines { get; set; }

        /// <summary>
        /// Преподаватель.
        /// </summary>
        [JsonIgnore]
        [ValidateNever]
        public Teacher Teacher { get; set; }

        /// <summary>
        /// Группа.
        /// </summary>
        [JsonIgnore]
        [ValidateNever]
        public Group Group { get; set; }

        /// <summary>
        /// Связи с занятиями расписания.
        /// </summary>
        [JsonIgnore]
        public ICollection<ScheduleTeachers> ScheduleTeachers { get; set; }
            = new List<ScheduleTeachers>();

        /// <summary>
        /// Связи с заменами занятий.
        /// </summary>
        [JsonIgnore]
        public ICollection<SubstitutionTeachers> SubstitutionTeachers { get; set; }
            = new List<SubstitutionTeachers>();
    }
}
