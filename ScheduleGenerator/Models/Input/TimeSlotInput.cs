namespace ScheduleGenerator.Models.Input
{
    public sealed class TimeSlotInput
    {
        public required int Id { get; init; }
        public required DayOfWeek DayOfWeek { get; init; }
        public required int PairNumber { get; init; }
        public required TimeOnly StartTime { get; init; }
        public required TimeOnly EndTime { get; init; }
    }
}
