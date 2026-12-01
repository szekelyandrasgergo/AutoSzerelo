using AutoSzerelo.Server.Data;
using AutoSzerelo.Server.Services;
using AutoSzerelo.Shared.Models;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace AutoSzerelo.Tests.Services;

public class JobServiceUnitTests : IDisposable
{
    private readonly SqliteConnection _connection;
    private readonly AppDbContext _context;
    private readonly IJobService _service;
    private readonly IJobEstimationService _estimationService;
    private readonly IScheduleService _scheduleService;

    public JobServiceUnitTests()
    {
        _connection = new SqliteConnection("Data source=:memory:");
        _connection.Open();

        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(_connection).Options;
    
        _context = new AppDbContext(options);
        _context.Database.EnsureCreated();

        _estimationService = new JobEstimationService(_context);
        _scheduleService = new ScheduleService(_context, _estimationService);

        _service = new JobService(_context, _estimationService, _scheduleService); 
    }

    [Fact]
    public async Task NewJob_CreateJobAsync_PersistJob()
    {
        var customer = new Customer { Name = "Teszt Elek", Address = "Fő utca 1", Email = "teszt@teszt.hu" };
        _context.Customers.Add(customer);
        await _context.SaveChangesAsync();
        
        var job = new Job
        {
            CustomerId = customer.Id,
            Category = JobCategory.Motor,
            Year = 2015,
            Severity = 5,
            Description = "Motor hiba",
            Status = JobStatus.FelvettMunka
        };
        var result = await _service.CreateJobAsync(job);

        Assert.NotNull(result);
        Assert.True(result.Id > 0);
        var dbJob = await _context.Jobs.FindAsync(result.Id);
        Assert.NotNull(dbJob);
        Assert.Equal(JobCategory.Motor, dbJob.Category);       

    }

    [Fact]
    public async Task JobWithCompletedStatusAndEmptyLog_CreateJobAsync_ThrowsArgumentException()
    {
        var customer = new Customer { Name = "Teszt Elek", Address = "Fő utca 1", Email = "teszt@teszt.hu" };
        _context.Customers.Add(customer);
        await _context.SaveChangesAsync();
        
        var job = new Job
        {
            CustomerId = customer.Id,
            Category = JobCategory.Motor,
            Year = 2015,
            Severity = 5,
            Description = "Motor hiba",
            Status = JobStatus.Befejezett,
            RepairLog = null
        };
        
        await Assert.ThrowsAsync<ArgumentException>(() => _service.CreateJobAsync(job));
    }

    [Fact]
    public async Task JobWithCompletedStatusAndFilledLog_CreateJobAsync_PersistJob()
    {
        var customer = new Customer { Name = "Teszt Elek", Address = "Fő utca 1", Email = "tesz@teszt.hu" };
        _context.Customers.Add(customer);
        await _context.SaveChangesAsync();

        var job = new Job
        {
            CustomerId = customer.Id,
            Category = JobCategory.Motor,
            Year = 2015,
            Severity = 5,
            Description = "Motor hiba",
            Status = JobStatus.Befejezett,
            RepairLog = "Kicseréltük a gyújtógyertyákat."
        };
        
        var result = await _service.CreateJobAsync(job);
        
        Assert.NotNull(result);
        Assert.True(result.Id > 0);
        var dbJob = await _context.Jobs.FindAsync(result.Id);
        Assert.NotNull(dbJob);
        Assert.Equal("Kicseréltük a gyújtógyertyákat.", dbJob.RepairLog);
    }

    [Fact]
    public async Task NonExistentJob_DeleteJobAsync_ReturnFalse()
    {
        var result = await _service.DeleteJobAsync(10);
        
        Assert.False(result);
    }

    [Fact]
    public async Task ExistentJob_DeleteJobAsync_ReturnTrueAndRemovesJob()
    {
        var customer = new Customer { Name = "Teszt Elek", Address = "Fő utca 1", Email = "teszt@teszt.hu" };
        _context.Customers.Add(customer);
        await _context.SaveChangesAsync();
        
        var job = new Job
        {
            CustomerId = customer.Id,
            Category = JobCategory.Motor,
            Year = 2015,
            Severity = 5,
            Description = "Motor hiba",
            Status = JobStatus.FelvettMunka
        };
        _context.Jobs.Add(job);
        await _context.SaveChangesAsync();
        
        var result = await _service.DeleteJobAsync(job.Id);
        
        Assert.True(result);
        var deletedJob = await _context.Jobs.FindAsync(job.Id);
        Assert.Null(deletedJob);
    }

    [Fact]
    public async Task JobStatusBackwardTransition_UpdateJobAsync_ThrowsArgumentException()
    {
        var customer = new Customer { Name = "Teszt Elek", Address = "Fő utca 1", Email = "teszt@teszt.hu" };
        _context.Customers.Add(customer);
        await _context.SaveChangesAsync();
        
        var job = new Job
        {
            CustomerId = customer.Id,
            Category = JobCategory.Motor,
            Year = 2015,
            Severity = 5,
            Description = "Motor hiba",
            Status = JobStatus.ElvegzesAlatt
        };
        
        _context.Jobs.Add(job);
        await _context.SaveChangesAsync();
        
        var updatedJob = new Job
        {
            Id = job.Id,
            CustomerId = customer.Id,
            Category = JobCategory.Motor,
            Year = 2015,
            Severity = 5,
            Description = "Motor hiba",
            Status = JobStatus.FelvettMunka
        };
        
        await Assert.ThrowsAsync<ArgumentException>(() => _service.UpdateJobAsync(job.Id, updatedJob));
    }

     [Fact]
    public async Task JobsInDatabase_GetAllJobsAsync_ReturnsAllJobsWithCustomerData()
    {
        var customer = new Customer { Name = "Teszt Elek", Address = "Fő utca 1", Email = "teszt@teszt.hu" };
        _context.Customers.Add(customer);
        await _context.SaveChangesAsync();

        _context.Jobs.AddRange(
            new Job { CustomerId = customer.Id, Category = JobCategory.Motor, Year = 2015, Severity = 5, Description = "Hiba 1", Status = JobStatus.FelvettMunka },
            new Job { CustomerId = customer.Id, Category = JobCategory.Futomu, Year = 2018, Severity = 3, Description = "Hiba 2", Status = JobStatus.ElvegzesAlatt }
        );
        await _context.SaveChangesAsync();
        _context.ChangeTracker.Clear();

        var result = await _service.GetAllJobsAsync();

        Assert.Equal(2, result.Count());
        Assert.All(result, job => Assert.NotNull(job.Customer));
    }

    [Fact]
    public async Task ExistingJob_GetJobAsync_ReturnsJobWithCustomerData()
    {
        var customer = new Customer { Name = "Teszt Elek", Address = "Fő utca 1", Email = "teszt@teszt.hu" };
        _context.Customers.Add(customer);
        await _context.SaveChangesAsync();

        var job = new Job { CustomerId = customer.Id, Category = JobCategory.Motor, Year = 2015, Severity = 5, Description = "Hiba", Status = JobStatus.FelvettMunka };
        _context.Jobs.Add(job);
        await _context.SaveChangesAsync();
        _context.ChangeTracker.Clear();
        
        var result = await _service.GetJobAsync(job.Id);

        Assert.NotNull(result);
        Assert.Equal(job.Id, result.Id);
        Assert.NotNull(result.Customer);
        Assert.Equal(customer.Id, result.Customer.Id);
    }

    [Fact]
    public async Task NonExistingJob_GetJobAsync_ReturnsNull()
    {
        var result = await _service.GetJobAsync(999);
        
        Assert.Null(result);
    }
    
    [Fact]
    public async Task JobStatusForwardTranstion_UpdateJobAsync_UpdatesJobAndReturnsTrue()
    {
        var customer = new Customer { Name = "Teszt Elek", Address = "Fő utca 1", Email = "teszt@teszt.hu" };
        _context.Customers.Add(customer);
        await _context.SaveChangesAsync();
        
        var job = new Job
        {
            CustomerId = customer.Id,
            Category = JobCategory.Motor,
            Year = 2015,
            Severity = 5,
            Description = "Motor hiba",
            Status = JobStatus.ElvegzesAlatt
        };
        
        _context.Jobs.Add(job);
        await _context.SaveChangesAsync();
        
        var updatedJob = new Job
        {
            Id = job.Id,
            CustomerId = customer.Id,
            Category = JobCategory.Motor,
            Year = 2015,
            Severity = 5,
            Description = "Motor hiba",
            Status = JobStatus.Befejezett,
            RepairLog = "A javítás sikeresen befejeződött."
        };
        
        var result = await _service.UpdateJobAsync(job.Id, updatedJob);
        
        Assert.True(result);
        
        _context.ChangeTracker.Clear();
        var dbJob = await _context.Jobs.FindAsync(job.Id);
        Assert.NotNull(dbJob);
        Assert.Equal(JobStatus.Befejezett, dbJob.Status);
        Assert.Equal("A javítás sikeresen befejeződött.", dbJob.RepairLog);
        
        
    }
    
    [Fact]
public async Task NonExistingJob_UpdateJobAsync_ReturnsFalse()
{
    var job = new Job { Id = 999, CustomerId = 1, Category = JobCategory.Motor, Year = 2015,
        Severity = 5, Description = "x", Status = JobStatus.FelvettMunka };

    var result = await _service.UpdateJobAsync(999, job);

    Assert.False(result);
}

[Fact]
public async Task CompletedStatusAndEmptyLog_UpdateJobAsync_ThrowsArgumentException()
{
    var customer = new Customer { Name = "Teszt Elek", Address = "Fő utca 1", Email = "teszt@teszt.hu" };
    _context.Customers.Add(customer);
    await _context.SaveChangesAsync();

    var job = new Job { CustomerId = customer.Id, Category = JobCategory.Motor, Year = 2015,
        Severity = 5, Description = "Motor hiba", Status = JobStatus.ElvegzesAlatt };
    _context.Jobs.Add(job);
    await _context.SaveChangesAsync();

    var updated = new Job { Id = job.Id, CustomerId = customer.Id, Category = JobCategory.Motor, Year = 2015,
        Severity = 5, Description = "Motor hiba", Status = JobStatus.Befejezett, RepairLog = null };

    await Assert.ThrowsAsync<ArgumentException>(() => _service.UpdateJobAsync(job.Id, updated));
}

[Fact]
public async Task TwoJobsOnSameDay_CreateJobAsync_ShiftsStartDateOfSecondJob()
{
    var customer = new Customer { Name = "Teszt Elek", Address = "Fő utca 1", Email = "teszt@teszt.hu" };
    _context.Customers.Add(customer);
    await _context.SaveChangesAsync();

    var day = new DateTime(2026, 11, 30);
    var first = await _service.CreateJobAsync(new Job { CustomerId = customer.Id, Category = JobCategory.Motor,
        Year = 2015, Severity = 5, Description = "A", Status = JobStatus.FelvettMunka, StartDate = day });
    var second = await _service.CreateJobAsync(new Job { CustomerId = customer.Id, Category = JobCategory.Motor,
        Year = 2015, Severity = 5, Description = "B", Status = JobStatus.FelvettMunka, StartDate = day });

    _context.ChangeTracker.Clear();
    var dbSecond = await _context.Jobs.FindAsync(second.Id);
    Assert.True(dbSecond!.StartDate > day.AddHours(8));
}
    
    public void Dispose()
    {
        _context.Dispose();
        _connection.Dispose();
    }
}