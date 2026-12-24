using ScheduleGenerator.Models.Input;
using ScheduleGenerator.Preparation;

namespace ScheduleGenerator.Tests;

public class LessonPreparationServiceTests
{
    [Fact]
    public void PrepareTimeSlots_ValidInput_ReturnsMappedTimeSlots()
    {

        var service = new LessonPreparationService();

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

        var result = service.PrepareTimeSlots(input);

        Assert.Equal(2, result.Count);

        Assert.Equal(1, result[0].Id);
        Assert.Equal("Первая пара", result[0].Name);
        Assert.Equal("Утренний сектор", result[0].SectorName);
        Assert.Equal(1, result[0].NumberPair);
        Assert.Equal(new TimeOnly(8, 30), result[0].StartTime);
        Assert.Equal(new TimeOnly(10, 0), result[0].EndTime);

        Assert.Equal(2, result[1].Id);
        Assert.Equal("Вторая пара", result[1].Name);
    }

    [Fact]
    public void PrepareTimeSlots_NullInput_ThrowsArgumentNullException()
    {

        var service = new LessonPreparationService();

        Assert.Throws<ArgumentNullException>(() =>
            service.PrepareTimeSlots(null!));
    }

    [Fact]
    public void PrepareTimeSlots_EmptyInput_ReturnsEmptyList()
    {

        var service = new LessonPreparationService();

        var input = new List<TimeSlotInput>();

        var result = service.PrepareTimeSlots(input);

        Assert.Empty(result);
    }
}