using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Share.Models
{
    public class TypeRooms
    {
        public int Id { get; set; }
        public string TypeName { get; set; }
        public ICollection<Rooms> Rooms { get; set; } = new List<Rooms>();
    }
}
