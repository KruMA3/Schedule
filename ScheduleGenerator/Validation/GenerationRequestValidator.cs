
using ScheduleGenerator.Models.Input;

namespace ScheduleGenerator.Validation;

/// <summary>
/// Проверяет корректность исходных данных,
/// переданных для генерации расписания.
/// </summary>
public sealed class GenerationRequestValidator
{
    /// <summary>
    /// Выполняет полную проверку входного запроса.
    /// При обнаружении некорректных данных выбрасывает ArgumentException.
    /// </summary>
    /// <param name="request">Запрос на генерацию расписания.</param>
    public void Validate(GenerationRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);

        // 1. Проверяем наличие коллекций.
        Ensure(
            request.Groups is not null &&
            request.Teachers is not null &&
            request.Disciplines is not null &&
            request.Rooms is not null &&
            request.TimeSlots is not null &&
            request.TeachingAssignments is not null,
            "Одна или несколько коллекций входного запроса не инициализированы.");

        // 2. Проверяем, что для генерации переданы необходимые данные.
        Ensure(request.Groups.Count > 0,
            "Необходимо передать хотя бы одну учебную группу.");

        Ensure(request.Teachers.Count > 0,
            "Необходимо передать хотя бы одного преподавателя.");

        Ensure(request.Disciplines.Count > 0,
            "Необходимо передать хотя бы одну дисциплину.");

        Ensure(request.Rooms.Count > 0,
            "Необходимо передать хотя бы одну аудиторию.");

        Ensure(request.TimeSlots.Count > 0,
            "Необходимо передать хотя бы один временной интервал.");

        Ensure(request.TeachingAssignments.Count > 0,
            "Необходимо передать хотя бы одну запись учебной нагрузки.");

        // 3. Проверяем основные настройки семестра.
        Ensure(
            request.AcademicTermNumber > 0,
            "Номер семестра должен быть больше нуля.");

        Ensure(
            request.SemesterStart <= request.SemesterEnd,
            "Дата начала семестра должна быть не позже даты окончания.");

        // 4. Проверяем корректность групп.
        Ensure(
            request.Groups.All(group =>
                group is not null &&
                group.Id > 0 &&
                !string.IsNullOrWhiteSpace(group.Name) &&
                group.StudentCount > 0),
            "У каждой группы должны быть корректные ID, название и положительное число студентов.");

        // 5. Проверяем корректность преподавателей.
        Ensure(
            request.Teachers.All(teacher =>
                teacher is not null &&
                teacher.Id > 0 &&
                !string.IsNullOrWhiteSpace(teacher.FullName) &&
                teacher.MaxPairsPerDay > 0),
            "У каждого преподавателя должны быть корректные ID, ФИО и положительный дневной лимит пар.");

        // 6. Проверяем корректность дисциплин.
        Ensure(
            request.Disciplines.All(discipline =>
                discipline is not null &&
                discipline.Id > 0 &&
                !string.IsNullOrWhiteSpace(discipline.Name)),
            "У каждой дисциплины должны быть корректные ID и название.");

        // 7. Проверяем корректность аудиторий.
        Ensure(
            request.Rooms.All(room =>
                room is not null &&
                room.Id > 0 &&
                !string.IsNullOrWhiteSpace(room.Number) &&
                room.Capacity > 0 &&
                room.RoomTypeId > 0),
            "У каждой аудитории должны быть корректные ID, номер, вместимость и тип.");

        // 8. Проверяем корректность временных интервалов.
        Ensure(
            request.TimeSlots.All(slot =>
                slot is not null &&
                slot.Id > 0 &&
                slot.PairNumber > 0 &&
                Enum.IsDefined(slot.DayOfWeek) &&
                slot.DayOfWeek != DayOfWeek.Sunday &&
                slot.StartTime < slot.EndTime),
            "У каждого временного интервала должны быть корректные ID, день недели, номер пары и время. Воскресенье не допускается.");

        // 9. Проверяем корректность учебной нагрузки.
        Ensure(
            request.TeachingAssignments.All(assignment =>
                assignment is not null &&
                assignment.Id > 0 &&
                assignment.TeacherId > 0 &&
                assignment.GroupId > 0 &&
                assignment.DisciplineId > 0 &&
                assignment.LectureHours >= 0 &&
                assignment.PracticeHours >= 0 &&
                assignment.CourseHours >= 0),
            "Учебная нагрузка должна иметь корректные ID и неотрицательное количество часов.");

        // 10. Проверяем уникальность идентификаторов.
        EnsureUniqueIds(request.Groups, group => group.Id,
            "Обнаружены повторяющиеся ID учебных групп.");

        EnsureUniqueIds(request.Teachers, teacher => teacher.Id,
            "Обнаружены повторяющиеся ID преподавателей.");

        EnsureUniqueIds(request.Disciplines, discipline => discipline.Id,
            "Обнаружены повторяющиеся ID дисциплин.");

        EnsureUniqueIds(request.Rooms, room => room.Id,
            "Обнаружены повторяющиеся ID аудиторий.");

        EnsureUniqueIds(request.TimeSlots, slot => slot.Id,
            "Обнаружены повторяющиеся ID временных интервалов.");

        EnsureUniqueIds(request.TeachingAssignments, assignment => assignment.Id,
            "Обнаружены повторяющиеся ID записей учебной нагрузки.");

        // 11. Формируем наборы ID для проверки связей.
        var teacherIds = request.Teachers
            .Select(teacher => teacher.Id)
            .ToHashSet();

        var groupIds = request.Groups
            .Select(group => group.Id)
            .ToHashSet();

        var disciplineIds = request.Disciplines
            .Select(discipline => discipline.Id)
            .ToHashSet();

        var timeSlotIds = request.TimeSlots
            .Select(slot => slot.Id)
            .ToHashSet();

        // 12. Проверяем ссылки в учебной нагрузке.
        Ensure(
            request.TeachingAssignments.All(assignment =>
                teacherIds.Contains(assignment.TeacherId) &&
                groupIds.Contains(assignment.GroupId) &&
                disciplineIds.Contains(assignment.DisciplineId)),
            "В учебной нагрузке есть ссылка на отсутствующего преподавателя, группу или дисциплину.");

        // 13. Проверяем доступность и предпочтения преподавателей.
        foreach (var teacher in request.Teachers)
        {
            ValidateTimeSlotReferences(
                teacher.AvailableTimeSlotIds,
                timeSlotIds,
                "доступности",
                teacher.Id);

            ValidateTimeSlotReferences(
                teacher.PreferredTimeSlotIds,
                timeSlotIds,
                "предпочтений",
                teacher.Id);
        }

        // 14. Проверяем пересечения временных интервалов.
        ValidateTimeSlotOverlaps(request.TimeSlots);
    }

    /// <summary>
    /// Проверяет уникальность идентификаторов элементов коллекции.
    /// </summary>
    private static void EnsureUniqueIds<T>(
        IReadOnlyList<T> items,
        Func<T, int> getId,
        string message)
    {
        Ensure(
            items.Select(getId).Distinct().Count() == items.Count,
            message);
    }

    /// <summary>
    /// Проверяет, что все указанные временные интервалы существуют
    /// и не повторяются в одной коллекции.
    /// </summary>
    private static void ValidateTimeSlotReferences(
        IReadOnlyList<int>? ids,
        HashSet<int> existingTimeSlotIds,
        string referenceType,
        int teacherId)
    {
        if (ids is null)
            return;

        Ensure(
            ids.All(id => id > 0 && existingTimeSlotIds.Contains(id)),
            $"В списке {referenceType} преподавателя с ID {teacherId} есть неизвестный временной интервал.");

        Ensure(
            ids.Distinct().Count() == ids.Count,
            $"В списке {referenceType} преподавателя с ID {teacherId} есть повторяющиеся ID временных интервалов.");
    }

    /// <summary>
    /// Проверяет, что временные интервалы одного дня не пересекаются.
    /// </summary>
    private static void ValidateTimeSlotOverlaps(
        IReadOnlyList<TimeSlotInput> timeSlots)
    {
        for (int i = 0; i < timeSlots.Count; i++)
        {
            for (int j = i + 1; j < timeSlots.Count; j++)
            {
                var first = timeSlots[i];
                var second = timeSlots[j];

                if (first.DayOfWeek != second.DayOfWeek)
                    continue;

                bool overlaps =
                    first.StartTime < second.EndTime &&
                    second.StartTime < first.EndTime;

                Ensure(
                    !overlaps,
                    $"Временные интервалы с ID {first.Id} и {second.Id} пересекаются.");
            }
        }
    }

    /// <summary>
    /// Проверяет выполнение условия.
    /// </summary>
    private static void Ensure(bool condition, string message)
    {
        if (!condition)
        {
            throw new ArgumentException(message);
        }
    }
}
