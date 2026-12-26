using ScheduleGenerator.Calendar;
using ScheduleGenerator.Models.Internal;

namespace ScheduleGenerator.Test.Calendar;

/// <summary>
/// Содержит тесты для проверки формирования учебного календаря.
/// </summary>
public sealed class StudyCalendarServiceTests
{
    private readonly StudyCalendarService _service = new();

    #region Build — формирование календаря

    [Fact]
    public void Build_SemesterStartsOnMonday_ReturnsOneWeek()
    {
        var semesterStart = new DateOnly(2026, 9, 7);
        var semesterEnd = new DateOnly(2026, 9, 13);

        var calendar = _service.Build(semesterStart, semesterEnd);

        Assert.Single(calendar.Weeks);

        var week = calendar.Weeks[0];

        Assert.Equal(1, week.Number);
        Assert.Equal(semesterStart, week.DateStart);
        Assert.Equal(semesterEnd, week.DateEnd);
        Assert.False(week.IsEven);
    }

    [Fact]
    public void Build_SemesterStartsOnWednesday_ReturnsOneWeek()
    {
        var semesterStart = new DateOnly(2026, 9, 9);
        var semesterEnd = new DateOnly(2026, 9, 13);

        var calendar = _service.Build(semesterStart, semesterEnd);

        Assert.Single(calendar.Weeks);

        var week = calendar.Weeks[0];

        Assert.Equal(1, week.Number);
        Assert.Equal(semesterStart, week.DateStart);
        Assert.Equal(semesterEnd, week.DateEnd);
        Assert.False(week.IsEven);
    }

    [Fact]
    public void Build_SemesterStartsOnMondayAndEndsInSecondWeek_ReturnsTwoWeeks()
    {
        var semesterStart = new DateOnly(2026, 9, 7);
        var semesterEnd = new DateOnly(2026, 9, 18);

        var calendar = _service.Build(semesterStart, semesterEnd);

        Assert.Equal(2, calendar.Weeks.Count);

        var week1 = calendar.Weeks[0];

        Assert.Equal(1, week1.Number);
        Assert.Equal(semesterStart, week1.DateStart);
        Assert.Equal(new DateOnly(2026, 9, 13), week1.DateEnd);
        Assert.False(week1.IsEven);

        var week2 = calendar.Weeks[1];

        Assert.Equal(2, week2.Number);
        Assert.Equal(new DateOnly(2026, 9, 14), week2.DateStart);
        Assert.Equal(semesterEnd, week2.DateEnd);
        Assert.True(week2.IsEven);
    }

    [Fact]
    public void Build_SemesterStartsAndEndsOnMonday_ReturnsOneWeek()
    {
        var semesterStart = new DateOnly(2026, 9, 7);
        var semesterEnd = new DateOnly(2026, 9, 7);

        var calendar = _service.Build(semesterStart, semesterEnd);

        Assert.Single(calendar.Weeks);

        var week = calendar.Weeks[0];

        Assert.Equal(1, week.Number);
        Assert.Equal(semesterStart, week.DateStart);
        Assert.Equal(semesterEnd, week.DateEnd);
        Assert.False(week.IsEven);
    }


    [Fact]
    public void Build_SemesterContainsOnlySunday_ReturnsNoStudyWeeks()
    {
        var semesterStart = new DateOnly(2026, 9, 13);
        var semesterEnd = new DateOnly(2026, 9, 13);

        var calendar = _service.Build(semesterStart, semesterEnd);

        Assert.Empty(calendar.Weeks);
    }


    [Fact]
    public void Build_SemesterCrossesNewYear_ReturnsTwoWeeks()
    {
        var semesterStart = new DateOnly(2026, 12, 28);
        var semesterEnd = new DateOnly(2027, 1, 10);

        var calendar = _service.Build(semesterStart, semesterEnd);

        Assert.Equal(2, calendar.Weeks.Count);

        var week1 = calendar.Weeks[0];

        Assert.Equal(1, week1.Number);
        Assert.Equal(semesterStart, week1.DateStart);
        Assert.Equal(new DateOnly(2027, 1, 3), week1.DateEnd);
        Assert.False(week1.IsEven);

        var week2 = calendar.Weeks[1];

        Assert.Equal(2, week2.Number);
        Assert.Equal(new DateOnly(2027, 1, 4), week2.DateStart);
        Assert.Equal(semesterEnd, week2.DateEnd);
        Assert.True(week2.IsEven);
    }

    [Fact]
    public void Build_SemesterStartsOnMonday_ReturnsThreeWeeks()
    {
        var semesterStart = new DateOnly(2026, 9, 7);
        var semesterEnd = new DateOnly(2026, 9, 27);

        var calendar = _service.Build(semesterStart, semesterEnd);

        Assert.Equal(3, calendar.Weeks.Count);

        var week1 = calendar.Weeks[0];
        Assert.Equal(1, week1.Number);
        Assert.False(week1.IsEven);

        var week2 = calendar.Weeks[1];
        Assert.Equal(2, week2.Number);
        Assert.True(week2.IsEven);

        var week3 = calendar.Weeks[2];
        Assert.Equal(3, week3.Number);
        Assert.False(week3.IsEven);
    }

    [Fact]
    public void Build_StartDateLaterThanEndDate_ThrowsArgumentException()
    {
        var semesterStart = new DateOnly(2026, 9, 14);
        var semesterEnd = new DateOnly(2026, 9, 13);

        Assert.Throws<ArgumentException>(() =>
            _service.Build(semesterStart, semesterEnd));
    }

    [Fact]
    public void Build_WeeksAreContinuous_ReturnsWeeksWithoutGapsOrOverlaps()
    {
        var semesterStart = new DateOnly(2026, 9, 9);
        var semesterEnd = new DateOnly(2026, 9, 25);

        var calendar = _service.Build(semesterStart, semesterEnd);

        Assert.Equal(3, calendar.Weeks.Count);

        for (int i = 0; i < calendar.Weeks.Count - 1; i++)
        {
            Assert.Equal(
                calendar.Weeks[i].DateEnd.AddDays(1),
                calendar.Weeks[i + 1].DateStart);
        }
    }



    [Fact]
    public void Build_SemesterStartsOnSunday_StartsWeekNumberingFromMonday()
    {
        var semesterStart = new DateOnly(2026, 9, 13);
        var semesterEnd = new DateOnly(2026, 9, 27);

        var calendar = _service.Build(semesterStart, semesterEnd);

        Assert.Equal(2, calendar.Weeks.Count);

        var firstWeek = calendar.Weeks[0];

        Assert.Equal(1, firstWeek.Number);
        Assert.Equal(new DateOnly(2026, 9, 14), firstWeek.DateStart);
        Assert.Equal(new DateOnly(2026, 9, 20), firstWeek.DateEnd);
        Assert.False(firstWeek.IsEven);

        var secondWeek = calendar.Weeks[1];

        Assert.Equal(2, secondWeek.Number);
        Assert.Equal(new DateOnly(2026, 9, 21), secondWeek.DateStart);
        Assert.Equal(semesterEnd, secondWeek.DateEnd);
        Assert.True(secondWeek.IsEven);
    }

    [Fact]
    public void Build_SemesterStartsOnSundayAndEndsOnMonday_ReturnsOneWeek()
    {
        var semesterStart = new DateOnly(2026, 9, 13);
        var semesterEnd = new DateOnly(2026, 9, 14);

        var calendar = _service.Build(semesterStart, semesterEnd);

        Assert.Single(calendar.Weeks);

        Assert.Equal(1, calendar.Weeks[0].Number);
        Assert.Equal(semesterEnd, calendar.Weeks[0].DateStart);
        Assert.Equal(semesterEnd, calendar.Weeks[0].DateEnd);
    }

    [Fact]
    public void Build_SemesterEndsOnDateOnlyMaxValue_DoesNotOverflow()
    {
        var semesterStart = DateOnly.MaxValue.AddDays(-2);
        var semesterEnd = DateOnly.MaxValue;

        var calendar = _service.Build(semesterStart, semesterEnd);

        Assert.NotEmpty(calendar.Weeks);
        Assert.Equal(semesterStart, calendar.Weeks[0].DateStart);
        Assert.Equal(semesterEnd, calendar.Weeks[^1].DateEnd);
    }


    #endregion

    #region FindWeek — поиск учебной недели

    [Fact]
    public void FindWeek_DateAtWeekStart_ReturnsCorrectWeek()
    {
        var calendar = _service.Build(
            new DateOnly(2026, 9, 7),
            new DateOnly(2026, 9, 20));

        var week = calendar.FindWeek(new DateOnly(2026, 9, 7));

        Assert.NotNull(week);
        Assert.Equal(1, week.Number);
    }

    [Fact]
    public void FindWeek_DateAtWeekEnd_ReturnsCorrectWeek()
    {
        var calendar = _service.Build(
            new DateOnly(2026, 9, 7),
            new DateOnly(2026, 9, 20));

        var week = calendar.FindWeek(new DateOnly(2026, 9, 13));

        Assert.NotNull(week);
        Assert.Equal(1, week.Number);
    }

    [Fact]
    public void FindWeek_DateOutsideSemester_ReturnsNull()
    {
        var calendar = _service.Build(
            new DateOnly(2026, 9, 7),
            new DateOnly(2026, 9, 20));

        var week = calendar.FindWeek(new DateOnly(2026, 9, 21));

        Assert.Null(week);
    }

    [Fact]
    public void FindWeek_DateAtFirstMondayAfterSundayStart_ReturnsFirstWeek()
    {
        var calendar = _service.Build(
            new DateOnly(2026, 9, 13),
            new DateOnly(2026, 9, 27));

        var week = calendar.FindWeek(new DateOnly(2026, 9, 14));

        Assert.NotNull(week);
        Assert.Equal(1, week.Number);
    }

    #endregion

    #region GetStudyDates — получение учебных дней

    [Fact]
    public void GetStudyDates_WeekContainsSunday_ExcludesSunday()
    {
        var calendar = _service.Build(
            new DateOnly(2026, 9, 7),
            new DateOnly(2026, 9, 13));

        var week = calendar.Weeks[0];

        var dates = _service.GetStudyDates(week);

        Assert.Equal(6, dates.Count);

        Assert.DoesNotContain(
            dates,
            date => date.DayOfWeek == DayOfWeek.Sunday);
    }

    [Fact]
    public void GetStudyDates_OnlySunday_ReturnsEmptyList()
    {
        var week = new StudyWeek
        {
            Number = 1,
            DateStart = new DateOnly(2026, 9, 13),
            DateEnd = new DateOnly(2026, 9, 13)
        };

        var dates = _service.GetStudyDates(week);

        Assert.Empty(dates);
    }


    [Fact]
    public void FindWeek_SemesterStartsOnSunday_ReturnsNullForFirstSunday()
    {
        var calendar = _service.Build(
            new DateOnly(2026, 9, 13),
            new DateOnly(2026, 9, 27));

        var week = calendar.FindWeek(new DateOnly(2026, 9, 13));

        Assert.Null(week);
    }

    [Fact]
    public void GetStudyDates_EndDateIsMaxValue_DoesNotOverflow()
    {
        var week = new StudyWeek
        {
            Number = 1,
            DateStart = DateOnly.MaxValue.AddDays(-2),
            DateEnd = DateOnly.MaxValue
        };

        var dates = _service.GetStudyDates(week);

        Assert.Equal(3, dates.Count);
        Assert.Equal(DateOnly.MaxValue, dates[^1]);
    }
    #endregion
}
