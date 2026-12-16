using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Share.Models
{
    /// <summary>
    /// Представляет преподавателя.
    /// </summary>
    public class Teacher
    {
        /// <summary>
        /// Уникальный идентификатор преподавателя.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Имя преподавателя.
        /// </summary>
        [Required(ErrorMessage = "Имя преподавателя обязательно")]
        [StringLength(255)]
        public string FirstName { get; set; } = string.Empty;

        /// <summary>
        /// Отчество преподавателя.
        /// </summary>
        [Required(ErrorMessage = "Отчество преподавателя обязательно")]
        [StringLength(255)]
        public string MiddleName { get; set; } = string.Empty;

        /// <summary>
        /// Фамилия преподавателя.
        /// </summary>
        [Required(ErrorMessage = "Фамилия преподавателя обязательна")]
        [StringLength(255)]
        public string LastName { get; set; } = string.Empty;

        /// <summary>
        /// Почта преподавателя.
        /// </summary>
        [Required(ErrorMessage = "Email обязателен")]
        [StringLength(255)]
        [EmailAddress(ErrorMessage = "Некорректный формат Email")]
        public string Email { get; set; } = string.Empty;

        /// <summary>
        /// Идентификатор роли преподавателя.
        /// </summary>
        public int RoleId { get; set; }

        /// <summary>
        /// Пользовательская роль преподавателя.
        /// </summary>
        [JsonIgnore]
        [ValidateNever]
        public Roles Role { get; set; } = null!;

        /// <summary>
        /// Пароль преподавателя.
        /// </summary>
        [Required(ErrorMessage = "Пароль обязателен")]
        [StringLength(255)]
        public string Password { get; set; } = string.Empty;
    }
}