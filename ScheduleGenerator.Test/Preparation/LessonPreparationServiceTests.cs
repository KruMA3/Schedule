
using ScheduleGenerator.Models;
using ScheduleGenerator.Models.Input;
using ScheduleGenerator.Models.Internal;
using ScheduleGenerator.Preparation;

namespace ScheduleGenerator.Test.Preparation
{
    /// <summary>
    /// Содержит тесты для проверки подготовки временных интервалов
    /// и учебной нагрузки.
    /// </summary>
    public sealed class LessonPreparationServiceTests
    {
        private readonly LessonPreparationService _service = new();

        #region PrepareTimeSlots — корректное преобразование данных

        [Fact]
        public void PrepareTimeSlots_ValidInput_ReturnsMappedTimeSlots()
        {
            var input = new List<TimeSlotInput>
            {
                new()
                {
                    Id = 1,
                    Name = "Первая пара",
                    SectorName = "Утренний сектор",
                    NumberPair = 1,
                    StartTime = new TimeOnly(8, 30),
                    EndTime = new TimeOnly(10, 0)
                },
                new()
                {
                    Id = 2,
                    Name = "Вторая пара",
                    SectorName = "Утренний сектор",
                    NumberPair = 2,
                    StartTime = new TimeOnly(10, 10),
                    EndTime = new TimeOnly(11, 40)
                }
            };

            var result = _service.PrepareTimeSlots(input);

            Assert.Equal(2, result.Count);

            Assert.Equal(1, result[0].Id);
            Assert.Equal("Первая пара", result[0].Name);
            Assert.Equal("Утренний сектор", result[0].SectorName);
            Assert.Equal(1, result[0].NumberPair);
            Assert.Equal(new TimeOnly(8, 30), result[0].StartTime);
            Assert.Equal(new TimeOnly(10, 0), result[0].EndTime);

            Assert.Equal(2, result[1].Id);
            Assert.Equal("Вторая пара", result[1].Name);
            Assert.Equal("Утренний сектор", result[1].SectorName);
            Assert.Equal(2, result[1].NumberPair);
            Assert.Equal(new TimeOnly(10, 10), result[1].StartTime);
            Assert.Equal(new TimeOnly(11, 40), result[1].EndTime);
        }

        #endregion

        #region PrepareTimeSlots — обработка пустых и некорректных данных

        [Fact]
        public void PrepareTimeSlots_InputIsNull_ThrowsArgumentNullException()
        {
            Assert.Throws<ArgumentNullException>(() =>
                _service.PrepareTimeSlots(null!));
        }

        [Fact]
        public void PrepareTimeSlots_InputIsEmpty_ReturnsEmptyList()
        {
            var input = new List<TimeSlotInput>();

            var result = _service.PrepareTimeSlots(input);

            Assert.Empty(result);
        }

        #endregion

        #region Prepare — подготовка учебной нагрузки

        [Fact]
        public void Prepare_ValidAssignment_ReturnsThreeRequirements()
        {
            var assignment = new TeacherSubjectInput
            {
                Id = 1,
                TeacherId = 2,
                GroupId = 3,
                DisciplineId = 4,
                LectureHours = 2,
                PracticeHours = 4,
                CourseHours = 1
            };

            var result = _service.Prepare([assignment]);

            Assert.Equal(3, result.Count);

            Assert.Equal(LessonType.Lecture, result[0].Type);
            Assert.Equal(2, result[0].DurationAcademicHours);

            Assert.Equal(LessonType.Practice, result[1].Type);
            Assert.Equal(4, result[1].DurationAcademicHours);

            Assert.Equal(LessonType.Course, result[2].Type);
            Assert.Equal(1, result[2].DurationAcademicHours);

            Assert.All(result, requirement =>
            {
                Assert.Equal(2, requirement.TeacherId);
                Assert.Equal(3, requirement.GroupId);
                Assert.Equal(4, requirement.DisciplineId);
            });
        }

        [Fact]
        public void Prepare_ZeroHours_AreSkipped()
        {
            var assignment = new TeacherSubjectInput
            {
                Id = 1,
                TeacherId = 1,
                GroupId = 1,
                DisciplineId = 1,
                LectureHours = 2,
                PracticeHours = 0,
                CourseHours = 3
            };

            var result = _service.Prepare([assignment]);

            Assert.Equal(2, result.Count);

            Assert.Equal(LessonType.Lecture, result[0].Type);
            Assert.Equal(LessonType.Course, result[1].Type);
        }

        [Fact]
        public void Prepare_MultipleAssignments_ReturnsAllRequirements()
        {
            var assignments = new[]
            {
                new TeacherSubjectInput
                {
                    Id = 1,
                    TeacherId = 1,
                    GroupId = 1,
                    DisciplineId = 1,
                    LectureHours = 2,
                    PracticeHours = 0,
                    CourseHours = 0
                },
                new TeacherSubjectInput
                {
                    Id = 2,
                    TeacherId = 2,
                    GroupId = 2,
                    DisciplineId = 2,
                    LectureHours = 0,
                    PracticeHours = 4,
                    CourseHours = 2
                }
            };

            var result = _service.Prepare(assignments);

            Assert.Equal(3, result.Count);

            Assert.Equal(1, result[0].TeacherId);
            Assert.Equal(LessonType.Lecture, result[0].Type);

            Assert.Equal(2, result[1].TeacherId);
            Assert.Equal(LessonType.Practice, result[1].Type);

            Assert.Equal(2, result[2].TeacherId);
            Assert.Equal(LessonType.Course, result[2].Type);
        }

        [Fact]
        public void Prepare_EmptyAssignments_ReturnsEmptyList()
        {
            var result = _service.Prepare(
                Array.Empty<TeacherSubjectInput>());

            Assert.Empty(result);
        }

        [Fact]
        public void Prepare_AssignmentIsNull_ThrowsArgumentNullException()
        {
            var assignments = new TeacherSubjectInput[] { null! };

            Assert.Throws<ArgumentNullException>(() =>
                _service.Prepare(assignments));
        }

        [Fact]
        public void Prepare_AssignmentsAreNull_ThrowsArgumentNullException()
        {
            Assert.Throws<ArgumentNullException>(() =>
                _service.Prepare(null!));
        }

        [Fact]
        public void Prepare_NegativeLectureHours_ThrowsArgumentOutOfRangeException()
        {
            var assignment = new TeacherSubjectInput
            {
                Id = 1,
                TeacherId = 1,
                GroupId = 1,
                DisciplineId = 1,
                LectureHours = -1,
                PracticeHours = 2,
                CourseHours = 0
            };

            Assert.Throws<ArgumentOutOfRangeException>(() =>
                _service.Prepare([assignment]));
        }

        [Fact]
        public void Prepare_NegativePracticeHours_ThrowsArgumentOutOfRangeException()
        {
            var assignment = new TeacherSubjectInput
            {
                Id = 1,
                TeacherId = 1,
                GroupId = 1,
                DisciplineId = 1,
                LectureHours = 2,
                PracticeHours = -1,
                CourseHours = 0
            };

            Assert.Throws<ArgumentOutOfRangeException>(() =>
                _service.Prepare([assignment]));
        }

        [Fact]
        public void Prepare_NegativeCourseHours_ThrowsArgumentOutOfRangeException()
        {
            var assignment = new TeacherSubjectInput
            {
                Id = 1,
                TeacherId = 1,
                GroupId = 1,
                DisciplineId = 1,
                LectureHours = 2,
                PracticeHours = 0,
                CourseHours = -1
            };

            Assert.Throws<ArgumentOutOfRangeException>(() =>
                _service.Prepare([assignment]));
        }

        [Fact]
        public void Prepare_ReturnsReadOnlyCollection()
        {
            var assignment = new TeacherSubjectInput
            {
                Id = 1,
                TeacherId = 1,
                GroupId = 1,
                DisciplineId = 1,
                LectureHours = 2,
                PracticeHours = 0,
                CourseHours = 0
            };

            var result = _service.Prepare([assignment]);

            Assert.IsAssignableFrom<IList<LessonRequirement>>(result);

            Assert.Throws<NotSupportedException>(() =>
                ((IList<LessonRequirement>)result).Add(
                    new LessonRequirement
                    {
                        TeacherId = 1,
                        GroupId = 1,
                        DisciplineId = 1,
                        Type = LessonType.Lecture,
                        DurationAcademicHours = 2
                    }));
        }

        #endregion
    }
}
