
using ScheduleGenerator.Models.Input;

namespace ScheduleGenerator.Validation
{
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

            // 1. Проверяем наличие коллекций и сохраняем их в локальные переменные.
            var groups = request.Groups
                ?? throw new ArgumentNullException(nameof(request.Groups));

            var teachers = request.Teachers
                ?? throw new ArgumentNullException(nameof(request.Teachers));

            var disciplines = request.Disciplines
                ?? throw new ArgumentNullException(nameof(request.Disciplines));

            var rooms = request.Rooms
                ?? throw new ArgumentNullException(nameof(request.Rooms));

            var timeSlots = request.TimeSlots
                ?? throw new ArgumentNullException(nameof(request.TimeSlots));

            var teachingAssignments = request.TeachingAssignments
                ?? throw new ArgumentNullException(nameof(request.TeachingAssignments));

            // 2. Проверяем, что для генерации переданы необходимые данные.
            Ensure(groups.Count > 0,
                "Необходимо передать хотя бы одну учебную группу.");

            Ensure(teachers.Count > 0,
                "Необходимо передать хотя бы одного преподавателя.");

            Ensure(disciplines.Count > 0,
                "Необходимо передать хотя бы одну дисциплину.");

            Ensure(rooms.Count > 0,
                "Необходимо передать хотя бы одну аудиторию.");

            Ensure(timeSlots.Count > 0,
                "Необходимо передать хотя бы один временной интервал.");

            Ensure(teachingAssignments.Count > 0,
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
                groups.All(group =>
                    group is not null &&
                    group.Id > 0 &&
                    !string.IsNullOrWhiteSpace(group.Name) &&
                    group.StudentCount > 0),
                "У каждой группы должны быть корректные ID, название и положительное число студентов.");

            // 5. Проверяем корректность преподавателей.
            Ensure(
                teachers.All(teacher =>
                    teacher is not null &&
                    teacher.Id > 0 &&
                    !string.IsNullOrWhiteSpace(teacher.FullName) &&
                    teacher.MaxPairsPerDay > 0),
                "У каждого преподавателя должны быть корректные ID, ФИО и положительный дневной лимит пар.");

            // 6. Проверяем корректность дисциплин.
            Ensure(
                disciplines.All(discipline =>
                    discipline is not null &&
                    discipline.Id > 0 &&
                    !string.IsNullOrWhiteSpace(discipline.Name)),
                "У каждой дисциплины должны быть корректные ID и название.");

            // 7. Проверяем корректность аудиторий.
            Ensure(
                rooms.All(room =>
                    room is not null &&
                    room.Id > 0 &&
                    !string.IsNullOrWhiteSpace(room.Number) &&
                    room.Capacity > 0 &&
                    room.RoomTypeId > 0),
                "У каждой аудитории должны быть корректные ID, номер, вместимость и тип.");

            // 8. Проверяем корректность временных интервалов.
            Ensure(
                timeSlots.All(slot =>
                    slot is not null &&
                    slot.Id > 0 &&
                    slot.NumberPair > 0 &&
                    !string.IsNullOrWhiteSpace(slot.Name) &&
                    !string.IsNullOrWhiteSpace(slot.SectorName) &&
                    slot.StartTime < slot.EndTime),
                "У каждого временного интервала должны быть корректные ID, название, название сектора и время начала и окончания.");

            // 9. Проверяем корректность учебной нагрузки.
            Ensure(
                teachingAssignments.All(assignment =>
                    assignment is not null &&
                    assignment.Id > 0 &&
                    assignment.TeacherId > 0 &&
                    assignment.GroupId > 0 &&
                    assignment.DisciplineId > 0 &&
                    assignment.LectureHours >= 0 &&
                    assignment.PracticeHours >= 0 &&
                    assignment.CourseHours >= 0),
                "Учебная нагрузка должна иметь корректные ID и неотрицательное количество часов.");

            // 10. Проверяем, что в каждом назначении есть хотя бы один вид нагрузки.
            Ensure(
                teachingAssignments.All(assignment =>
                    assignment.LectureHours > 0 ||
                    assignment.PracticeHours > 0 ||
                    assignment.CourseHours > 0),
                "Назначение преподавателя должно содержать хотя бы один вид учебной нагрузки.");

            // 11. Проверяем уникальность идентификаторов.
            EnsureUniqueIds(groups, group => group.Id,
                "Обнаружены повторяющиеся ID учебных групп.");

            EnsureUniqueIds(teachers, teacher => teacher.Id,
                "Обнаружены повторяющиеся ID преподавателей.");

            EnsureUniqueIds(disciplines, discipline => discipline.Id,
                "Обнаружены повторяющиеся ID дисциплин.");

            EnsureUniqueIds(rooms, room => room.Id,
                "Обнаружены повторяющиеся ID аудиторий.");

            EnsureUniqueIds(timeSlots, slot => slot.Id,
                "Обнаружены повторяющиеся ID временных интервалов.");

            EnsureUniqueIds(teachingAssignments, assignment => assignment.Id,
                "Обнаружены повторяющиеся ID записей учебной нагрузки.");

            // 12. Формируем наборы ID для проверки связей.
            var teacherIds = teachers
                .Select(teacher => teacher.Id)
                .ToHashSet();

            var groupIds = groups
                .Select(group => group.Id)
                .ToHashSet();

            var disciplineIds = disciplines
                .Select(discipline => discipline.Id)
                .ToHashSet();

            var timeSlotIds = timeSlots
                .Select(slot => slot.Id)
                .ToHashSet();

            // 13. Проверяем ссылки в учебной нагрузке.
            Ensure(
                teachingAssignments.All(assignment =>
                    teacherIds.Contains(assignment.TeacherId) &&
                    groupIds.Contains(assignment.GroupId) &&
                    disciplineIds.Contains(assignment.DisciplineId)),
                "В учебной нагрузке есть ссылка на отсутствующего преподавателя, группу или дисциплину.");

            // 14. Проверяем доступность и предпочтения преподавателей.
            foreach (var teacher in teachers)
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
}
