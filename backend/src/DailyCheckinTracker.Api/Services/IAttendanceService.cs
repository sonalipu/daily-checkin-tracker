using DailyCheckinTracker.Api.Models;

namespace DailyCheckinTracker.Api.Services;

public interface IAttendanceService
{
    AttendanceRecord CheckIn(string userName);
    AttendanceRecord CheckOut(string userName);
    IReadOnlyList<AttendanceRecord> GetRecords();
}
