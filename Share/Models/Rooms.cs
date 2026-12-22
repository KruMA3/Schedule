using System.Text.Json.Serialization;

namespace Share.Models
{
    public class Rooms
    {
        public int Id { get; set; }
        public string Number { get; set; }
        public int CountPlace { get; set; }
        public int TypeRoomsId { get; set; }
        public int SectorsId { get; set; }

        [JsonIgnore]
        public TypeRooms TypeRooms { get; set; } = null!;

        [JsonIgnore]
        public Sectors Sectors { get; set; } = null!;
    }
}