using System.Text.Json.Serialization;

namespace Share.Models
{
    public class SubstitutionRooms
    {
        public int Id { get; set; }
        public int RoomId { get; set; }
        public int SubstitutionId { get; set; }

        public Rooms Room { get; set; } = null!;

        [JsonIgnore]
        public Substitution Substitution { get; set; } = null!;
    }
}