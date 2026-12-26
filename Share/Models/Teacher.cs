using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Share.Models
{
    /// <summary>
    /// Модель преподавателя.
    /// </summary>
    public class Teacher
    {
        /// <summary>
        /// Локальный идентификатор преподавателя.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Идентификатор сотрудника во внешней системе.
        /// Может отсутствовать у локально созданных преподавателей.
        /// </summary>
        public int? ExternalId { get; set; }

        /// <summary>
        /// Имя преподавателя.
        /// </summary>
        [Required]
        [StringLength(255)]
        public string FirstName { get; set; } = string.Empty;

        /// <summary>
        /// Отчество преподавателя.
        /// Необязательно.
        /// </summary>
        [StringLength(255)]
        public string MiddleName { get; set; } = string.Empty;

        /// <summary>
        /// Фамилия преподавателя.
        /// </summary>
        [Required]
        [StringLength(255)]
        public string LastName { get; set; } = string.Empty;

        /// <summary>
        /// Идентификатор роли преподавателя.
        /// </summary>
        public int RoleId { get; set; }

        /// <summary>
        /// Роль преподавателя.
        /// </summary>
        [JsonIgnore]
        [ValidateNever]
        public Roles Role { get; set; } = null!;
    }
}
