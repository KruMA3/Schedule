using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Share.Models
{
    /// <summary>
    /// Представляет учебное помещение.
    /// </summary>
    public class Rooms
    {
        /// <summary>
        /// Идентификатор помещения.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Номер помещения.
        /// </summary>
        [Required(ErrorMessage = "Номер помещения обязателен для заполнения")]
        [StringLength(50, ErrorMessage = "Номер помещения не должен превышать 50 символов")]
        public string Number { get; set; } = string.Empty;

        /// <summary>
        /// Количество мест в помещении.
        /// </summary>
        [Range(1, int.MaxValue, ErrorMessage = "Количество мест должно быть больше нуля")]
        public int CountPlace { get; set; }

        /// <summary>
        /// Идентификатор типа помещения.
        /// </summary>
        public int TypeRoomsId { get; set; }

        /// <summary>
        /// Идентификатор сектора.
        /// </summary>
        public int SectorsId { get; set; }

        /// <summary>
        /// Тип помещения.
        /// </summary>
        [JsonIgnore]
        [ValidateNever]
        public TypeRooms TypeRooms { get; set; } = null!;

        /// <summary>
        /// Сектор помещения.
        /// </summary>
        [JsonIgnore]
        [ValidateNever]
        public Sectors Sectors { get; set; } = null!;
    }
}
