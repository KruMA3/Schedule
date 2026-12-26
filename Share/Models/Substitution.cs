using Share.Enum;
using System.Text.Json.Serialization;

namespace Share.Models
{
    public class Substitution
    {
        public int Id { get; set; }
        public int NumberPair { get; set; }
        public int AcademicTerm { get; set; }
        public GroupScope GroupScope { get; set; }
        public int DayOfWeek { get; set; }
        public TypeWeek TypeWeek { get; set; }
        public DateTime Date { get; set; }
        public PairType PairType { get; set; }

        public ICollection<SubstitutionRooms> SubstitutionRooms { get; set; }
            = new List<SubstitutionRooms>();

        public ICollection<SubstitutionTeachers> SubstitutionTeachers { get; set; }
            = new List<SubstitutionTeachers>();
    }
}