using AutoSzerelo.Server.Data;
using AutoSzerelo.Shared.Models;
using Microsoft.EntityFrameworkCore;

namespace AutoSzerelo.Server.Services;

public class CustomerService : ICustomerService
{
    private readonly AppDbContext _context;
    
    public CustomerService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Customer>> GetAllCustomersAsync()
        => await _context.Customers.ToListAsync();

    public async Task<Customer?> GetCustomerByIdAsync(int id)
    => await _context.Customers.FindAsync(id);

    public async Task<Customer> CreateCustomerAsync(Customer customer)
    {
        var emailExists = await _context.Customers.AnyAsync(c => c.Email.ToLower() == customer.Email.ToLower());
        if (emailExists)
        {
            throw new ArgumentException("Ezzel az email címmel már létezik ügyfél!");
        }
        
        customer.Id = 0;
        customer.CreatedDate = DateTime.Today;
        _context.Customers.Add(customer);
        await _context.SaveChangesAsync();
        return customer;
    }

    public async Task<bool> UpdateCustomerAsync(int id, Customer customer)
    {
        if (id != customer.Id) return false;
        
        var emailExists = await _context.Customers.AnyAsync(c => c.Email.ToLower() == customer.Email.ToLower() && c.Id != id);
        if (emailExists)
        {
            throw new ArgumentException("Ezzel az email címmel már létezik ügyfél!");
        }
        
        _context.Entry(customer).State = EntityState.Modified;
        try
        {
            await _context.SaveChangesAsync();
            return true;
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!await _context.Customers.AnyAsync(c => c.Id == id)) 
                return false;
            throw;
        }
    }

    public async Task<bool> DeleteCustomerAsync(int id)
    {
        var customer = await _context.Customers.FindAsync(id);
        if (customer == null) return false;

        var hasJobs = await _context.Jobs.AnyAsync(j => j.CustomerId == id);
        if (hasJobs)
        {
            throw new InvalidOperationException("Nem törölhető az ügyfél, amíg vannak hozzá tartozó munkák! Előbb törölje a munkákat.");
        }

        _context.Customers.Remove(customer);
        await _context.SaveChangesAsync();
        return true;
    }
}