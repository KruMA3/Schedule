using ScheduleGenerator.Models;
using ScheduleGenerator.Models.Input;
using ScheduleGenerator.Models.Internal;
using ScheduleGenerator.Models.Output;

namespace ScheduleGenerator.Constraints
{
    /// <summary>
    /// Проверяет жёсткие временные ограничения расписания.
    /// </summary>
    public class HardConstraints
    {
        /// <summary>
        /// Проверяет, пересекаются ли два временных интервала в пределах одного календарного дня.
        /// </summary>
        /// <param name="firstDate">Дата первого занятия.</param>
        /// <param name="firstSlot">Временной интервал первого занятия.</param>
        /// <param name="secondDate">Дата второго занятия.</param>
        /// <param name="secondSlot">Временной интервал второго занятия.</param>
        /// <returns>
        /// true, если интервалы пересекаются в один день;
        /// иначе false.
        /// </returns>
        public bool HasTimeOverlap(
            DateOnly firstDate,
            TimeSlot firstSlot,
            DateOnly secondDate,
            TimeSlot secondSlot)
        {
            ArgumentNullException.ThrowIfNull(firstSlot);
            ArgumentNullException.ThrowIfNull(secondSlot);

            if (firstDate != secondDate)
                return false;

            return firstSlot.StartTime < secondSlot.EndTime &&
                   secondSlot.StartTime < firstSlot.EndTime;
        }

        /// <summary>
        /// Проверяет, пересекаются ои пары у разных групп или подгрупп     
        /// </summary>
        /// <param name="firstLesson">Первое занятие.</param>
        /// <param name="firstSlot">Временной интервал первого занятия.</param>
        /// <param name="secondLesson">Второе занятие.</param>
        /// <param name="secondSlot">Временной интервал второго занятия.</param>
        /// <returns>
        /// true, если интервалы пересекаются в один день;
        /// иначе false.
        /// </returns>
        public bool HasGroupConflict(
            GeneratedLesson firstLesson,
            GeneratedLesson secondLesson,
            TimeSlot firstSlot,
            TimeSlot secondSlot)
        {
            ArgumentNullException.ThrowIfNull(firstLesson);
            ArgumentNullException.ThrowIfNull(secondLesson);
            ArgumentNullException.ThrowIfNull(firstSlot);
            ArgumentNullException.ThrowIfNull(secondSlot);

            if (firstLesson.GroupId != secondLesson.GroupId)
                return false;

            // Разные подгруппы могут заниматься одновременно.
            if (firstLesson.GroupPart != GroupPart.WholeGroup &&
                secondLesson.GroupPart != GroupPart.WholeGroup &&
                firstLesson.GroupPart != secondLesson.GroupPart)
            {
                return false;
            }

            return HasTimeOverlap(
                firstLesson.Date,
                firstSlot,
                secondLesson.Date,
                secondSlot);
        }

        /// <summary>
        /// Проверяет, возникает ли конфликт, если один преподаватель назначен на два заянтия с перерсекающимся временным интервалами.
        /// </summary>
        /// <param name="firstLesson">Первое занятие.</param>
        /// <param name="secondLesson">Второе занятие.</param>
        /// <param name="firstSlot">Временной интерва первого занятия.</param>
        /// <param name="secondSlot">Временной интервал второго зянаятия.</param>
        /// <returns></returns>
        /// <returns>
        /// true, если один преподаватель назначен на два пересекающихся занятия;
        /// иначе false.
        /// </returns>
        public bool HasTeacherConflict(
            GeneratedLesson firstLesson,
            GeneratedLesson secondLesson,
            TimeSlot firstSlot,
            TimeSlot secondSlot)
        {
            ArgumentNullException.ThrowIfNull(firstLesson);
            ArgumentNullException.ThrowIfNull(secondLesson);
            ArgumentNullException.ThrowIfNull(firstSlot);
            ArgumentNullException.ThrowIfNull(secondSlot);

            if (firstLesson.TeacherId != secondLesson.TeacherId)
                return false;

            return HasTimeOverlap(
                firstLesson.Date,
                firstSlot,
                secondLesson.Date,
                secondSlot);
        }

        /// <summary>
        /// Проверяет, возникает ли конфликт, если одна аудитория
        /// назначена на два занятия с пересекающимися временными интервалами.
        /// </summary>
        /// <param name="firstLesson">Первое занятие.</param>
        /// <param name="secondLesson">Второе занятие.</param>
        /// <param name="firstSlot">Временной интервал первого занятия.</param>
        /// <param name="secondSlot">Временной интервал второго занятия.</param>
        /// <returns>
        /// true, если одна аудитория назначена на два пересекающихся занятия;
        /// иначе false.
        /// </returns>
        public bool HasRoomConflict(
            GeneratedLesson firstLesson,
            GeneratedLesson secondLesson,
            TimeSlot firstSlot,
            TimeSlot secondSlot)
        {
            ArgumentNullException.ThrowIfNull(firstLesson);
            ArgumentNullException.ThrowIfNull(secondLesson);
            ArgumentNullException.ThrowIfNull(firstSlot);
            ArgumentNullException.ThrowIfNull(secondSlot);

            if (firstLesson.RoomId != secondLesson.RoomId)
                return false;

            return HasTimeOverlap(
                firstLesson.Date,
                firstSlot,
                secondLesson.Date,
                secondSlot);
        }

        /// <summary>
        /// Проверяет, превышает ли количество студентов вместимость аудитории.
        /// </summary>
        /// <param name="group">Учебная группа.</param>
        /// <param name="room">Аудитория.</param>
        /// <returns>
        /// true, если количество студентов превышает вместимость аудитории;
        /// иначе false.
        /// </returns>
        public bool HasRoomCapacityConflict(
            GeneratedLesson lesson,
            GroupInput group,
            RoomInput room)
        {
            ArgumentNullException.ThrowIfNull(lesson);
            ArgumentNullException.ThrowIfNull(group);
            ArgumentNullException.ThrowIfNull(room);

            int studentCount = GetSubgroupStudentCount(
                group,
                lesson.GroupPart);

            return studentCount > room.Capacity;
        }

        /// <summary>
        /// Возвращает количество студентов в указанной подгруппе.
        /// При нечётном количестве студентов дополнительный студент
        /// относится к первой подгруппе.
        /// </summary>
        /// <param name="group">Учебная группа.</param>
        /// <param name="groupPart">Часть группы.</param>
        /// <returns>Количество студентов в подгруппе.</returns>
        public int GetSubgroupStudentCount(
            GroupInput group,
            GroupPart groupPart)
        {
            ArgumentNullException.ThrowIfNull(group);

            int firstSubgroupCount = (group.StudentCount + 1) / 2;
            int secondSubgroupCount = group.StudentCount / 2;

            return groupPart switch
            {
                GroupPart.FirstSubgroup => firstSubgroupCount,
                GroupPart.SecondSubgroup => secondSubgroupCount,
                GroupPart.WholeGroup => group.StudentCount,
                _ => throw new ArgumentOutOfRangeException(nameof(groupPart))
            };
        }

        /// <summary>
        /// Проверяет совместимость типа занятия с типом аудитории.
        /// </summary>
        /// <param name="lesson">Занятие.</param>
        /// <param name="room">Аудитория.</param>
        /// <returns>
        /// true, если тип аудитории не подходит для занятия;
        /// иначе false.
        /// </returns>
        public bool HasRoomTypeConflict(
            GeneratedLesson lesson,
            RoomInput room)
        {
            ArgumentNullException.ThrowIfNull(lesson);
            ArgumentNullException.ThrowIfNull(room);

            bool isCompatible = lesson.Type switch
            {
                LessonType.Lecture =>
                    room.RoomTypeId == 1,

                LessonType.Practice =>
                    room.RoomTypeId is 2 or 3 or 4,

                LessonType.Course =>
                    room.RoomTypeId is 2 or 4,

                _ => throw new ArgumentOutOfRangeException(
                    nameof(lesson.Type))
            };

            return !isCompatible;
        }

        /// <summary>
        /// Проверяет, доступен ли преподаватель
        /// для проведения занятия в указанном временном слоте.
        /// </summary>
        /// <param name="lesson">Проверяемое занятие.</param>
        /// <param name="teacher">Преподаватель.</param>
        /// <returns>
        /// true, если преподаватель недоступен;
        /// иначе false.
        /// </returns>
        public bool HasTeacherAvailabilityConflict(
            GeneratedLesson lesson,
            TeacherInput teacher)
        {
            ArgumentNullException.ThrowIfNull(lesson);
            ArgumentNullException.ThrowIfNull(teacher);

            if (teacher.AvailableTimeSlotIds is null)
                return false;

            return !teacher.AvailableTimeSlotIds.Contains(
                lesson.TimeSlotId);
        }

        /// <summary>
        /// Проверяет, превышает ли количество пар преподавателя
        /// за день установленное ограничение.
        /// </summary>
        /// <param name="lesson">Проверяемое занятие.</param>
        /// <param name="teacher">Преподаватель.</param>
        /// <param name="scheduledLessons">Уже назначенные занятия.</param>
        /// <returns>
        /// true, если назначение занятия приведёт к превышению лимита;
        /// иначе false.
        /// </returns>
        /// <summary>
        /// Проверяет, превышает ли количество пар преподавателя
        /// за день установленное индивидуальное ограничение.
        /// </summary>
        /// <param name="lesson">Проверяемое занятие.</param>
        /// <param name="teacher">Преподаватель.</param>
        /// <param name="scheduledLessons">Уже назначенные занятия.</param>
        /// <param name="timeSlots">Все доступные временные интервалы.</param>
        /// <returns>
        /// true, если назначение занятия приведёт к превышению
        /// дневного лимита преподавателя; иначе false.
        /// </returns>
        public bool HasTeacherDailyLimitConflict(
            GeneratedLesson lesson,
            TeacherInput teacher,
            IEnumerable<GeneratedLesson> scheduledLessons,
            IReadOnlyList<TimeSlot> timeSlots)
        {
            ArgumentNullException.ThrowIfNull(lesson);
            ArgumentNullException.ThrowIfNull(teacher);
            ArgumentNullException.ThrowIfNull(scheduledLessons);
            ArgumentNullException.ThrowIfNull(timeSlots);

            TimeSlot FindTimeSlot(int timeSlotId)
            {
                return timeSlots.FirstOrDefault(x => x.Id == timeSlotId)
                    ?? throw new ArgumentException(
                        $"Временной интервал с ID {timeSlotId} не найден.",
                        nameof(timeSlots));
            }

            var teacherDailyIntervals = scheduledLessons
                .Where(x =>
                    x.TeacherId == teacher.Id &&
                    x.Date == lesson.Date)
                .Select(x => FindTimeSlot(x.TimeSlotId))
                .Select(x => (x.StartTime, x.EndTime))
                .ToHashSet();

            var lessonTimeSlot = FindTimeSlot(lesson.TimeSlotId);

            teacherDailyIntervals.Add((
                lessonTimeSlot.StartTime,
                lessonTimeSlot.EndTime));

            return teacherDailyIntervals.Count > teacher.MaxPairsPerDay;
        }

        /// <summary>
        /// Проверяет, соответствует ли занятие назначению преподавателя
        /// по группе и дисциплине.
        /// </summary>
        /// <param name="lesson">Проверяемое занятие.</param>
        /// <param name="assignment">Назначение преподавателя.</param>
        /// <returns>
        /// true, если занятие не соответствует назначению преподавателя;
        /// иначе false.
        /// </returns>
        public bool HasTeacherAssignmentConflict(
            GeneratedLesson lesson,
            TeacherSubjectInput assignment)
        {
            ArgumentNullException.ThrowIfNull(lesson);
            ArgumentNullException.ThrowIfNull(assignment);

            return lesson.TeacherId != assignment.TeacherId ||
                   lesson.GroupId != assignment.GroupId ||
                   lesson.DisciplineId != assignment.DisciplineId;
        }

        /// <summary>
        /// Проверяет, превышает ли количество пар группы
        /// за день установленное ограничение.
        /// </summary>
        /// <param name="lesson">Проверяемое занятие.</param>
        /// <param name="scheduledLessons">Уже назначенные занятия.</param>
        /// <returns>
        /// true, если назначение занятия приведёт к превышению
        /// пяти пар за день; иначе false.
        /// </returns>
        /// <summary>
        /// Проверяет, превышает ли количество пар группы
        /// за день установленное ограничение.
        /// </summary>
        /// <param name="lesson">Проверяемое занятие.</param>
        /// <param name="scheduledLessons">Уже назначенные занятия.</param>
        /// <param name="timeSlots">Все доступные временные интервалы.</param>
        /// <returns>
        /// true, если назначение занятия приведёт к превышению
        /// пяти пар за день; иначе false.
        /// </returns>
        public bool HasGroupDailyLimitConflict(
            GeneratedLesson lesson,
            IEnumerable<GeneratedLesson> scheduledLessons,
            IReadOnlyList<TimeSlot> timeSlots)
        {
            ArgumentNullException.ThrowIfNull(lesson);
            ArgumentNullException.ThrowIfNull(scheduledLessons);
            ArgumentNullException.ThrowIfNull(timeSlots);

            const int maxPairsPerDay = 5;

            TimeSlot FindTimeSlot(int timeSlotId)
            {
                return timeSlots.FirstOrDefault(x => x.Id == timeSlotId)
                    ?? throw new ArgumentException(
                        $"Временной интервал с ID {timeSlotId} не найден.",
                        nameof(timeSlots));
            }

            var groupDailyIntervals = scheduledLessons
                .Where(x =>
                    x.GroupId == lesson.GroupId &&
                    x.Date == lesson.Date)
                .Select(x => FindTimeSlot(x.TimeSlotId))
                .Select(x => (x.StartTime, x.EndTime))
                .ToHashSet();

            var lessonTimeSlot = FindTimeSlot(lesson.TimeSlotId);

            groupDailyIntervals.Add((
                lessonTimeSlot.StartTime,
                lessonTimeSlot.EndTime));

            return groupDailyIntervals.Count > maxPairsPerDay;
        }

        /// <summary>
        /// Проверяет, превышает ли количество пар одной дисциплины
        /// для группы за день установленное ограничение.
        /// </summary>
        /// <param name="lesson">Проверяемое занятие.</param>
        /// <param name="scheduledLessons">Уже назначенные занятия.</param>
        /// <param name="timeSlots">Все доступные временные интервалы.</param>
        /// <returns>
        /// true, если назначение занятия приведёт к превышению
        /// трёх пар одной дисциплины за день; иначе false.
        /// </returns>
        public bool HasGroupDisciplineDailyLimitConflict(
            GeneratedLesson lesson,
            IEnumerable<GeneratedLesson> scheduledLessons,
            IReadOnlyList<TimeSlot> timeSlots)
        {
            ArgumentNullException.ThrowIfNull(lesson);
            ArgumentNullException.ThrowIfNull(scheduledLessons);
            ArgumentNullException.ThrowIfNull(timeSlots);

            const int maxPairsPerDisciplinePerDay = 3;

            TimeSlot FindTimeSlot(int timeSlotId)
            {
                return timeSlots.FirstOrDefault(x => x.Id == timeSlotId)
                    ?? throw new ArgumentException(
                        $"Временной интервал с ID {timeSlotId} не найден.",
                        nameof(timeSlots));
            }

            var disciplineDailyIntervals = scheduledLessons
                .Where(x =>
                    x.GroupId == lesson.GroupId &&
                    x.DisciplineId == lesson.DisciplineId &&
                    x.Date == lesson.Date)
                .Select(x => FindTimeSlot(x.TimeSlotId))
                .Select(x => (x.StartTime, x.EndTime))
                .ToHashSet();

            var lessonTimeSlot = FindTimeSlot(lesson.TimeSlotId);

            disciplineDailyIntervals.Add((
                lessonTimeSlot.StartTime,
                lessonTimeSlot.EndTime));

            return disciplineDailyIntervals.Count > maxPairsPerDisciplinePerDay;
        }

        /// <summary>
        /// Проверяет, назначено ли занятие на воскресенье.
        /// </summary>
        /// <param name="date">Дата занятия.</param>
        /// <returns>
        /// true, если занятие назначено на воскресенье.
        /// </returns>
        public bool HasInvalidStudyDay(DateOnly date)
        {
            return date.DayOfWeek == DayOfWeek.Sunday;
        }

        /// <summary>
        /// Проверяет, выходит ли дата занятия за границы семестра.
        /// </summary>
        /// <param name="lesson">Проверяемое занятие.</param>
        /// <param name="semesterStart">Дата начала семестра.</param>
        /// <param name="semesterEnd">Дата окончания семестра.</param>
        /// <returns>
        /// true, если дата занятия находится вне семестра.
        /// </returns>
        public bool IsOutsideSemester(
            GeneratedLesson lesson,
            DateOnly semesterStart,
            DateOnly semesterEnd)
        {
            ArgumentNullException.ThrowIfNull(lesson);

            return lesson.Date < semesterStart ||
                   lesson.Date > semesterEnd;
        }
    }
}
