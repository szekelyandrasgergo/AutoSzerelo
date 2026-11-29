using AutoSzerelo.Server.Services;
using AutoSzerelo.Shared.Models;
using Microsoft.AspNetCore.Mvc;

namespace AutoSzerelo.Server.Controllers;

[ApiController]
[Route("api/[controller]")]
public class JobsController : ControllerBase
{
    private readonly IJobService _jobService;

    public JobsController(IJobService jobService)
    {
        _jobService = jobService;
    }

    [HttpGet]
    public async Task<ActionResult<List<Job>>> GetJobs([FromServices] IJobEstimationService estimationService)
    {
        var jobs = await _jobService.GetAllJobsAsync();
        
        foreach (var job in jobs)
        {
            job.EstimatedHours = await estimationService.CalculateEstimatedHoursAsync(job);
        }
        
        return Ok(jobs);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Job>> GetJob(int id, [FromServices] IJobEstimationService estimationService)
    {
        var job = await _jobService.GetJobAsync(id);
        if (job == null) return NotFound();
        
        job.EstimatedHours = await estimationService.CalculateEstimatedHoursAsync(job);
        return Ok(job);
    }

    [HttpPost]
    public async Task<ActionResult<Job>> CreateJob(Job job)
    {
        try
        {
            var created = await _jobService.CreateJobAsync(job);
            return CreatedAtAction(nameof(GetJob), new { id = created.Id }, created);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateJob(int id, Job job)
    {
        try
        {
            var success = await _jobService.UpdateJobAsync(id, job);
            return success ? NoContent() : BadRequest();
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteJob(int id)
    {
        var success = await _jobService.DeleteJobAsync(id);
        return success ? NoContent() : NotFound();
    }
}