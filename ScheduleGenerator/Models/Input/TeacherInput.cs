namespace ScheduleGenerator.Models.Input
{
    public sealed class TeacherInput
    {
        public required int Id { get; init; }
        public required string FullName { get; init; }
        public required int MaxPairsPerDay { get; init; }

        ///<summary>
        ///Хранит интервал, когда преподаватель доступен
        ///<summary>
        public IReadOnlyList<int>? AvailableTimeSlotIds { get; init; }

        ///<summary>
        ///Предпочтительные временные интервалы
        ///<summary>
        public IReadOnlyList<int>? PreferredTimeSlotIds { get; init; }
            = Array.Empty<int>();
    }
}
