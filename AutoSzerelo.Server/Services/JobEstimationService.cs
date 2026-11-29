using AutoSzerelo.Server.Data;
using AutoSzerelo.Shared.Models;
using Microsoft.EntityFrameworkCore;

namespace AutoSzerelo.Server.Services;

public class JobEstimationService : IJobEstimationService
{
    private readonly AppDbContext _context;

    public JobEstimationService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<double> CalculateEstimatedHoursAsync(Job job)
    {
        
        double baseHours = job.Category switch
        {
            JobCategory.Karosszeria => 3.0,
            JobCategory.Motor => 8.0,
            JobCategory.Futomu => 6.0,
            JobCategory.Fekberendezes => 4.0,
            _ => 0.0
        };
        
        int currentYear = DateTime.Now.Year;
        int age = currentYear - job.Year;
        double ageWeight = age switch
        {
            <= 5 => 0.5,
            <= 10 => 1.0,
            <= 20 => 1.5,
            _ => 2.0
        };
        
        double severityWeight = job.Severity switch
        {
            <= 2 => 0.2,
            <= 4 => 0.4,
            <= 7 => 0.6,
            <= 9 => 0.8,
            10 => 1.0,
            _ => 0.0
        };
        
        int activeJobsCount = await _context.Jobs.CountAsync(j => j.Status != JobStatus.Befejezett);
        
        double workloadWeight = activeJobsCount switch
        {
            <= 2 => 1.0,
            <= 5 => 1.2,
            <= 7 => 1.4,
            _ => 2.0
        };

        return baseHours * ageWeight * severityWeight * workloadWeight;
    }
    
    public async Task<double> CalculateEstimatedCostAsync(Job job)
    {
        var estimatedHours = await CalculateEstimatedHoursAsync(job);

        double hourlyRate = job.Severity switch
        {
            <= 3 => 1500.0,
            <= 6 => 1750.0,
            _ => 2000.0
        };

        return estimatedHours * hourlyRate;
    }
}