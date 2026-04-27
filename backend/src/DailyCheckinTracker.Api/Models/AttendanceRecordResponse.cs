namespace DailyCheckinTracker.Api.Models;

public sealed class AttendanceRecordResponse
{
    public required string UserName { get; init; }
    public required DateOnly WorkDate { get; init; }
    public required DateTime CheckInTime { get; init; }
    public DateTime? CheckOutTime { get; init; }
    public int? DurationMinutes { get; init; }
    public required AttendanceStatus Status { get; init; }
}
