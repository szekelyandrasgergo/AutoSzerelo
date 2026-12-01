using AutoSzerelo.Server.Controllers;
using AutoSzerelo.Server.Services;
using AutoSzerelo.Shared.Models;
using Microsoft.AspNetCore.Mvc;
using NSubstitute;

namespace AutoSzerelo.Tests.Controllers;

public class ScheduleControllerUnitTests
{
    private readonly IScheduleService _service;
    private readonly ScheduleController _controller;

    public ScheduleControllerUnitTests()
    {
        _service = Substitute.For<IScheduleService>();
        _controller = new ScheduleController(_service);
    }

    [Fact]
    public async Task GetSchedule_ReturnsOkWithJobs()
    {
        var jobs = new List<Job>
        {
            new() { Id = 1 },
            new() { Id = 2 }
        };

        _service.GetScheduledJobsAsync(
                Arg.Any<DateTime>(),
                Arg.Any<DateTime>())
            .Returns(jobs);

        var result = await _controller.GetSchedule(
            DateTime.Today,
            DateTime.Today.AddDays(7));

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        Assert.Same(jobs, ok.Value);
    }

    [Fact]
    public async Task GetSchedule_ReturnsEmptyList()
    {
        var jobs = new List<Job>();

        _service.GetScheduledJobsAsync(
                Arg.Any<DateTime>(),
                Arg.Any<DateTime>())
            .Returns(jobs);

        var result = await _controller.GetSchedule(
            DateTime.Today,
            DateTime.Today.AddDays(7));

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        Assert.Empty((IEnumerable<Job>)ok.Value!);
    }
}