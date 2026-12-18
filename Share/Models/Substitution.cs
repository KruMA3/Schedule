<<<<<<< HEAD
﻿
using Share.Enum;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
=======
﻿using Share.Enum;
using System.ComponentModel.DataAnnotations;
>>>>>>> 4fc064b (Изменение моделей)

namespace Share.Models
{
    /// <summary>
    /// Представляет замену занятия в расписании.
    /// </summary>
    public class Substitution
    {
        /// <summary>
        /// Уникальный идентификатор замены.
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
<<<<<<< HEAD
        /// Охват занятия: вся группа или подгруппа.
        /// </summary>
        public GroupScope GroupScope { get; set; }
=======
        /// Тип распределения занятия по группе.
        /// </summary>
        public PairType PairType { get; set; }
>>>>>>> 4fc064b (Изменение моделей)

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
        /// Дата замены.
        /// </summary>
        public DateTime Date { get; set; }

<<<<<<< HEAD

        /// <summary>
        /// Тип пары.
        /// </summary>
        public PairType PairType { get; set; }

        /// <summary>
        /// Связанные аудитории.
        /// </summary>
        [JsonIgnore]
=======
        /// <summary>
        /// Связанные аудитории.
        /// </summary>
>>>>>>> 4fc064b (Изменение моделей)
        public ICollection<SubstitutionRooms> SubstitutionRooms { get; set; }
            = new List<SubstitutionRooms>();

        /// <summary>
        /// Связанные преподаватели и дисциплины.
        /// </summary>
<<<<<<< HEAD
        [JsonIgnore]
=======
>>>>>>> 4fc064b (Изменение моделей)
        public ICollection<SubstitutionTeachers> SubstitutionTeachers { get; set; }
            = new List<SubstitutionTeachers>();
    }
}
