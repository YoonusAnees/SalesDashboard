using Microsoft.EntityFrameworkCore;
using SalesDashboard.Data;
using SalesDashboard.Models;
using SalesDashboard.Services.Interfaces;

namespace SalesDashboard.Services
{
    public class ProductServices : IProductService
    {
        private readonly AppDbContext _db;

        public ProductServices(AppDbContext db)
        {
            _db = db;
        }

        public async Task<List<Product>> GetProductsAsync()
        {
            return  await _db.Products.OrderBy(p => p.Name).ToListAsync();
           
        }

        public async Task AddProductAsync(Product product)
        {
            _db.Products.Add(product);
            await _db.SaveChangesAsync();
        }

        public async Task DeleteProductAsync(int id)
        {
            var product = await _db.Products.FindAsync(id);
            if (product is not null)
            {
                _db.Products.Remove(product);
                await _db.SaveChangesAsync();
            }
        }


    }
}
