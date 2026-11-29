using AutoSzerelo.Shared.Models;

namespace AutoSzerelo.Server.Services;

public interface IJobEstimationService
{
    Task<double> CalculateEstimatedHoursAsync(Job job);
    
    Task<double> CalculateEstimatedCostAsync(Job job);
}