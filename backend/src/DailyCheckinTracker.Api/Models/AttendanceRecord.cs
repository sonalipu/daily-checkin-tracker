namespace DailyCheckinTracker.Api.Models;

public sealed class AttendanceRecord
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public required string UserName { get; init; }
    public required DateOnly WorkDate { get; init; }
    public required DateTime CheckInTime { get; init; }
    public DateTime? CheckOutTime { get; set; }
    public int? DurationMinutes { get; set; }
    public AttendanceStatus Status { get; set; } = AttendanceStatus.Active;
}
