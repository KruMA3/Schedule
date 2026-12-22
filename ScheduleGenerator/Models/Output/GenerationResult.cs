namespace ScheduleGenerator.Models.Output
{
    public sealed class GenerationResult
    {
        public required GenerationStatus Status { get; init; }
        public IReadOnlyList<GeneratedLesson> Lesson { get; init; }
            = Array.Empty<GeneratedLesson>();
        public IReadOnlyList<GenerationConflict> Conflicts { get; init; }
            = Array.Empty<GenerationConflict>();
        public IReadOnlyList<GenerationWarning> Warnings { get; init; }
            = Array.Empty<GenerationWarning>();
    }
}
