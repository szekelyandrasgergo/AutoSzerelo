using AutoSzerelo.Server.Services;
using AutoSzerelo.Shared.Models;
using Microsoft.AspNetCore.Mvc;

namespace AutoSzerelo.Server.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ScheduleController : ControllerBase
{
    private readonly IScheduleService _scheduleService;

    public ScheduleController(IScheduleService scheduleService)
    {
        _scheduleService = scheduleService;
    }

    [HttpGet]
    public async Task<ActionResult<List<Job>>> GetSchedule([FromQuery] DateTime startDate, [FromQuery] DateTime endDate)
    {
        var jobs = await _scheduleService.GetScheduledJobsAsync(startDate, endDate);
        return Ok(jobs);
    }
}