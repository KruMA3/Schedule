namespace RestAPI.Models.Generation
{
    /// <summary>
    /// Результат подтверждения и сохранения расписания.
    /// </summary>
    public sealed class ConfirmScheduleResponseDto
    {
        public bool Success { get; set; }

        public string Message { get; set; } = string.Empty;

        public int SavedLessonsCount { get; set; }

        public List<string> Errors { get; set; } = new();
    }
}