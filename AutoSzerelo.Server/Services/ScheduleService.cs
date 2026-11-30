using AutoSzerelo.Server.Data;
using AutoSzerelo.Shared.Models;
using Microsoft.EntityFrameworkCore;

namespace AutoSzerelo.Server.Services;

public class ScheduleService : IScheduleService
{
    private const int WorkdayStartHour = 8;
    private const int WorkdayEndHour = 16;

    private readonly AppDbContext _context;
    private readonly IJobEstimationService _estimationService;

    public ScheduleService(AppDbContext context, IJobEstimationService estimationService)
    {
        _context = context;
        _estimationService = estimationService;
    }

    public async Task<List<Job>> GetScheduledJobsAsync(DateTime startDate, DateTime endDate)
    {
        var all = await ScheduleAllAsync();

        return all
            .Where(j => j.CalculatedStart < endDate.Date.AddDays(1)
                     && j.CalculatedEnd > startDate.Date)
            .ToList();
    }

    public async Task RescheduleAndSaveAsync()
    {
        var all = await ScheduleAllAsync();

        foreach (var job in all)
        {
            if (job.CalculatedStart.HasValue)
                job.StartDate = job.CalculatedStart.Value;
        }

        await _context.SaveChangesAsync();
    }

    private async Task<List<Job>> ScheduleAllAsync()
    {
        var jobs = (await _context.Jobs
                .Include(j => j.Customer)
                .ToListAsync())
            .OrderBy(j => j.StartDate.Date)
            .ThenBy(j => j.Id)
            .ToList();

        if (!jobs.Any()) return jobs;

        DateTime cursor = NormalizeToWorkday(jobs.First().StartDate);

        foreach (var job in jobs)
        {
            var estimatedHours = await _estimationService.CalculateEstimatedHoursAsync(job);
            var remainingHours = estimatedHours;

            var jobStart = NormalizeToWorkday(job.StartDate);
            if (jobStart > cursor)
            {
                cursor = jobStart;
            }

            cursor = NormalizeToWorkday(cursor);

            cursor = new DateTime(cursor.Year, cursor.Month, cursor.Day, cursor.Hour, (cursor.Minute / 5) * 5, 0);

            job.CalculatedStart = cursor;

            while (remainingHours > 0)
            {
                if (cursor.Hour >= WorkdayEndHour)
                {
                    cursor = cursor.Date.AddDays(1).AddHours(WorkdayStartHour);
                    cursor = NormalizeToWorkday(cursor);
                }

                var endOfDay = cursor.Date.AddHours(WorkdayEndHour);
                var availableHoursToday = (endOfDay - cursor).TotalHours;

                if (remainingHours <= availableHoursToday)
                {
                    cursor = cursor.AddHours(remainingHours);
                    remainingHours = 0;
                }
                else
                {
                    remainingHours -= availableHoursToday;
                    cursor = cursor.Date.AddDays(1).AddHours(WorkdayStartHour);
                    cursor = NormalizeToWorkday(cursor);
                }
            }

            job.CalculatedEnd = cursor;
        }

        return jobs;
    }

    private DateTime NormalizeToWorkday(DateTime date)
    {

        if (date.Hour >= WorkdayEndHour)
            date = date.Date.AddDays(1).AddHours(WorkdayStartHour);

        if (date.DayOfWeek == DayOfWeek.Saturday)
            return date.Date.AddDays(2).AddHours(WorkdayStartHour);
        if (date.DayOfWeek == DayOfWeek.Sunday)
            return date.Date.AddDays(1).AddHours(WorkdayStartHour);

        if (date.Hour < WorkdayStartHour)
            return date.Date.AddHours(WorkdayStartHour);

        return date;
    }
}