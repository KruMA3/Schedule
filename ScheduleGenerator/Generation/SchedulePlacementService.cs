using ScheduleGenerator.Models.Input;
using ScheduleGenerator.Models.Internal;
using ScheduleGenerator.Models.Output;
using ScheduleGenerator.Validation;

namespace ScheduleGenerator.Generation
{
    /// <summary>
    /// Выполняет размещение подготовленных расписаний занятий в расписании с использованием поиска с возвратом
    /// </summary>
    public class SchedulePlacementService
    {
        private readonly LessonPlacementValidationService _placementValidation;

        /// <summary>
        /// Создает cервис размещения занятий
        /// </summary>
        public SchedulePlacementService(
            LessonPlacementValidationService placementValidation)
        {
            ArgumentNullException.ThrowIfNull(placementValidation);

            _placementValidation = placementValidation;
        }

        /// <summary>
        /// Запускает размещение подготовленных заданий.
        /// </summary>
        public GenerationResult Generate(
            GenerationRequest request,
            LessonGenerationPreparationResult preparation)
        {
            ArgumentNullException.ThrowIfNull(request);
            ArgumentNullException.ThrowIfNull(preparation);

            throw new NotImplementedException();
        }
        
        /// <summary>
        /// Преобразует выбранный вариант размещения в готовое задание
        /// </summary>
        private static GeneratedLesson CreateGeneratedLesson(
            LessonRoomCandidate candidate)
        {
            ArgumentNullException.ThrowIfNull(candidate);

            var task = candidate.Candidate.WeeklyTask.Task;

            return new GeneratedLesson
            {
                GroupId = task.GroupId,
                TeacherId = task.TeacherId,
                DisciplineId = task.DisciplineId,
                RoomId = candidate.Room.Id,
                Date = candidate.Candidate.Date,
                TimeSlotId = candidate.Candidate.TimeSlot.Id,
                Type = task.Type,
                GroupPart = task.GroupPart
            };
        }
    }
}
