
using ScheduleGenerator.Models;
using ScheduleGenerator.Models.Input;
using ScheduleGenerator.Models.Internal;
using ScheduleGenerator.Models.Output;
using ScheduleGenerator.Optimization;
using ScheduleGenerator.Validation;

namespace ScheduleGenerator.Generation
{
    /// <summary>
    /// Выполняет размещение подготовленных расписаний занятий
    /// с использованием поиска с возвратом.
    /// </summary>
    public class SchedulePlacementService
    {
        private readonly LessonPlacementValidationService _placementValidation;
        private readonly LessonPlacementScoringService _placementScoring;

        /// <summary>
        /// Создает сервис размещения занятий.
        /// </summary>
        public SchedulePlacementService(
            LessonPlacementValidationService placementValidation,
            LessonPlacementScoringService placementScoring)
        {
            ArgumentNullException.ThrowIfNull(placementValidation);
            ArgumentNullException.ThrowIfNull(placementScoring);

            _placementValidation = placementValidation;
            _placementScoring = placementScoring;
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

            var tasks = preparation.WeeklyTasks;

            var candidateByTask = GroupCandidatesByTask(
                preparation.RoomCandidates);

            var tasksWithoutCandidates = tasks
                .Where(task => !candidateByTask[task.Id].Any())
                .ToList();

            // Занятия, используемые для проверки ограничений.
            var scheduledLessons = new List<GeneratedLesson>();

            // Кандидаты, сохраняющие связь с исходными заданиями.
            var scheduledCandidates = new List<LessonRoomCandidate>();

            // Лучший найденный набор размещённых кандидатов.
            var bestScheduledCandidates = new List<LessonRoomCandidate>();

            var conflicts = new List<GenerationConflict>();

            foreach (var task in tasksWithoutCandidates)
            {
                conflicts.Add(new GenerationConflict
                {
                    Code = "NoPlacementCandidates",
                    Message = $"Для задания {task.Id} не найдено ни одного допустимого варианта размещения."
                });
            }

            var tasksToPlace = tasks
                .Where(task => candidateByTask[task.Id].Any())
                .OrderBy(task => candidateByTask[task.Id].Count())
                .ToList();

            bool isSuccess = TryPlaceTasks(
                tasksToPlace,
                0,
                candidateByTask,
                request,
                preparation,
                scheduledLessons,
                scheduledCandidates,
                bestScheduledCandidates);

            // Выбираем полный результат или лучший частичный вариант.
            var resultCandidates = isSuccess
                ? scheduledCandidates
                : bestScheduledCandidates;

            // Преобразуем выбранные кандидаты в итоговые занятия.
            var resultLessons = resultCandidates
                .Select(CreateGeneratedLesson)
                .ToList();

            // Получаем идентификаторы успешно размещённых заданий.
            var placedTaskIds = resultCandidates
                .Select(candidate => candidate.Candidate.WeeklyTask.Id)
                .ToHashSet();

            // Определяем задания, которые не удалось разместить.
            var unplacedTasks = tasks
                .Where(task => !placedTaskIds.Contains(task.Id))
                .ToList();

            // Преобразуем неразмещённые задания в выходные модели.
            var resultUnplacedTasks = unplacedTasks
                .Select(CreateUnplacedLessonTask)
                .ToList();

            // Добавляем конфликты для заданий, которые имели кандидатов,
            // но не смогли быть размещены с соблюдением ограничений.
            foreach (var task in unplacedTasks.Where(
                task => !tasksWithoutCandidates.Any(
                    item => item.Id == task.Id)))
            {
                conflicts.Add(new GenerationConflict
                {
                    Code = "NoValidPlacement",
                    Message = $"Для задания {task.Id} не удалось найти размещение с соблюдением ограничений расписания."
                });
            }

            // Пока предупреждения не формируются.
            // Позже сюда будут добавлены сведения о невыполненных пожеланиях.
            var warnings = new List<GenerationWarning>();

            // Если остались неразмещённые задания, генерация считается неуспешной.
            var status = unplacedTasks.Count > 0
                ? GenerationStatus.Failed
                : warnings.Count > 0
                    ? GenerationStatus.SuccessWithWarnings
                    : GenerationStatus.Success;

            return new GenerationResult
            {
                Status = status,
                Lessons = resultLessons,
                UnplacedTasks = resultUnplacedTasks,
                Conflicts = conflicts,
                Warnings = warnings
            };
        }

        /// <summary>
        /// Пытается разместить все задания, используя поиск с возвратом.
        /// </summary>
        private bool TryPlaceTasks(
            IReadOnlyList<WeeklyLessonTask> tasks,
            int taskIndex,
            ILookup<int, LessonRoomCandidate> candidatesByTask,
            GenerationRequest request,
            LessonGenerationPreparationResult preparation,
            List<GeneratedLesson> scheduledLessons,
            List<LessonRoomCandidate> scheduledCandidates,
            List<LessonRoomCandidate> bestScheduledCandidates)
        {
            if (scheduledCandidates.Count > bestScheduledCandidates.Count)
            {
                bestScheduledCandidates.Clear();
                bestScheduledCandidates.AddRange(scheduledCandidates);
            }

            // Все задания успешно размещены.
            if (taskIndex >= tasks.Count)
                return true;

            var task = tasks[taskIndex];

            // Сначала проверяем кандидатов на соблюдение жёстких ограничений.
            var validCandidates = candidatesByTask[task.Id]
                .Where(candidate => _placementValidation.IsValid(
                    candidate,
                    preparation.Calendar,
                    request.Groups,
                    request.Teachers,
                    request.TeachingAssignments,
                    preparation.TimeSlots,
                    scheduledLessons))
                .ToList();

            // Сортируем допустимые варианты по оценке.
            // Чем меньше штраф, тем предпочтительнее кандидат.
            var orderedCandidates = validCandidates
                .OrderBy(candidate => _placementScoring.CalculateScore(
                    candidate,
                    scheduledLessons,
                    preparation.TimeSlots))
                .ToList();

            foreach (var candidate in orderedCandidates)
            {
                var generatedLesson = CreateGeneratedLesson(candidate);

                scheduledLessons.Add(generatedLesson);
                scheduledCandidates.Add(candidate);

                if (TryPlaceTasks(
                    tasks,
                    taskIndex + 1,
                    candidatesByTask,
                    request,
                    preparation,
                    scheduledLessons,
                    scheduledCandidates,
                    bestScheduledCandidates))
                {
                    return true;
                }

                // Возвращаемся к предыдущему состоянию.
                scheduledLessons.RemoveAt(scheduledLessons.Count - 1);
                scheduledCandidates.RemoveAt(scheduledCandidates.Count - 1);
            }

            return false;
        }

        /// <summary>
        /// Преобразует выбранный вариант размещения в готовое занятие.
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

        /// <summary>
        /// Преобразует внутреннее задание в выходную модель
        /// неразмещённого задания.
        /// </summary>
        private static UnplacedLessonTask CreateUnplacedLessonTask(
            WeeklyLessonTask weeklyTask)
        {
            ArgumentNullException.ThrowIfNull(weeklyTask);

            var task = weeklyTask.Task;

            return new UnplacedLessonTask
            {
                WeeklyTaskId = weeklyTask.Id,
                WeekNumber = weeklyTask.WeekNumber,
                GroupId = task.GroupId,
                TeacherId = task.TeacherId,
                DisciplineId = task.DisciplineId,
                Type = task.Type,
                GroupPart = task.GroupPart,
                DurationAcademicHours = task.DurationAcademicHours
            };
        }

        /// <summary>
        /// Группирует варианты размещения по идентификаторам учебных заданий.
        /// </summary>
        private static ILookup<int, LessonRoomCandidate> GroupCandidatesByTask(
            IReadOnlyList<LessonRoomCandidate> candidates)
        {
            ArgumentNullException.ThrowIfNull(candidates);

            return candidates.ToLookup(
                candidate => candidate.Candidate.WeeklyTask.Id);
        }
    }
}
