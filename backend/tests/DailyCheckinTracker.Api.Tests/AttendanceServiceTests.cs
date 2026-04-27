using DailyCheckinTracker.Api.Models;
using DailyCheckinTracker.Api.Services;

namespace DailyCheckinTracker.Api.Tests;

public class AttendanceServiceTests
{
    private readonly InMemoryAttendanceService _service = new();

    [Fact]
    public void CheckIn_WithValidName_CreatesActiveRecord()
    {
        var result = _service.CheckIn("Sonali");

        Assert.Equal("Sonali", result.UserName);
        Assert.Equal(AttendanceStatus.Active, result.Status);
        Assert.NotEqual(default, result.CheckInTime);
        Assert.Null(result.CheckOutTime);
        Assert.Null(result.DurationMinutes);
    }

    [Fact]
    public void CheckIn_WithBlankName_ThrowsArgumentException()
    {
        var action = () => _service.CheckIn("   ");

        var exception = Assert.Throws<ArgumentException>(action);
        Assert.Contains("User name is required", exception.Message);
    }

    [Fact]
    public void CheckIn_WhenActiveSessionExistsForSameDay_ThrowsInvalidOperationException()
    {
        _service.CheckIn("Sonali");

        var action = () => _service.CheckIn("Sonali");

        var exception = Assert.Throws<InvalidOperationException>(action);
        Assert.Contains("active session already exists", exception.Message, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void CheckOut_WithActiveSession_CompletesRecordAndSetsDuration()
    {
        _service.CheckIn("Sonali");

        var result = _service.CheckOut("Sonali");

        Assert.Equal(AttendanceStatus.Completed, result.Status);
        Assert.NotNull(result.CheckOutTime);
        Assert.NotNull(result.DurationMinutes);
        Assert.True(result.DurationMinutes >= 0);
    }

    [Fact]
    public void CheckOut_WithoutActiveSession_ThrowsKeyNotFoundException()
    {
        var action = () => _service.CheckOut("Sonali");

        var exception = Assert.Throws<KeyNotFoundException>(action);
        Assert.Contains("Please check in first", exception.Message);
    }

    [Fact]
    public void GetRecords_ReturnsRecordsInDescendingCheckInOrder()
    {
        _service.CheckIn("First");
        _service.CheckOut("First");
        _service.CheckIn("Second");

        var records = _service.GetRecords();

        Assert.Equal(2, records.Count);
        Assert.Equal("Second", records[0].UserName);
        Assert.Equal("First", records[1].UserName);
    }
}
