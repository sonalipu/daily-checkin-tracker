using DailyCheckinTracker.Api.Models;

namespace DailyCheckinTracker.Api.Services;

public sealed class InMemoryAttendanceService : IAttendanceService
{
    private readonly List<AttendanceRecord> _records = [];
    private readonly Lock _gate = new();

    public AttendanceRecord CheckIn(string userName)
    {
        var normalizedUserName = NormalizeUserName(userName);
        var now = DateTime.Now;
        var today = DateOnly.FromDateTime(now);

        lock (_gate)
        {
            var hasActiveSession = _records.Any(r =>
                r.UserName.Equals(normalizedUserName, StringComparison.OrdinalIgnoreCase) &&
                r.WorkDate == today &&
                r.Status == AttendanceStatus.Active);

            if (hasActiveSession)
            {
                throw new InvalidOperationException("An active session already exists for this user today.");
            }

            var record = new AttendanceRecord
            {
                UserName = normalizedUserName,
                WorkDate = today,
                CheckInTime = now,
                Status = AttendanceStatus.Active
            };

            _records.Add(record);
            return record;
        }
    }

    public AttendanceRecord CheckOut(string userName)
    {
        var normalizedUserName = NormalizeUserName(userName);
        var now = DateTime.Now;

        lock (_gate)
        {
            var activeRecord = _records
                .Where(r =>
                    r.UserName.Equals(normalizedUserName, StringComparison.OrdinalIgnoreCase) &&
                    r.Status == AttendanceStatus.Active)
                .OrderByDescending(r => r.CheckInTime)
                .FirstOrDefault();

            if (activeRecord is null)
            {
                throw new KeyNotFoundException("No active session found. Please check in first.");
            }

            activeRecord.CheckOutTime = now;
            activeRecord.Status = AttendanceStatus.Completed;
            activeRecord.DurationMinutes = (int)Math.Round((now - activeRecord.CheckInTime).TotalMinutes, MidpointRounding.AwayFromZero);

            return activeRecord;
        }
    }

    public IReadOnlyList<AttendanceRecord> GetRecords()
    {
        lock (_gate)
        {
            return _records
                .OrderByDescending(r => r.WorkDate)
                .ThenByDescending(r => r.CheckInTime)
                .ToList();
        }
    }

    private static string NormalizeUserName(string userName)
    {
        var normalizedUserName = userName.Trim();
        if (string.IsNullOrWhiteSpace(normalizedUserName))
        {
            throw new ArgumentException("User name is required.", nameof(userName));
        }

        return normalizedUserName;
    }
}
