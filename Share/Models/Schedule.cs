using Share.Enum;
using System.Text.Json.Serialization;

namespace Share.Models
{
    public class Schedule
    {
        public int Id { get; set; }
        public int NumberPair { get; set; }
        public int AcademicTerm { get; set; }
        public GroupScope GroupScope { get; set; }
        public int DayOfWeek { get; set; }
        public TypeWeek TypeWeek { get; set; }
        public DateTime Date { get; set; }
        public PairType PairType { get; set; }

        [JsonIgnore]
        public ICollection<ScheduleRooms> ScheduleRooms { get; set; }
            = new List<ScheduleRooms>();

        [JsonIgnore]
        public ICollection<ScheduleTeachers> ScheduleTeachers { get; set; }
            = new List<ScheduleTeachers>();
    }
}