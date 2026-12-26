using Share.Enum;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Share.Models
{
    /// <summary>
    /// Представляет отдельное занятие в расписании.
    /// </summary>
    public class Schedule
    {
        /// <summary>
        /// Уникальный идентификатор занятия.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Номер пары.
        /// </summary>
        [Range(1, int.MaxValue, ErrorMessage = "Номер пары должен быть больше нуля")]
        public int NumberPair { get; set; }

        /// <summary>
        /// Номер учебного семестра.
        /// </summary>
        [Range(1, int.MaxValue, ErrorMessage = "Номер семестра должен быть больше нуля")]
        public int AcademicTerm { get; set; }

        /// <summary>
        /// Тип распределения занятия по группе.
        /// </summary>
        public PairType PairType { get; set; }
        /// Тип распределения групп.
        /// </summary>
        public GroupScope GroupScope { get; set; }

        /// <summary>
        /// День недели (от 1 до 7).
        /// </summary>
        [Range(1, 7, ErrorMessage = "День недели должен быть от 1 до 7")]
        public int DayOfWeek { get; set; }

        /// <summary>
        /// Тип учебной недели.
        /// </summary>
        public TypeWeek TypeWeek { get; set; }

        /// <summary>
        /// Дата занятия.
        /// </summary>
        public DateTime Date { get; set; }
        /// <summary>
        /// Тип пары.
        /// </summary>
        public PairType PairType { get; set; }

        /// <summary>
        /// Связанные аудитории.
        /// </summary>
        [JsonIgnore]
        public ICollection<ScheduleRooms> ScheduleRooms { get; set; }
            = new List<ScheduleRooms>();

        /// <summary>
        /// Связанные преподаватели и дисциплины.
        /// </summary>
        [JsonIgnore]
        public ICollection<ScheduleTeachers> ScheduleTeachers { get; set; }
            = new List<ScheduleTeachers>();
    }
}
