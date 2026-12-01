using AutoSzerelo.Server.Controllers;
using AutoSzerelo.Server.Services;
using AutoSzerelo.Shared.Models;
using Microsoft.AspNetCore.Mvc;
using NSubstitute;
using NSubstitute.ExceptionExtensions;

namespace AutoSzerelo.Tests.Controllers;

public class JobsControllerUnitTests
{
    private readonly IJobService _jobService = Substitute.For<IJobService>();
    private readonly IJobEstimationService _estimation = Substitute.For<IJobEstimationService>();
    private readonly JobsController _controller;

    public JobsControllerUnitTests()
    {
        _controller = new JobsController(_jobService);
    }

    [Fact]
    public async Task Jobs_GetJobs_ReturnsOkWithEstimatedHoursSet()
    {
        var jobs = new List<Job> { new() { Id = 1 }, new() { Id = 2 } };
        _jobService.GetAllJobsAsync().Returns(jobs);
        _estimation.CalculateEstimatedHoursAsync(jobs[0]).Returns(3.0);
        _estimation.CalculateEstimatedHoursAsync(jobs[1]).Returns(7.5);

        var result = await _controller.GetJobs(_estimation);

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        Assert.Same(jobs, ok.Value);
        Assert.Equal(3.0, jobs[0].EstimatedHours);
        Assert.Equal(7.5, jobs[1].EstimatedHours);
    }

    [Fact]
    public async Task ExistingJob_GetJob_ReturnsOkWithEstimatedHours()
    {
        var job = new Job { Id = 1 };
        _jobService.GetJobAsync(1).Returns(job);
        _estimation.CalculateEstimatedHoursAsync(job).Returns(4.0);

        var result = await _controller.GetJob(1, _estimation);

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        Assert.Same(job, ok.Value);
        Assert.Equal(4.0, job.EstimatedHours);
    }

    [Fact]
    public async Task NonExistingJob_GetJob_ReturnsNotFound()
    {
        _jobService.GetJobAsync(99).Returns((Job?)null);

        var result = await _controller.GetJob(99, _estimation);

        Assert.IsType<NotFoundResult>(result.Result);
    }

    [Fact]
    public async Task ValidJob_CreateJob_ReturnsCreatedAtAction()
    {
        var input = new Job();
        _jobService.CreateJobAsync(input).Returns(new Job { Id = 7 });

        var result = await _controller.CreateJob(input);

        var created = Assert.IsType<CreatedAtActionResult>(result.Result);
        Assert.Equal(nameof(JobsController.GetJob), created.ActionName);
        Assert.Equal(7, created.RouteValues!["id"]);
    }

    [Fact]
    public async Task ServiceThrowsArgumentException_CreateJob_ReturnsBadRequest()
    {
        var input = new Job();
        _jobService.CreateJobAsync(input).ThrowsAsync(new ArgumentException("Hibás"));

        var result = await _controller.CreateJob(input);

        var bad = Assert.IsType<BadRequestObjectResult>(result.Result);
        Assert.Equal("Hibás", bad.Value);
    }

    [Fact]
    public async Task ExistingJob_UpdateJob_ReturnsNoContent()
    {
        var job = new Job { Id = 1 };
        _jobService.UpdateJobAsync(1, job).Returns(true);

        var result = await _controller.UpdateJob(1, job);

        Assert.IsType<NoContentResult>(result);
    }

    [Fact]
    public async Task NonExistingJob_UpdateJob_ReturnsBadRequest()
    {
        var job = new Job { Id = 99 };
        _jobService.UpdateJobAsync(99, job).Returns(false);

        var result = await _controller.UpdateJob(99, job);

        Assert.IsType<BadRequestResult>(result);
    }

    [Fact]
    public async Task ServiceThrowsArgumentException_UpdateJob_ReturnsBadRequestWithMessage()
    {
        var job = new Job { Id = 1 };
        _jobService.UpdateJobAsync(1, job).ThrowsAsync(new ArgumentException("Csak előre"));

        var result = await _controller.UpdateJob(1, job);

        var bad = Assert.IsType<BadRequestObjectResult>(result);
        Assert.Equal("Csak előre", bad.Value);
    }

    [Fact]
    public async Task ExistingJob_DeleteJob_ReturnsNoContent()
    {
        _jobService.DeleteJobAsync(1).Returns(true);

        var result = await _controller.DeleteJob(1);

        Assert.IsType<NoContentResult>(result);
    }

    [Fact]
    public async Task NonExistingJob_DeleteJob_ReturnsNotFound()
    {
        _jobService.DeleteJobAsync(99).Returns(false);

        var result = await _controller.DeleteJob(99);

        Assert.IsType<NotFoundResult>(result);
    }
}