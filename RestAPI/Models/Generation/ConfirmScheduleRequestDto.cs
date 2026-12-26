using System.ComponentModel.DataAnnotations;

namespace RestAPI.Models.Generation
{
    /// <summary>
    /// Запрос на подтверждение и сохранение расписания.
    /// </summary>
    public sealed class ConfirmScheduleRequestDto
    {
        /// <summary>
        /// Номер учебного семестра.
        /// </summary>
        [Range(1, int.MaxValue)]
        public int AcademicTermNumber { get; set; }

        /// <summary>
        /// Список занятий, которые необходимо сохранить.
        /// </summary>
        [Required]
        [MinLength(1, ErrorMessage = "Список занятий не может быть пустым.")]
        public List<ConfirmScheduleLessonDto> Lessons { get; set; }
            = new();
    }
}
