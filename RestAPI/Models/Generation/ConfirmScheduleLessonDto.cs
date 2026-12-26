using ScheduleGenerator.Models;
using System.ComponentModel.DataAnnotations;

namespace RestAPI.Models.Generation
{
    /// <summary>
    /// Описывает занятие, передаваемое для подтверждения расписания.
    /// </summary>
    public sealed class ConfirmScheduleLessonDto
    {
        /// <summary>
        /// Идентификатор учебной группы.
        /// </summary>
        [Range(1, int.MaxValue)]
        public int GroupId { get; set; }

        /// <summary>
        /// Идентификатор преподавателя.
        /// </summary>
        [Range(1, int.MaxValue)]
        public int TeacherId { get; set; }

        /// <summary>
        /// Идентификатор дисциплины.
        /// </summary>
        [Range(1, int.MaxValue)]
        public int DisciplineId { get; set; }

        /// <summary>
        /// Идентификатор аудитории.
        /// </summary>
        [Range(1, int.MaxValue)]
        public int RoomId { get; set; }

        /// <summary>
        /// Конкретная дата занятия.
        /// </summary>
        public required DateOnly Date { get; set; }

        /// <summary>
        /// Идентификатор временного интервала.
        /// </summary>
        [Range(1, int.MaxValue)]
        public int TimeSlotId { get; set; }

        /// <summary>
        /// Номер пары, соответствующий временному интервалу.
        /// </summary>
        [Range(1, int.MaxValue)]
        public int NumberPair { get; set; }

        /// <summary>
        /// Вид учебного занятия.
        /// </summary>
        [EnumDataType(typeof(LessonType))]
        public required LessonType Type { get; set; }

        /// <summary>
        /// Часть группы, для которой проводится занятие.
        /// </summary>
        [EnumDataType(typeof(GroupPart))]
        public required GroupPart GroupPart { get; set; }
    }
}
