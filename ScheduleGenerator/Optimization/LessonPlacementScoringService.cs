
using ScheduleGenerator.Models.Internal;
using ScheduleGenerator.Models.Output;

namespace ScheduleGenerator.Optimization;

/// <summary>
/// Оценивает качество возможного размещения занятия
/// относительно уже сформированной части расписания.
/// </summary>
public sealed class LessonPlacementScoringService
{
    // Предварительные веса критериев оценки.
    private const int DailyLoadPenalty = 4;
    private const int GapPenalty = 5;
    private const int LatePairPenalty = 2;

    /// <summary>
    /// Рассчитывает штрафные баллы для варианта размещения.
    /// Чем меньше результат, тем предпочтительнее кандидат.
    /// </summary>
    public int CalculateScore(
        LessonRoomCandidate candidate,
        IReadOnlyList<GeneratedLesson> scheduledLessons,
        IReadOnlyList<TimeSlot> timeSlots)
    {
        ArgumentNullException.ThrowIfNull(candidate);
        ArgumentNullException.ThrowIfNull(scheduledLessons);
        ArgumentNullException.ThrowIfNull(timeSlots);

        if (timeSlots.Count == 0)
            throw new ArgumentException(
                "Список временных интервалов не может быть пустым.",
                nameof(timeSlots));

        var task = candidate.Candidate.WeeklyTask.Task;

        int groupId = task.GroupId;
        DateOnly date = candidate.Candidate.Date;
        int candidatePair = candidate.Candidate.TimeSlot.NumberPair;

        // Получаем занятия этой группы в этот день.
        var dailyLessons = scheduledLessons
            .Where(lesson =>
                lesson.GroupId == groupId &&
                lesson.Date == date)
            .ToList();

        var timeSlotsById = timeSlots.ToDictionary(
            slot => slot.Id);

        var occupiedPairs = dailyLessons
            .Select(lesson =>
            {
                if (!timeSlotsById.TryGetValue(
                    lesson.TimeSlotId,
                    out var timeSlot))
                {
                    throw new ArgumentException(
                        $"Временной интервал {lesson.TimeSlotId} не найден.",
                        nameof(timeSlots));
                }

                return timeSlot.NumberPair;
            })
            .ToHashSet();

        int dailyLoadPenalty = occupiedPairs.Contains(candidatePair)
            ? 0
            : occupiedPairs.Count * DailyLoadPenalty;

        var orderedPairNumbers = timeSlots
            .Select(slot => slot.NumberPair)
            .Distinct()
            .OrderBy(number => number)
            .ToList();

        int gapsBefore = CountGaps(
            occupiedPairs,
            orderedPairNumbers);

        occupiedPairs.Add(candidatePair);

        int gapsAfter = CountGaps(
            occupiedPairs,
            orderedPairNumbers);

        int gapPenalty =
            (gapsAfter - gapsBefore) * GapPenalty;

        int latestPair = orderedPairNumbers.Max();

        int latePairPenalty = candidatePair == latestPair
            ? LatePairPenalty
            : 0;

        return dailyLoadPenalty
             + gapPenalty
             + latePairPenalty;
    }

    /// <summary>
    /// Подсчитывает свободные пары между первой
    /// и последней занятой парой.
    /// </summary>
    private static int CountGaps(
        IReadOnlySet<int> occupiedPairs,
        IReadOnlyList<int> orderedPairNumbers)
    {
        if (occupiedPairs.Count < 2)
            return 0;

        int firstPair = occupiedPairs.Min();
        int lastPair = occupiedPairs.Max();

        return orderedPairNumbers.Count(number =>
            number > firstPair &&
            number < lastPair &&
            !occupiedPairs.Contains(number));
    }
}
