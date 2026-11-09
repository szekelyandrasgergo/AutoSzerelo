using AutoSzerelo.Server.Services;
using AutoSzerelo.Shared.Models;
using Microsoft.AspNetCore.Mvc;

namespace AutoSzerelo.Server.Controllers;

[ApiController]
[Route("api/[controller]")]
public class JobEstimationController : ControllerBase
{
    private readonly IJobEstimationService  _estimationService;

    public JobEstimationController(IJobEstimationService estimationService)
    {
        _estimationService = estimationService;
    }

    [HttpPost("calculate")]
    public async Task<ActionResult<double>> CalculateEstimation([FromBody] Job job)
    {
        var hours = await _estimationService.CalculateEstimatedHoursAsync(job);
        return Ok(hours);
    }
    
    
}