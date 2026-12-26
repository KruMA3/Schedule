using ScheduleGenerator.Constraints;
using ScheduleGenerator.Models;
using ScheduleGenerator.Models.Input;
using ScheduleGenerator.Models.Internal;
using ScheduleGenerator.Models.Output;

namespace ScheduleGenerator.Preparation
{
    /// <summary>
    /// Формирует варианты размещения заданий в подходящих учебных аудиториях.
    /// </summary>
    public sealed class LessonRoomCandidatePreparationService
    {
        private readonly HardConstraints _constraints;

        public LessonRoomCandidatePreparationService(
            HardConstraints constraints)
        {
            ArgumentNullException.ThrowIfNull(constraints);
            _constraints = constraints;
        }

        /// <summary>
        /// Подбирает подходящие аудитории для каждого кандидата с учётом вместимости и типа помещения.
        /// </summary>
        public IReadOnlyList<LessonRoomCandidate> Prepare(
            IReadOnlyList<LessonCandidate> candidates,
            IReadOnlyList<GroupInput> groups,
            IReadOnlyList<RoomInput> rooms)
        {
            ArgumentNullException.ThrowIfNull(candidates);
            ArgumentNullException.ThrowIfNull(groups);
            ArgumentNullException.ThrowIfNull(rooms);

            var result = new List<LessonRoomCandidate>();

            foreach (var candidate in candidates)
            {
                ArgumentNullException.ThrowIfNull(candidate);
                ArgumentNullException.ThrowIfNull(candidate.WeeklyTask);
                ArgumentNullException.ThrowIfNull(candidate.WeeklyTask.Task);

                var task = candidate.WeeklyTask.Task;

                var group = groups.FirstOrDefault(x => x.Id == task.GroupId);

                if (group is null)
                {
                    throw new ArgumentException(
                        $"Учебная группа с ID {task.GroupId} не найдена.",
                        nameof(groups));
                }

                var lesson = new GeneratedLesson
                {
                    GroupId = task.GroupId,
                    TeacherId = task.TeacherId,
                    DisciplineId = task.DisciplineId,
                    RoomId = 0,
                    Date = candidate.Date,
                    TimeSlotId = candidate.TimeSlot.Id,
                    Type = task.Type,
                    GroupPart = GroupPart.WholeGroup
                };

                foreach (var room in rooms)
                {
                    ArgumentNullException.ThrowIfNull(room);

                    if (_constraints.HasRoomCapacityConflict(
                            lesson, group, room))
                        continue;

                    if (_constraints.HasRoomTypeConflict(lesson, room))
                        continue;

                    result.Add(new LessonRoomCandidate
                    {
                        Candidate = candidate,
                        Room = room
                    });
                }
            }

            return result.AsReadOnly();
        }
    }
}