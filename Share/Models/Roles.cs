using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Share.Models
{
    /// <summary>
    /// Представляет роль пользователя системы.
    /// </summary>
    public class Roles
    {
        /// <summary>
        /// Уникальный идентификатор роли
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Название роли
        /// </summary>
        [Required(ErrorMessage = "Название роли обязательно")]
        [StringLength(255)]
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Преподаватели с данной ролью
        /// </summary>
        [JsonIgnore]
        public ICollection<Teacher> Teachers { get; set; } = new List<Teacher>();
    }
}