using SalesDashboard.Models;

namespace SalesDashboard.Services
{
    public interface ICustomerService
    {
        Task<List<Customer>> GetCustomersAsync();
        Task AddCustomerAsync(Customer customer);
        Task DeleteCustomerAsync(int id);
    }
}
