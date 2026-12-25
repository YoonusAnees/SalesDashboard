using SalesDashboard.Models;

namespace SalesDashboard.Services
{
    public interface IProductService
    {
        Task<List<Product>> GetProductsAsync();
        Task AddProductAsync(Product product);
        Task DeleteProductAsync(int id);
    }
}
