
using System.ComponentModel.DataAnnotations;

namespace Share.Models
{
    /// <summary>
    /// Представляет временной сектор расписания.
    /// </summary>
    public class Sectors
    {
        /// <summary>
        /// Идентификатор сектора.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Название сектора.
        /// </summary>
        [Required(ErrorMessage = "Название сектора обязательно для заполнения")]
        [StringLength(255, ErrorMessage = "Название сектора не должно превышать 255 символов")]
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Время начала сектора.
        /// </summary>
        public TimeSpan StartTime { get; set; }

        /// <summary>
        /// Время окончания сектора.
        /// </summary>
        public TimeSpan EndTime { get; set; }
        /// <summary>
        /// Название сектора.
        /// </summary>
        public string SectorName { get; set; } = string.Empty;
    }
}
