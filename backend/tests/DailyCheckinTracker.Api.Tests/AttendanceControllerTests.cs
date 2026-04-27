using DailyCheckinTracker.Api.Controllers;
using DailyCheckinTracker.Api.Models;
using DailyCheckinTracker.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace DailyCheckinTracker.Api.Tests;

public class AttendanceControllerTests
{
    [Fact]
    public void CheckIn_WithValidRequest_ReturnsOk()
    {
        var service = new InMemoryAttendanceService();
        var controller = new AttendanceController(service);

        var result = controller.CheckIn(new CheckInRequest { UserName = "Sonali" });

        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var payload = Assert.IsType<AttendanceRecordResponse>(okResult.Value);
        Assert.Equal("Sonali", payload.UserName);
        Assert.Equal(AttendanceStatus.Active, payload.Status);
    }

    [Fact]
    public void CheckIn_WithBlankName_ReturnsBadRequest()
    {
        var service = new InMemoryAttendanceService();
        var controller = new AttendanceController(service);

        var result = controller.CheckIn(new CheckInRequest { UserName = " " });

        var badRequest = Assert.IsType<BadRequestObjectResult>(result.Result);
        Assert.Contains("User name is required", badRequest.Value?.ToString());
    }

    [Fact]
    public void CheckOut_WithoutCheckIn_ReturnsBadRequest()
    {
        var service = new InMemoryAttendanceService();
        var controller = new AttendanceController(service);

        var result = controller.CheckOut(new CheckOutRequest { UserName = "Sonali" });

        var badRequest = Assert.IsType<BadRequestObjectResult>(result.Result);
        Assert.Contains("Please check in first", badRequest.Value?.ToString());
    }

    [Fact]
    public void GetRecords_ReturnsOkWithRecords()
    {
        var service = new InMemoryAttendanceService();
        service.CheckIn("Sonali");
        var controller = new AttendanceController(service);

        var result = controller.GetRecords();

        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var payload = Assert.IsType<List<AttendanceRecordResponse>>(okResult.Value);
        Assert.Single(payload);
        Assert.Equal("Sonali", payload[0].UserName);
    }
}
