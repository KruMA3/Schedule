
using ScheduleGenerator.Models.Input;
using ScheduleGenerator.Preparation;

namespace ScheduleGenerator.Test.Preparation;

/// <summary>
/// Содержит тесты для проверки подготовки временных интервалов.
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
}
