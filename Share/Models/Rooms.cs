using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Share.Models
{
    public class Rooms
    {
        public int Id { get; set; }
        public string Number { get; set; }
        public int CountPlace { get; set; }
        public int TypeRoomsId { get; set; }
        public int SectorsId { get; set; }
        public TypeRooms TypeRooms { get; set; } = null;
    }
}
