using System.Text.Json.Serialization;

namespace Share.Models
{
    public class ScheduleRooms
    {
        public int Id { get; set; }
        public int RoomId { get; set; }
        public int ScheduleId { get; set; }

        public Rooms Room { get; set; } = null!;

        [JsonIgnore]
        public Schedule Schedule { get; set; } = null!;
    }
}