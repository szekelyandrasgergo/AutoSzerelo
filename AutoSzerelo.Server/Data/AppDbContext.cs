using AutoSzerelo.Shared.Models;
using Microsoft.EntityFrameworkCore;

namespace AutoSzerelo.Server.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Customer> Customers { get; set; }
    public DbSet<Job> Jobs { get; set; }
}