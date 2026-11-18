using AutoSzerelo.Server.Data;
using AutoSzerelo.Server.Services;
using AutoSzerelo.Shared.Models;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace AutoSzerelo.Tests.Services;

public class JobEstimationServiceUnitTests : IDisposable
{
    private readonly SqliteConnection _connection;
    private readonly AppDbContext _context;
    private readonly JobEstimationService _service;

    public JobEstimationServiceUnitTests()
    {
        _connection = new SqliteConnection("Data source=:memory:");
        _connection.Open();

        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(_connection).Options;
        
        _context = new AppDbContext(options);
        _context.Database.EnsureCreated();
        
        _service = new JobEstimationService(_context);
    }

    [Theory]
    [InlineData(JobCategory.Karosszeria, 3.0)]
    [InlineData(JobCategory.Motor, 8.0)]
    [InlineData(JobCategory.Futomu, 6)]
    [InlineData(JobCategory.Fekberendezes, 4)]
    public async Task BaseCategory_CalculateEstimatedHours_ReturnCorrectBaseHours(JobCategory category,
        double expectedBaseHours)
    {
        var job = new Job
        {
            Category = category,
            Year = DateTime.Now.Year,
            Severity = 1,
            Status = JobStatus.FelvettMunka
        };

        var result = await _service.CalculateEstimatedHoursAsync(job);
        
        double expected = expectedBaseHours * 0.5 * 0.2 * 1.0;
        Assert.Equal(expected, result, precision: 2);
    }
    
     [Theory]
    [InlineData(1, 0.2)]
    [InlineData(2, 0.2)]
    [InlineData(3, 0.4)]
    [InlineData(4, 0.4)]
    [InlineData(5, 0.6)]
    [InlineData(7, 0.6)]
    [InlineData(8, 0.8)]
    [InlineData(9, 0.8)]
    [InlineData(10, 1.0)]
    public async Task ValidSeverity_CalculateEstimatedHours_ReturnsSeverityWeight(int severity, double expectedWeight)
    {
        var job = new Job
        {
            Category = JobCategory.Karosszeria,
            Year = DateTime.Now.Year,
            Severity = severity,
            Status = JobStatus.FelvettMunka
        };

        var result = await _service.CalculateEstimatedHoursAsync(job);
        double expectedResult = 3.0 * 0.5 * 1.0 * expectedWeight;
        Assert.Equal(expectedResult, result, precision: 2);
    }

    [Theory]
    [InlineData(0, 0.5)]
    [InlineData(5, 0.5)]
    [InlineData(6, 1.0)]
    [InlineData(10, 1.0)]
    [InlineData(11, 1.5)]
    [InlineData(20, 1.5)]
    [InlineData(21, 2.0)]
    public async Task ValidAge_CalculateEstimatedHours_ReturnsAgeWeight(int age, double expectedWeight)
    {
        var job = new Job
        {
            Category = JobCategory.Karosszeria,
            Year = DateTime.Now.Year - age,
            Severity = 1,
            Status = JobStatus.FelvettMunka
        };

        var result = await _service.CalculateEstimatedHoursAsync(job);
        double expectedResult = 3.0 * expectedWeight * 0.2 * 1.0;
        Assert.Equal(expectedResult, result, precision: 2);
    }

    [Theory]
    [InlineData(0, 1.0)]
    [InlineData(2, 1.0)]
    [InlineData(3, 1.2)]
    [InlineData(5, 1.2)]
    [InlineData(6, 1.4)]
    [InlineData(7, 1.4)]
    [InlineData(8, 2.0)]
    public async Task ValidWorkload_CalculateEstimatedHours_ReturnsWorkloadWeight(int activeJobsCount, double expectedWeight)
    {
        
        var customer = new Customer { Name = "Teszt Elek", Address = "Teszt utca 1", Email = "teszt@teszt.hu" };
        _context.Customers.Add(customer);
        await _context.SaveChangesAsync();
        
        for (int i = 0; i < activeJobsCount; i++)
        {
            _context.Jobs.Add(new Job 
            { 
                Category = JobCategory.Karosszeria, 
                Year = 2020, 
                Severity = 1, 
                Status = JobStatus.FelvettMunka,
                CustomerId = customer.Id
            });
        }
        await _context.SaveChangesAsync();

        var job = new Job
        {
            Category = JobCategory.Karosszeria,
            Year = DateTime.Now.Year,
            Severity = 1,
            Status = JobStatus.FelvettMunka
        };

        var result = await _service.CalculateEstimatedHoursAsync(job);

        double expectedResult = 3.0 * 0.5 * 0.2 * expectedWeight;
        Assert.Equal(expectedResult, result, precision: 2);
    }
    
    public void Dispose()
    {
        _context.Dispose();
        _connection.Dispose();
    }
}