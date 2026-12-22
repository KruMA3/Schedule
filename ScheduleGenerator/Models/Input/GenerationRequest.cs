using System.Collections.Generic;

namespace ScheduleGenerator.Models.Input
{
    public sealed class GenerationRequest
    {
        public required int AcademicTermNumber { get; init; }

        public required DateOnly SemesterStart { get; init; }
        public required DateOnly SemesterEnd { get; init; }

        public required IReadOnlyList<GroupInput> Groups { get; init; }
        public required IReadOnlyList<TeacherInput> Teachers { get; init; }
        public required IReadOnlyList<DisciplineInput> Disciplines { get; init; }
        public required IReadOnlyList<RoomInput> Rooms { get; init; }
        public required IReadOnlyList<TimeSlotInput> TimeSlots { get; init; }
        public required IReadOnlyList<TeacherSubjectInput> TeachingAssignments { get; init; }
    }
}
