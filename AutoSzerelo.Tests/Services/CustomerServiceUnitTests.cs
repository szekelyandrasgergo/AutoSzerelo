using AutoSzerelo.Server.Data;
using AutoSzerelo.Server.Services;
using AutoSzerelo.Shared.Models;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace AutoSzerelo.Tests.Services;

public class CustomerServiceUnitTests : IDisposable
{
    private readonly SqliteConnection _connection;
    private readonly AppDbContext _context;
    private readonly CustomerService _service;

    public CustomerServiceUnitTests()
    {
        _connection = new SqliteConnection("Data source=:memory:");
        _connection.Open();

        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(_connection).Options;
        
        _context = new AppDbContext(options);
        _context.Database.EnsureCreated();
        
        _service = new CustomerService(_context);
    }

    [Fact]
    public async Task NewCustomer_CreateCustomerAsync_PersistCustomer()
    {
        var customer = new Customer
        {
            Name = "Kiss Pista",
            Address = "Kossuth Tér 1",
            Email = "kisspista@teszt.hu"
        };
        
        var result =  await _service.CreateCustomerAsync(customer);
        
        Assert.NotNull(result);
        Assert.True(result.Id > 0);
        
        var dbcustomer = await  _context.Customers.FindAsync(result.Id);
        Assert.NotNull(dbcustomer);
        Assert.Equal("Kiss Pista", dbcustomer.Name);
        Assert.Equal("Kossuth Tér 1",  dbcustomer.Address);
        Assert.Equal("kisspista@teszt.hu", dbcustomer.Email);
    }
    
    [Fact]
    public async Task CustomersInDatabase_GetAllCustomersAsync_ReturnsAllCustomers()
    {

        _context.Customers.AddRange(
            new Customer { Name = "Első Ügyfél", Address = "Cím 1", Email = "elso@teszt.hu" },
            new Customer { Name = "Második Ügyfél", Address = "Cím 2", Email = "masodik@teszt.hu" }
        );
        await _context.SaveChangesAsync();
        
        var result = await _service.GetAllCustomersAsync();
        
        Assert.Equal(2, result.Count());
    }

    [Fact]
    public async Task ExistingCustomer_GetCustomerByIdAsync_ReturnsCustomer()
    {
        var customer = new Customer { Name = "Létező Ügyfél", Address = "Cím 3", Email = "letezo@teszt.hu" };
        _context.Customers.Add(customer);
        await _context.SaveChangesAsync();
        
        var result = await _service.GetCustomerByIdAsync(customer.Id);

        Assert.NotNull(result);
        Assert.Equal("Létező Ügyfél", result.Name);
    }
    
    [Fact]
    public async Task NonExistingCustomer_GetCustomerByIdAsync_ReturnsNull()
    {
        var result = await _service.GetCustomerByIdAsync(999);
        
        Assert.Null(result);
    }
    
    [Fact]
    public async Task ExistingCustomer_UpdateCustomerAsync_ReturnsTrueAndUpdatesData()
    {
        var customer = new Customer { Name = "Régi Név", Address = "Régi Cím", Email = "regi@teszt.hu" };
        _context.Customers.Add(customer);
        await _context.SaveChangesAsync();
        _context.ChangeTracker.Clear();

        var updatedCustomer = new Customer
        {
            Id = customer.Id,
            Name = "Új Név",
            Address = "Új Cím",
            Email = "uj@teszt.hu"
        };

        var result = await _service.UpdateCustomerAsync(customer.Id, updatedCustomer);
        
        Assert.True(result);
        
        var dbCustomer = await _context.Customers.FindAsync(customer.Id);
        Assert.NotNull(dbCustomer);
        Assert.Equal("Új Név", dbCustomer.Name);
        Assert.Equal("uj@teszt.hu", dbCustomer.Email);
    }
    
    [Fact]
    public async Task NonExistingCustomer_UpdateCustomerAsync_ReturnsFalse()
    {
        var updatedCustomer = new Customer { Id = 999, Name = "Valaki", Address = "Valahol", Email = "valaki@teszt.hu" };
        
        var result = await _service.UpdateCustomerAsync(999, updatedCustomer);

        Assert.False(result);
    }

    [Fact]
    public async Task ExistingCustomer_DeleteCustomerAsync_ReturnsTrueAndRemovesCustomer()
    {
        var customer = new Customer { Name = "Törlendő Ügyfél", Address = "Cím 4", Email = "torlendo@teszt.hu" };
        _context.Customers.Add(customer);
        await _context.SaveChangesAsync();

        var result = await _service.DeleteCustomerAsync(customer.Id);

        Assert.True(result);
        var deletedCustomer = await _context.Customers.FindAsync(customer.Id);
        Assert.Null(deletedCustomer);
    }
    
    [Fact]
    public async Task NonExistingCustomer_DeleteCustomerAsync_ReturnsFalse()
    {
        var result = await _service.DeleteCustomerAsync(999);
        
        Assert.False(result);
    }

    public void Dispose()
    {
        _context.Dispose();
        _connection.Dispose();
    }
}