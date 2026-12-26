
using ScheduleGenerator.Calendar;
using ScheduleGenerator.Generation;
using ScheduleGenerator.Models.Input;
using ScheduleGenerator.Models.Internal;
using ScheduleGenerator.Models.Output;
using ScheduleGenerator.Preparation;
using ScheduleGenerator.Validation;

namespace ScheduleGenerator;

/// <summary>
/// Координирует процесс подготовки и генерации учебного расписания.
/// </summary>
public sealed class ScheduleGeneratorService
{
    private readonly GenerationRequestValidator _validator;
    private readonly LessonPreparationService _preparationService;
    private readonly LessonTaskPreparationService _taskPreparationService;
    private readonly StudyCalendarService _calendarService;
    private readonly LessonWeekDistributionService _weekDistributionService;
    private readonly LessonCandidatePreparationService _candidatePreparationService;
    private readonly LessonRoomCandidatePreparationService _roomCandidatePreparationService;
    private readonly SchedulePlacementService _placementService;

    /// <summary>
    /// Создаёт экземпляр сервиса генерации расписания.
    /// </summary>
    public ScheduleGeneratorService(
        GenerationRequestValidator validator,
        LessonPreparationService preparationService,
        LessonTaskPreparationService taskPreparationService,
        StudyCalendarService calendarService,
        LessonWeekDistributionService weekDistributionService,
        LessonCandidatePreparationService candidatePreparationService,
        LessonRoomCandidatePreparationService roomCandidatePreparationService,
        SchedulePlacementService placementService)
    {
        ArgumentNullException.ThrowIfNull(validator);
        ArgumentNullException.ThrowIfNull(preparationService);
        ArgumentNullException.ThrowIfNull(taskPreparationService);
        ArgumentNullException.ThrowIfNull(calendarService);
        ArgumentNullException.ThrowIfNull(weekDistributionService);
        ArgumentNullException.ThrowIfNull(candidatePreparationService);
        ArgumentNullException.ThrowIfNull(roomCandidatePreparationService);
        ArgumentNullException.ThrowIfNull(placementService);

        _validator = validator;
        _preparationService = preparationService;
        _taskPreparationService = taskPreparationService;
        _calendarService = calendarService;
        _weekDistributionService = weekDistributionService;
        _candidatePreparationService = candidatePreparationService;
        _roomCandidatePreparationService = roomCandidatePreparationService;
        _placementService = placementService;
    }

    /// <summary>
    /// Выполняет полную генерацию расписания на семестр.
    /// </summary>
    /// <param name="request">Запрос на генерацию расписания.</param>
    /// <returns>Результат генерации расписания.</returns>
    public GenerationResult Generate(GenerationRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);

        // 1. Подготавливаем данные для генерации.
        var preparation = Prepare(request);

        // 2. Размещаем подготовленные задания в расписании.
        return _placementService.Generate(request, preparation);
    }

    /// <summary>
    /// Выполняет полную подготовку данных для последующей генерации расписания.
    /// </summary>
    /// <param name="request">Запрос на генерацию расписания.</param>
    /// <returns>Результат подготовки данных.</returns>
    public LessonGenerationPreparationResult Prepare(
        GenerationRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);

        // 1. Проверяем входные данные.
        _validator.Validate(request);

        // 2. Формируем требования на основе учебной нагрузки.
        var requirements = _preparationService.Prepare(
            request.TeachingAssignments);

        // 3. Разбиваем требования на отдельные задания.
        var tasks = _taskPreparationService.Prepare(requirements);

        // 4. Строим учебный календарь семестра.
        var calendar = _calendarService.Build(
            request.SemesterStart,
            request.SemesterEnd);

        // 5. Распределяем задания по учебным неделям.
        var weeklyTasks = _weekDistributionService.Distribute(
            tasks,
            calendar);

        // 6. Подготавливаем временные интервалы.
        var timeSlots = _preparationService.PrepareTimeSlots(
            request.TimeSlots);

        // 7. Формируем возможные даты и временные интервалы для заданий.
        var candidates = _candidatePreparationService.Prepare(
            weeklyTasks,
            calendar,
            timeSlots);

        // 8. Подбираем подходящие аудитории.
        var roomCandidates = _roomCandidatePreparationService.Prepare(
            candidates,
            request.Groups,
            request.Rooms);

        return new LessonGenerationPreparationResult
        {
            Requirements = requirements,
            Tasks = tasks,
            Calendar = calendar,
            WeeklyTasks = weeklyTasks,
            Candidates = candidates,
            RoomCandidates = roomCandidates,
            TimeSlots = timeSlots
        };
    }

    /// <summary>
    /// Подготавливает требования к занятиям.
    /// </summary>
    public IReadOnlyList<LessonRequirement> PrepareRequirements(
        GenerationRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);

        _validator.Validate(request);

        return _preparationService.Prepare(
            request.TeachingAssignments);
    }

    /// <summary>
    /// Подготавливает временные интервалы.
    /// </summary>
    public IReadOnlyList<TimeSlot> PrepareTimeSlot(
        GenerationRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);

        _validator.Validate(request);

        return _preparationService.PrepareTimeSlots(
            request.TimeSlots);
    }
}
