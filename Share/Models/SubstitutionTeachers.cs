using System.Text.Json.Serialization;

namespace Share.Models
{
    public class SubstitutionTeachers
    {
        public int Id { get; set; }
        public int TeacherSubjectsId { get; set; }
        public int SubstitutionId { get; set; }

        public TeacherSubjects TeacherSubjects { get; set; } = null!;

        [JsonIgnore]
        public Substitution Substitution { get; set; } = null!;
    }
}