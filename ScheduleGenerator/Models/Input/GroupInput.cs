namespace ScheduleGenerator.Models.Input
{
    public sealed class GroupInput
    {
        public required int Id { get; init; }
        public required string Name { get; init; }
        public required int StudentCount { get; init; }

    }
}
