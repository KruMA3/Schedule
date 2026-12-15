using System.ComponentModel.DataAnnotations;

namespace Share.Models
{
    /// <summary>
    /// Предоставляет учебную дисциплину
    /// </summary>
    public class Disciplines
    {
        /// <summary>
        /// Уникальный идентификатор дисциплины
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Название дисциплины
        /// </summary>
        [Required(ErrorMessage = "Название дисциплины обязательно для заполнения")]
        [StringLength(50, ErrorMessage = "Название дисциплины не должно превышать 50 символов")]
        public string Name { get; set; }

        /// <summary>
        /// Код дисциплины
        /// </summary>
        [Required(ErrorMessage = "Код дисциплины обязателен для заполнения")]
        [StringLength(255, ErrorMessage = "Код дисциплины не должен превышать 255 символов")]
        public string Code { get; set; }

        /// <summary>
        /// Описание дисциплины
        /// </summary>
        [Required(ErrorMessage = "Описание дисциплины обязательно")]
        [StringLength(255, ErrorMessage = "Описание дисциплины не должно превышать 255 символов")]
        public string Description { get; set; }

        /// <summary>
        /// Критерии оценки дисциплины
        /// </summary>
        [Required(ErrorMessage = "Критерии оценивания обязателен для заполнения")]
        [StringLength(255, ErrorMessage = "Критерии оценивания не должен превышать 255 символов")]
        public string AssessmentCriteria { get; set; }
    }
}
