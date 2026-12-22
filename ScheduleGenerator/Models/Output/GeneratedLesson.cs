namespace ScheduleGenerator.Models.Output
{
    public sealed class GeneratedLesson
    {
        public required int GroupId { get; init; }
        public required int TeacherId { get; init; }
        public required int DisciplineId { get; init; }
        public required int RoomId { get; init; }

        public required DateOnly Date { get; init; }
        public required int TimeSlotId { get; init; }
        public required Type Type { get; init; }
        public required GroupPart GroupPart { get; init; }
    }
}
