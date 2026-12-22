namespace ScheduleGenerator.Models.Input
{
    public sealed class RoomInput
    {
        public required int Id { get; init; }
        public required string Numder { get; init; }
        public required int Capacity { get; init; }
        public required int RoomTypeId { get; init; }
    }
}
