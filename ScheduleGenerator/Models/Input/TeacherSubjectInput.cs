namespace ScheduleGenerator.Models.Input
{
    public sealed class TeacherSubjectInput
    {
        public required int Id { get; init; }
        public required int TeacherId { get; init; }
        public required int GroupId { get; init; }
        public required int DisciplineId { get; init; }

        public required int LectureHours { get; init; }
        public required int PracticeHours { get; init; }
        public required int CourseHours { get; init; }
    }
}
