using AutoSzerelo.Shared.Models;

namespace AutoSzerelo.Server.Services;

public interface IScheduleService
{
    Task<List<Job>> GetScheduledJobsAsync(DateTime startDate, DateTime endDate);
    Task RescheduleAndSaveAsync();
}