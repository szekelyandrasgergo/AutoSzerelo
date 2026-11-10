using AutoSzerelo.Server.Services;
using AutoSzerelo.Shared.Models;
using Microsoft.AspNetCore.Mvc;

namespace AutoSzerelo.Server.Controllers;

[ApiController]
[Route("api/[controller]")]
public class JobController : ControllerBase
{
    private readonly IJobService _jobService;

    public JobController(IJobService jobService)
    {
        _jobService = jobService;
    }

    [HttpGet]
    public async Task<ActionResult<List<Job>>> GetJobs()
        => Ok(await _jobService.GetAllJobsAsync());

    [HttpGet("{id}")]
    public async Task<ActionResult<Job>> GetJob(int id)
    {
        var job = await _jobService.GetJobAsync(id);
        return  job == null ? NotFound() : Ok(job);
    }

    [HttpPost]
    public async Task<ActionResult<Job>> CreateJob(Job job)
    {
        try
        {
            var created = _jobService.CreateJobAsync(job);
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
        var success = await  _jobService.DeleteJobAsync(id);
        return success ? NoContent() : NotFound();
    }
}