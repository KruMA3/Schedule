namespace ScheduleGenerator.Models.Output
{
    public sealed class GenerationConflict
    {
        public required string Code { get; init; }
        public required string Message { get; init; }
    }
}
