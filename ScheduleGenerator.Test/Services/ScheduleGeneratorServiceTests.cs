using ScheduleGenerator;
using ScheduleGenerator.Calendar;
using ScheduleGenerator.Constraints;
using ScheduleGenerator.Models;
using ScheduleGenerator.Models.Input;
using ScheduleGenerator.Preparation;
using ScheduleGenerator.Validation;

namespace ScheduleGenerator.Test.Services
{
    /// <summary>
    /// Проверяет работу основного сервиса подготовки расписания.
    /// </summary>
    public sealed class ScheduleGeneratorServiceTests
    {
        private readonly ScheduleGeneratorService _service;

        public ScheduleGeneratorServiceTests()
        {
            var calendarService = new StudyCalendarService();

            _service = new ScheduleGeneratorService(
                new GenerationRequestValidator(),
                new LessonPreparationService(),
                new LessonTaskPreparationService(),
                calendarService,
                new LessonWeekDistributionService(),
                new LessonCandidatePreparationService(calendarService),
                new LessonRoomCandidatePreparationService(
                    new HardConstraints()));
        }

        #region Проверка подготовки данных

        /// <summary>
        /// Проверяет полную подготовку корректного запроса.
        /// </summary>
        [Fact]
        public void Prepare_ValidRequest_ReturnsCompletePreparationResult()
        {
            var request = CreateValidRequest();

            var result = _service.Prepare(request);

            Assert.Single(result.Requirements);
            Assert.Single(result.Tasks);
            Assert.Single(result.WeeklyTasks);
            Assert.Single(result.TimeSlots);

            Assert.Equal(6, result.Candidates.Count);
            Assert.Equal(6, result.RoomCandidates.Count);

            Assert.Equal(2, result.Requirements[0].DurationAcademicHours);
            Assert.Equal(LessonType.Lecture, result.Requirements[0].Type);

            Assert.Equal(2, result.Tasks[0].DurationAcademicHours);
            Assert.Equal(1, result.WeeklyTasks[0].WeekNumber);

            Assert.All(result.Candidates, candidate =>
                Assert.Equal(1, candidate.TimeSlot.Id));

            Assert.All(result.RoomCandidates, candidate =>
                Assert.Equal(1, candidate.Room.Id));
        }

        /// <summary>
        /// Проверяет, что кандидаты создаются на каждый учебный день недели.
        /// </summary>
        [Fact]
        public void Prepare_ValidRequest_CreatesCandidatesForSixStudyDays()
        {
            var request = CreateValidRequest();

            var result = _service.Prepare(request);

            Assert.Equal(6, result.Candidates
                .Select(candidate => candidate.Date)
                .Distinct()
                .Count());

            Assert.All(result.Candidates, candidate =>
            {
                Assert.InRange(
                    candidate.Date,
                    request.SemesterStart,
                    request.SemesterEnd);

                Assert.NotEqual(
                    DayOfWeek.Sunday,
                    candidate.Date.DayOfWeek);
            });
        }

        /// <summary>
        /// Проверяет, что подготовленные задания получают подходящие аудитории.
        /// </summary>
        [Fact]
        public void Prepare_ValidRequest_CreatesRoomCandidates()
        {
            var request = CreateValidRequest();

            var result = _service.Prepare(request);

            Assert.NotEmpty(result.RoomCandidates);

            Assert.All(result.RoomCandidates, candidate =>
            {
                Assert.Equal(1, candidate.Candidate.WeeklyTask.Task.GroupId);
                Assert.Equal(1, candidate.Room.Id);
            });
        }

        #endregion

        #region Проверка входных данных

        /// <summary>
        /// Проверяет обработку null вместо запроса.
        /// </summary>
        [Fact]
        public void Prepare_NullRequest_ThrowsArgumentNullException()
        {
            var exception = Assert.Throws<ArgumentNullException>(
                () => _service.Prepare(null!));

            Assert.Equal("request", exception.ParamName);
        }

        /// <summary>
        /// Проверяет обработку запроса без учебных групп.
        /// </summary>
        [Fact]
        public void Prepare_RequestWithoutGroups_ThrowsArgumentException()
        {
            var request = CreateValidRequest(groups: []);

            var exception = Assert.Throws<ArgumentException>(
                () => _service.Prepare(request));

            Assert.NotNull(exception);
        }

        #endregion

        #region Вспомогательные методы

        private static GenerationRequest CreateValidRequest(
            IReadOnlyList<GroupInput>? groups = null)
        {
            return new GenerationRequest
            {
                AcademicTermNumber = 1,

                SemesterStart = new DateOnly(2026, 9, 7),
                SemesterEnd = new DateOnly(2026, 9, 13),

                Groups = groups ??
                [
                    new GroupInput
                {
                    Id = 1,
                    Name = "ИСП-23-1",
                    StudentCount = 25
                }
                ],

                Teachers =
                [
                    new TeacherInput
                {
                    Id = 1,
                    FullName = "Иванов Иван Иванович",
                    MaxPairsPerDay = 5
                }
                ],

                Disciplines =
                [
                    new DisciplineInput
                {
                    Id = 1,
                    Name = "Программирование"
                }
                ],

                Rooms =
                [
                    new RoomInput
                {
                    Id = 1,
                    Number = "101",
                    Capacity = 30,
                    RoomTypeId = 1
                }
                ],

                TimeSlots =
                [
                    new TimeSlotInput
                {
                    Id = 1,
                    Name = "Первая пара",
                    SectorName = "А",
                    NumberPair = 1,
                    StartTime = new TimeOnly(8, 30),
                    EndTime = new TimeOnly(10, 0)
                }
                ],

                TeachingAssignments =
                [
                    new TeacherSubjectInput
                {
                    Id = 1,
                    TeacherId = 1,
                    GroupId = 1,
                    DisciplineId = 1,
                    LectureHours = 2,
                    PracticeHours = 0,
                    CourseHours = 0
                }
                ]
            };
        }

        #endregion
    }
}