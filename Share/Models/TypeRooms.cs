using System.ComponentModel.DataAnnotations;

namespace Share.Models
{
    /// <summary>
    /// Представляет тип учебного помещения.
    /// </summary>
    public class TypeRooms
    {
        /// <summary>
        /// Идентификатор типа помещения.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Название типа помещения.
        /// </summary>
        [Required(ErrorMessage = "Название типа помещения обязательно для заполнения")]
        [StringLength(255, ErrorMessage = "Название типа помещения не должно превышать 255 символов")]
        public string TypeName { get; set; } = string.Empty;

        /// <summary>
        /// Список помещений данного типа.
        /// </summary>
        public ICollection<Rooms> Rooms { get; set; } = new List<Rooms>();
    }
}
