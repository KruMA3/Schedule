using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace Share.Models
{
    /// <summary>
    /// Представляет связь занятия с аудиторией.
    /// </summary>
    public class ScheduleRooms
    {
        /// <summary>
        /// Уникальный идентификатор связи.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Идентификатор аудитории.
        /// </summary>
        public int RoomId { get; set; }

        /// <summary>
        /// Идентификатор занятия.
        /// </summary>
        public int ScheduleId { get; set; }

        /// <summary>
        /// Аудитория, связанная с занятием.
        /// </summary>
        [ValidateNever]
        public Rooms Room { get; set; }

        /// <summary>
        /// Занятие, к которому относится аудитория.
        /// </summary>
        [ValidateNever]
        public Schedule Schedule { get; set; }
    }
}