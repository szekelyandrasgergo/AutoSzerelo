using AutoSzerelo.Shared.Models;

namespace AutoSzerelo.Server.Services;

public interface IJobService
{
    Task<IEnumerable<Job>> GetAllJobsAsync();
    Task<Job?> GetJobAsync(int id);
    Task<Job> CreateJobAsync(Job job);
    Task<bool> UpdateJobAsync(int id, Job job);
    Task<bool> DeleteJobAsync(int id);
}