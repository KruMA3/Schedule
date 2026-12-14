namespace Share.Models
{
    public class Substitution
    {
        public int Id { get; set; }
        public int RoomsId { get; set; }
        public int TeacherSubjectsId { get; set; }
        public int NumberPair { get; set; }
        public int AcademicTerm { get; set; }
        public string PairType { get; set; }
        public int DayOfWeek { get; set; }
        public string TypeWeek { get; set; }
        public DateTime Date { get; set; }
    }
}
