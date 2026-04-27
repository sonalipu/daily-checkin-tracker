using DailyCheckinTracker.Api.Models;
using DailyCheckinTracker.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace DailyCheckinTracker.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class AttendanceController(IAttendanceService attendanceService) : ControllerBase
{
    [HttpPost("check-in")]
    [ProducesResponseType<AttendanceRecordResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public ActionResult<AttendanceRecordResponse> CheckIn([FromBody] CheckInRequest request)
    {
        try
        {
            var record = attendanceService.CheckIn(request.UserName);
            return Ok(ToResponse(record));
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPost("check-out")]
    [ProducesResponseType<AttendanceRecordResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public ActionResult<AttendanceRecordResponse> CheckOut([FromBody] CheckOutRequest request)
    {
        try
        {
            var record = attendanceService.CheckOut(request.UserName);
            return Ok(ToResponse(record));
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (KeyNotFoundException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpGet]
    [ProducesResponseType<IReadOnlyList<AttendanceRecordResponse>>(StatusCodes.Status200OK)]
    public ActionResult<IReadOnlyList<AttendanceRecordResponse>> GetRecords()
    {
        var responses = attendanceService.GetRecords().Select(ToResponse).ToList();
        return Ok(responses);
    }

    private static AttendanceRecordResponse ToResponse(AttendanceRecord record)
    {
        return new AttendanceRecordResponse
        {
            UserName = record.UserName,
            WorkDate = record.WorkDate,
            CheckInTime = record.CheckInTime,
            CheckOutTime = record.CheckOutTime,
            DurationMinutes = record.DurationMinutes,
            Status = record.Status
        };
    }
}
