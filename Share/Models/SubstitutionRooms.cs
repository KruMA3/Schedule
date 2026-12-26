using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.Text.Json.Serialization;

namespace Share.Models
{
    /// <summary>
    /// Представляет связь замены занятия с аудиторией.
    /// </summary>
    public class SubstitutionRooms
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
        /// Идентификатор замены.
        /// </summary>
        public int SubstitutionId { get; set; }

        /// <summary>
        /// Аудитория, связанная с заменой.
        /// </summary>
        [ValidateNever]
        public Rooms Room { get; set; }

        /// <summary>
        /// Замена, к которой относится аудитория.
        /// </summary>
        [JsonIgnore]
        [ValidateNever]
        public Substitution Substitution { get; set; }
    }
}
