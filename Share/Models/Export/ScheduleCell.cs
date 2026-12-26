using Share.Enum;
using Share.Models;

namespace RestAPI.Models.Export
{
    /// <summary>
    /// Представляет занятие для экспорта в PDF
    /// </summary>
    public class ScheduleCell
    {
        /// <summary>
        /// Идентификатор записи расписания
        /// </summary>
        public int ScheduleId { get; set; }

        /// <summary>
        /// Идентификатор учебной группы
        /// </summary>
        public int GroupId { get; set; }

        /// <summary>
        /// Название учебной группы
        /// </summary>
        public string GroupName { get; set; } = string.Empty;

        /// <summary>
        /// День недели (1–7)
        /// </summary>
        public int DayOfWeek { get; set; }

        /// <summary>
        /// Номер пары
        /// </summary>
        public int PairNumber { get; set; }

        /// <summary>
        /// Тип недели: каждая, чётная или нечётная
        /// </summary>
        public TypeWeek TypeWeek { get; set; }

        /// <summary>
        /// Тип занятия
        /// </summary>
        public PairType PairType { get; set; }

        /// <summary>
        /// Номер учебного семестра
        /// </summary>
        public int AcademicTerm { get; set; }

        /// <summary>
        /// Названия дисциплин
        /// </summary>
        public List<string> DisciplineNames { get; set; } = new();

        /// <summary>
        /// ФИО преподавателей
        /// </summary>
        public List<string> TeacherNames { get; set; } = new();

        /// <summary>
        /// Номера аудиторий
        /// </summary>
        public List<string> RoomNumbers { get; set; } = new();

        /// <summary>
        /// Разделение группы: вся группа, первая подгруппа или вторая подгруппа
        /// </summary>
        public GroupScope GroupScope { get; set; }

        /// <summary>
        /// Дата
        /// </summary>
        public DateOnly Date { get; set; }
    }
}