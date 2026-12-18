namespace Share.Models
{
    public class TeacherSubjects
    {
        public int Id { get; set; }
        public int DisciplinesId { get; set; }
        public int TeacherId { get; set; }
        public int GroupId { get; set; }
        public int PracticeTime {  get; set; }
        public int LectureTime { get; set; }
        public int CourseTime { get; set; }
    }
}
