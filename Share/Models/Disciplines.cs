using System.Text.Json.Serialization;

namespace Share.Models
{
    public class Disciplines
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Code { get; set; }

        [JsonIgnore]
        public ICollection<TeacherSubjects> TeacherSubjects { get; set; }
            = new List<TeacherSubjects>();
    }
}