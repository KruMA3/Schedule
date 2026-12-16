using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Share.Enum;

namespace Share.Models
{
    public class Schedule
    {
        public int Id { get; set; }
        public int NumberPair { get; set; }
        public int AcademicTerm { get; set; }
        public PairType PairType { get; set; }
        public int DayOfWeek { get; set; }
        public TypeWeek TypeWeek { get; set; }
        public DateTime Date { get; set; }
    }
}
