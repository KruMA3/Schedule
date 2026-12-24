using ScheduleGenerator.Models.Input;
using ScheduleGenerator.Models.Internal;
using ScheduleGenerator.Preparation;
using ScheduleGenerator.Validation;

namespace ScheduleGenerator
{
    /// <summary>
    /// Координирует процесс генерации учебного расписания.
    /// </summary>
    public sealed class ScheduleGeneratorService
    {
        private readonly GenerationRequestValidator _validator;
        private readonly LessonPreparationService _preparationService;

        /// <summary>
        /// Создает экземпляр сервиса генерации расписания.
        /// </summary>
        public ScheduleGeneratorService(
            GenerationRequestValidator validator,
            LessonPreparationService preparationService)
        {
            _validator = validator;
            _preparationService = preparationService;
        }

        /// <summary>
        /// Проверяет входные данные и подготавливает учебную нагрузку.
        /// </summary>
        /// <param name="request"> Запрос на генерацию расписания.</param>
        /// <returms>Подготовленные требования к занятиям.</returms>
        public IReadOnlyList<LessonRequirement> PrepareRequirements(
            GenerationRequest request)
        { 
            _validator.Validate(request);

            return _preparationService.Prepare(
                request.TeachingAssignments);
        }

        ///<summary>
        /// Подготовка временных интервалов для генерации рассписания.
        /// </summary>
        /// <param name="request"> Запрос на генерацию расписания.</param>>
        /// <return>к внутренних временных интервалов.</return>
        public IReadOnlyList<TimeSlot> PrepareTimeSlot(
            GenerationRequest request)
        {
            _validator.Validate(request);

            return _preparationService.PrepareTimeSlots(request.TimeSlots);
        }
    }
}
