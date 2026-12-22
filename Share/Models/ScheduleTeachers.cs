using System.Text.Json.Serialization;

namespace Share.Models
{
    public class ScheduleTeachers
    {
        public int Id { get; set; }
        public int TeacherSubjectsId { get; set; }
        public int ScheduleId { get; set; }

        [JsonIgnore]
        public TeacherSubjects TeacherSubjects { get; set; }

        [JsonIgnore]
        public Schedule Schedule { get; set; }
    }
}