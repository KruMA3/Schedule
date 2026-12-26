using System.ComponentModel.DataAnnotations;

namespace Share.Models
{
    /// <summary>
    /// Представляет учебную группу.
    /// </summary>
    public class Group
    {
        /// <summary>
        /// Уникальный идентификатор учебной группы.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Название учебной группы.
        /// </summary>
        [Required(ErrorMessage = "Название группы обязательно для заполнения")]
        [StringLength(50, ErrorMessage = "Название группы не должно превышать 50 символов")]
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Название специальности, к которой относится учебная группа.
        /// </summary>
        [Required(ErrorMessage = "Название специальности обязательно для заполнения")]
        [StringLength(50, ErrorMessage = "Название специальности не должно превышать 50 символов")]
        public string Specialty { get; set; } = string.Empty;

        /// <summary>
        /// Год поступления группы.
        /// </summary>
        public DateTime EnrollmentYear { get; set; }

        /// <summary>
        /// Год обучения группы.
        /// </summary>
        public int Year { get; set; }

        /// <summary>
        /// Номер группы.
        /// </summary>
        public int GroupNumber { get; set; }

        /// <summary>
        /// Количество студентов в группе.
        /// </summary>
        public int Count { get; set; }
    }
}