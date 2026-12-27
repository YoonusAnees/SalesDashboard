using Microsoft.EntityFrameworkCore;
using SalesDashboard.Data;
using SalesDashboard.Models;
using SalesDashboard.Services.Interfaces;

namespace SalesDashboard.Services
{
    public class CustomerServices : ICustomerService
    {
        private readonly AppDbContext _db;

        public CustomerServices(AppDbContext db)
        {
            _db = db;
        }

        public async Task<List<Customer>> GetCustomersAsync() => await _db.Customers.OrderBy(c => c.FullName).ToListAsync();

        public async Task AddCustomerAsync (Customer customer)
        {
            customer.CreatedAt = DateTime.UtcNow;
            _db.Customers.Add(customer);
            await _db.SaveChangesAsync();
        }

        public async Task DeleteCustomerAsync(int Id)
        {
            var customer = await _db.Customers.FindAsync(Id);
            if(customer is not null)
            {
                _db.Customers.Remove(customer);
                await _db.SaveChangesAsync();
            }
        }
    }
}
