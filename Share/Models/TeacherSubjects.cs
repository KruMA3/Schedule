using System.Text.Json.Serialization;

namespace Share.Models
{
    public class TeacherSubjects
    {
        public int Id { get; set; }
        public int DisciplinesId { get; set; }
        public int TeacherId { get; set; }
        public int GroupId { get; set; }
        public int PracticeTime { get; set; }
        public int LectureTime { get; set; }
        public int CourseTime { get; set; }

        public Disciplines Disciplines { get; set; }
        [JsonIgnore] public Teacher Teacher { get; set; }
        [JsonIgnore] public Group Group { get; set; }

        [JsonIgnore]
        public ICollection<ScheduleTeachers> ScheduleTeachers { get; set; }
            = new List<ScheduleTeachers>();

        [JsonIgnore]
        public ICollection<SubstitutionTeachers> SubstitutionTeachers { get; set; }
            = new List<SubstitutionTeachers>();
    }
}