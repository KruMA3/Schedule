using ScheduleGenerator.Models;
using ScheduleGenerator.Models.Input;
using ScheduleGenerator.Models.Internal;


namespace ScheduleGenerator.Preparation
{
    public  class LessonPreparationService
    {
        public IReadOnlyList<LessonRequirement> Prepare(
            IReadOnlyList<TeacherSubjectInput> assignments)
        {
            ArgumentNullException.ThrowIfNull(assignments);

            var requirement = new List<LessonRequirement>();
            
            foreach (var assignment in assignments)
            {
                AddRequirement(
                    assignment,
                    LessonType.Lecture,
                    assignment.LectureHours,
                    requirement);

                AddRequirement(
                    assignment,
                    LessonType.Practice,
                    assignment.PracticeHours,
                    requirement);

                AddRequirement(
                    assignment,
                    LessonType.Course,
                    assignment.CourseHours,
                    requirement);
            }

            return requirement;
        }

        private static void AddRequirement(
            TeacherSubjectInput assignment,
            LessonType type,
            int academicHours,
            List<LessonRequirement> requirements)
        {
            if (academicHours < 0)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(academicHours),
                    "Количество академических часов не может быть отрицательным.");
            }
            if (academicHours == 0)
            {
                return;
            }
            requirements.Add(new LessonRequirement {
                TeacherId = assignment.TeacherId,
                GroupId = assignment.GroupId,
                DisciplineId = assignment.DisciplineId,
                Type = type,
                AcademicHours = academicHours
            });
        }
    }
}
