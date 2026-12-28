using Microsoft.EntityFrameworkCore;
using SalesDashboard.Data;
using SalesDashboard.Models;
using SalesDashboard.Services.Interfaces;

namespace SalesDashboard.Services;

public class CustomerServices : ICustomerService
{
    private readonly IDbContextFactory<AppDbContext> _dbFactory;

    public CustomerServices(IDbContextFactory<AppDbContext> dbFactory)
    {
        _dbFactory = dbFactory;
    }

    public async Task<List<Customer>> GetCustomersAsync()
    {
        await using var db = await _dbFactory.CreateDbContextAsync();
        return await db.Customers.OrderBy(c => c.FullName).ToListAsync();
    }

    public async Task AddCustomerAsync(Customer customer)
    {
        await using var db = await _dbFactory.CreateDbContextAsync();
        customer.CreatedAt = DateTime.UtcNow;
        db.Customers.Add(customer);
        await db.SaveChangesAsync();
    }

    public async Task DeleteCustomerAsync(int id)
    {
        await using var db = await _dbFactory.CreateDbContextAsync();
        var customer = await db.Customers.FindAsync(id);
        if (customer is not null)
        {
            db.Customers.Remove(customer);
            await db.SaveChangesAsync();
        }
    }
}