using AutoSzerelo.Server.Data;
using AutoSzerelo.Server.Services;
using AutoSzerelo.Shared.Models;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using NSubstitute;

namespace AutoSzerelo.Tests.Services;

public class ScheduleServiceUnitTests : IDisposable
{
    private static readonly DateTime Monday = new(2026, 11, 30);

    private readonly SqliteConnection _connection;
    private readonly AppDbContext _context;
    private readonly IJobEstimationService _estimation;
    private readonly ScheduleService _service;
    private readonly Dictionary<int, double> _hours = new();
    private int _customerId;

    public ScheduleServiceUnitTests()
    {
        _connection = new SqliteConnection("Data source=:memory:");
        _connection.Open();

        var options = new DbContextOptionsBuilder<AppDbContext>().UseSqlite(_connection).Options;
        _context = new AppDbContext(options);
        _context.Database.EnsureCreated();

        var customer = new Customer { Name = "Teszt Elek", Address = "Fő utca 1", Email = "teszt@teszt.hu" };
        _context.Customers.Add(customer);
        _context.SaveChanges();
        _customerId = customer.Id;

        _estimation = Substitute.For<IJobEstimationService>();
        _estimation.CalculateEstimatedHoursAsync(Arg.Any<Job>())
            .Returns(ci => Task.FromResult(_hours[ci.Arg<Job>().Id]));

        _service = new ScheduleService(_context, _estimation);
    }

    private async Task<Job> AddJobAsync(DateTime startDate, double hours)
    {
        var job = new Job
        {
            CustomerId = _customerId,
            Category = JobCategory.Motor,
            Year = 2015,
            Severity = 5,
            Description = "Teszt",
            Status = JobStatus.FelvettMunka,
            StartDate = startDate
        };
        _context.Jobs.Add(job);
        await _context.SaveChangesAsync();
        _hours[job.Id] = hours;
        return job;
    }

    [Fact]
    public async Task NoJobs_GetScheduledJobsAsync_ReturnsEmptyList()
    {
        var result = await _service.GetScheduledJobsAsync(Monday, Monday.AddDays(6));

        Assert.Empty(result);
    }

    [Fact]
    public async Task ShortJob_GetScheduledJobsAsync_EndsSameDay()
    {
        await AddJobAsync(Monday, 4);

        var job = Assert.Single(await _service.GetScheduledJobsAsync(Monday, Monday.AddDays(6)));

        Assert.Equal(Monday.AddHours(8), job.CalculatedStart);
        Assert.Equal(Monday.AddHours(12), job.CalculatedEnd);
    }

    [Fact]
    public async Task SixteenHourJob_GetScheduledJobsAsync_EndsNextDayAt16()
    {
        await AddJobAsync(Monday, 16);

        var job = Assert.Single(await _service.GetScheduledJobsAsync(Monday, Monday.AddDays(6)));

        Assert.Equal(Monday.AddHours(8), job.CalculatedStart);
        Assert.Equal(Monday.AddDays(1).AddHours(16), job.CalculatedEnd);
    }

    [Fact]
    public async Task JobSpanningWeekend_GetScheduledJobsAsync_SkipsWeekend()
    {
        var friday = Monday.AddDays(4);
        await AddJobAsync(friday, 12);

        var job = Assert.Single(await _service.GetScheduledJobsAsync(friday, friday.AddDays(7)));

        Assert.Equal(Monday.AddDays(7).AddHours(12), job.CalculatedEnd);
    }

    [Theory]
    [InlineData(5)]
    [InlineData(6)]
    public async Task WeekendStartDate_GetScheduledJobsAsync_StartsOnMonday(int dayOffset)
    {
        await AddJobAsync(Monday.AddDays(dayOffset), 2);

        var job = Assert.Single(await _service.GetScheduledJobsAsync(Monday, Monday.AddDays(14)));

        Assert.Equal(Monday.AddDays(7).AddHours(8), job.CalculatedStart);
    }

    [Fact]
    public async Task TwoJobsSameDay_GetScheduledJobsAsync_QueuesThemInIdOrder()
    {
        var first = await AddJobAsync(Monday, 3);
        var second = await AddJobAsync(Monday, 2);

        var result = await _service.GetScheduledJobsAsync(Monday, Monday.AddDays(6));

        var a = result.Single(j => j.Id == first.Id);
        var b = result.Single(j => j.Id == second.Id);
        Assert.Equal(Monday.AddHours(11), a.CalculatedEnd);
        Assert.Equal(Monday.AddHours(11), b.CalculatedStart);
        Assert.Equal(Monday.AddHours(13), b.CalculatedEnd);
    }

    [Fact]
    public async Task JobEndingAtClosingTime_GetScheduledJobsAsync_NextJobStartsNextMorning()
    {
        await AddJobAsync(Monday, 8);
        var second = await AddJobAsync(Monday, 2);

        var result = await _service.GetScheduledJobsAsync(Monday, Monday.AddDays(6));

        var b = result.Single(j => j.Id == second.Id);
        Assert.Equal(Monday.AddDays(1).AddHours(8), b.CalculatedStart);
        Assert.Equal(Monday.AddDays(1).AddHours(10), b.CalculatedEnd);
    }

    [Fact]
    public async Task LaterStartDate_GetScheduledJobsAsync_DoesNotStartBeforeRequestedDay()
    {
        await AddJobAsync(Monday, 1);
        var second = await AddJobAsync(Monday.AddDays(2), 1);

        var result = await _service.GetScheduledJobsAsync(Monday, Monday.AddDays(6));

        var b = result.Single(j => j.Id == second.Id);
        Assert.Equal(Monday.AddDays(2).AddHours(8), b.CalculatedStart);
    }

    [Fact]
    public async Task JobsInDifferentWeeks_GetScheduledJobsAsync_FiltersByRange()
    {
        await AddJobAsync(Monday, 2);
        var nextWeek = await AddJobAsync(Monday.AddDays(7), 2);

        var result = await _service.GetScheduledJobsAsync(Monday.AddDays(7), Monday.AddDays(13));

        Assert.Equal(nextWeek.Id, Assert.Single(result).Id);
    }

    [Fact]
    public async Task OverlappingJobs_RescheduleAndSaveAsync_PersistsCalculatedStartDate()
    {
        var first = await AddJobAsync(Monday, 3);
        var second = await AddJobAsync(Monday, 2);

        await _service.RescheduleAndSaveAsync();

        _context.ChangeTracker.Clear();
        var dbSecond = await _context.Jobs.FindAsync(second.Id);
        Assert.Equal(Monday.AddHours(11), dbSecond!.StartDate);
        var dbFirst = await _context.Jobs.FindAsync(first.Id);
        Assert.Equal(Monday.AddHours(8), dbFirst!.StartDate);
    }
    
    [Fact]
    public async Task JobEndingFridayAtClosing_GetScheduledJobsAsync_NextJobStartsMonday()
    {
        var friday = Monday.AddDays(4);
        await AddJobAsync(friday, 8);
        var second = await AddJobAsync(friday, 2);

        var result = await _service.GetScheduledJobsAsync(friday, friday.AddDays(7));

        var b = result.Single(j => j.Id == second.Id);
        Assert.Equal(Monday.AddDays(7).AddHours(8), b.CalculatedStart);
        Assert.Equal(Monday.AddDays(7).AddHours(10), b.CalculatedEnd);
    }
    
    [Fact]
    public async Task FractionalHours_GetScheduledJobsAsync_RoundsNextStartDownToFiveMinutes()
    {
        await AddJobAsync(Monday, 5.4);                  // 8:00 + 5,4 óra = 13:24
        var second = await AddJobAsync(Monday, 1);

        var result = await _service.GetScheduledJobsAsync(Monday, Monday.AddDays(6));

        var b = result.Single(j => j.Id == second.Id);
        Assert.Equal(Monday.AddHours(13).AddMinutes(20), b.CalculatedStart);
        Assert.Equal(Monday.AddHours(14).AddMinutes(20), b.CalculatedEnd);
    }
    
    [Fact]
    public async Task JobSpillingIntoNextWeek_GetScheduledJobsAsync_IsIncludedInNextWeekRange()
    {
        var friday = Monday.AddDays(4);
        var job = await AddJobAsync(friday, 12);   // hétfő 12:00-ig tart

        var result = await _service.GetScheduledJobsAsync(Monday.AddDays(7), Monday.AddDays(11));

        Assert.Equal(job.Id, Assert.Single(result).Id);
    }

    public void Dispose()
    {
        _context.Dispose();
        _connection.Dispose();
    }
}