using AutoSzerelo.Server.Data;
using AutoSzerelo.Shared.Models;
using Microsoft.EntityFrameworkCore;

namespace AutoSzerelo.Server.Services;

public class JobService : IJobService

{
    private readonly AppDbContext _context;
    private readonly IJobEstimationService _estimationService;
    private readonly IScheduleService _scheduleService;
    
    public JobService(AppDbContext context, IJobEstimationService estimationService,
        IScheduleService scheduleService)
    {
        _context = context;
        _estimationService = estimationService;
        _scheduleService = scheduleService;
    }
    
    public async Task<IEnumerable<Job>> GetAllJobsAsync()
    => await _context.Jobs.Include(j => j.Customer).ToListAsync();

    public async Task<Job?> GetJobAsync(int id)
    => await _context.Jobs.Include(j => j.Customer).FirstOrDefaultAsync(j => j.Id == id);

    public async Task<Job> CreateJobAsync(Job job)
    {
        ValidateJob(job);
        _context.Jobs.Add(job);
        await _context.SaveChangesAsync();
        await _scheduleService.RescheduleAndSaveAsync(); 
        return job;
    }

    private void ValidateJob(Job job)
    {
        if (job.Status == JobStatus.Befejezett && string.IsNullOrEmpty(job.RepairLog))
        {
            throw new ArgumentException("Befejezett állapothoz kötelező kitölteni a javítási naplót!");
        }
    }

    public async Task<bool> UpdateJobAsync(int id, Job job)
    {
        if (id != job.Id) return false;

        var existingJob = await _context.Jobs.FindAsync(id);
        if (existingJob == null) return false;

        if (job.Status < existingJob.Status)
        {
            throw new ArgumentException("A munka állapotát csak előre lehet léptetni!");
        }

        ValidateJob(job);

        if (job.Status == JobStatus.Befejezett && existingJob.Status != JobStatus.Befejezett)
        {
            existingJob.CompletedDate = DateTime.Today;
        }
        
        existingJob.CustomerId = job.CustomerId;
        existingJob.Category = job.Category;
        existingJob.Year = job.Year;
        existingJob.Severity = job.Severity;
        existingJob.Description = job.Description;
        existingJob.Status = job.Status;
        existingJob.RepairLog = job.RepairLog;
        existingJob.StartDate = job.StartDate;
        
        try 
        { 
            await _context.SaveChangesAsync(); 
            await _scheduleService.RescheduleAndSaveAsync(); 
            return true; 
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!await _context.Jobs.AnyAsync(e => e.Id == id)) return false;
            throw;
        }
    }

    public async Task<bool> DeleteJobAsync(int id)
    {
        var job = await _context.Jobs.FindAsync(id);
        if (job == null) return false;
        _context.Jobs.Remove(job);
        await  _context.SaveChangesAsync();
        await _scheduleService.RescheduleAndSaveAsync(); 
        return true;
    }
}