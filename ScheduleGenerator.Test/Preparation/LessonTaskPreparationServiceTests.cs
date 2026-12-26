using ScheduleGenerator.Models;
using ScheduleGenerator.Models.Internal;
using ScheduleGenerator.Preparation;

namespace ScheduleGenerator.Test.Preparation;

/// <summary>
/// Содержит тесты для проверки подготовки заданий на проведение занятий.
/// </summary>
public sealed class LessonTaskPreparationServiceTests
{
    private readonly LessonTaskPreparationService _service = new();

    #region Prepare — разбиение академических часов на задания

    [Theory]
    [InlineData(1, 1, 1)]
    [InlineData(2, 1, 2)]
    [InlineData(3, 2, 3)]
    [InlineData(4, 2, 4)]
    [InlineData(5, 3, 5)]
    [InlineData(6, 3, 6)]
    public void Prepare_ShouldSplitAcademicHoursCorrectly(
        int academicHours,
        int expectedTaskCount,
        int expectedTotalHours)
    {
        var requirements = new[]
        {
            CreateRequirement(academicHours)
        };

        var result = _service.Prepare(requirements);

        Assert.Equal(expectedTaskCount, result.Count);
        Assert.Equal(
            expectedTotalHours,
            result.Sum(task => task.DurationAcademicHours));

        Assert.All(result, task =>
        {
            Assert.Equal(1, task.TeacherId);
            Assert.Equal(2, task.GroupId);
            Assert.Equal(3, task.DisciplineId);
            Assert.Equal(LessonType.Practice, task.Type);
        });
    }

    #endregion

    #region Prepare — обработка пустых и некорректных данных

    [Fact]
    public void Prepare_RequirementsAreEmpty_ReturnsEmptyList()
    {
        var result = _service.Prepare(
            Array.Empty<LessonRequirement>());

        Assert.Empty(result);
    }

    [Fact]
    public void Prepare_RequirementsAreNull_ThrowsArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(() =>
            _service.Prepare(null!));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(-5)]
    public void Prepare_DurationIsNotPositive_ThrowsArgumentOutOfRangeException(
        int academicHours)
    {
        var requirements = new[]
        {
            CreateRequirement(academicHours)
        };

        Assert.Throws<ArgumentOutOfRangeException>(() =>
            _service.Prepare(requirements));
    }

    #endregion

    #region Вспомогательные методы

    private static LessonRequirement CreateRequirement(int academicHours)
    {
        return new LessonRequirement
        {
            TeacherId = 1,
            GroupId = 2,
            DisciplineId = 3,
            Type = LessonType.Practice,
            DurationAcademicHours = academicHours
        };
    }

    #endregion
}