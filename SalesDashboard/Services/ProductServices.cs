using Microsoft.EntityFrameworkCore;
using SalesDashboard.Data;
using SalesDashboard.Models;
using SalesDashboard.Services.Interfaces;

namespace SalesDashboard.Services;

public class ProductServices : IProductService
{
    private readonly IDbContextFactory<AppDbContext> _dbFactory;

    public ProductServices(IDbContextFactory<AppDbContext> dbFactory)
    {
        _dbFactory = dbFactory;
    }

    public async Task<List<Product>> GetProductsAsync()
    {
        await using var db = await _dbFactory.CreateDbContextAsync();
        return await db.Products.OrderBy(p => p.Name).ToListAsync();
    }

    public async Task AddProductAsync(Product product)
    {
        await using var db = await _dbFactory.CreateDbContextAsync();
        db.Products.Add(product);
        await db.SaveChangesAsync();
    }

    public async Task DeleteProductAsync(int id)
    {
        await using var db = await _dbFactory.CreateDbContextAsync();
        var product = await db.Products.FindAsync(id);
        if (product is not null)
        {
            db.Products.Remove(product);
            await db.SaveChangesAsync();
        }
    }
}