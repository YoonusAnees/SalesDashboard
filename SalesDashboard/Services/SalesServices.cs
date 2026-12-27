using Microsoft.EntityFrameworkCore;
using SalesDashboard.Data;
using SalesDashboard.Models;
using SalesDashboard.Services.Interfaces;

namespace SalesDashboard.Services
{
    public class SalesServices : ISalesService
    {
        private readonly AppDbContext _db;
        public SalesServices (AppDbContext db)
        {
            _db = db;
        }

        public async Task<List<Sale>> GetSalesAsync() => await _db.Sales.Include(s => s.Customer)
            .Include(s => s.Product)
            .OrderByDescending(s => s.SaleDate)
            .ToListAsync();

        public async Task<SalesDashboardSummary> GetDashboardSummaryAsync()
        {
            var completedRevenue = await _db.Sales
                .Where(s => s.IsCompleted)
                .SumAsync(s => (decimal?)s.TotalAmount) ?? 0m;
            var totalSalesCount = await _db.Sales.CountAsync();

            return new SalesDashboardSummary(completedRevenue, totalSalesCount);
        }

        public async Task<(bool Success, string Error)> RecordSaleAsync(Sale sale)
        {
            var product = await _db.Products.FindAsync(sale.ProductId);
            if (product is null)
            {
                return (false, "Selected Product was not found");
            }

            if (product.StockQuantity < sale.Quantity)
            {
                return (false, $"Not Enough Stock.Only {product.StockQuantity} left");
            }

            sale.TotalAmount = product.UnitPrice * sale.Quantity;
            sale.SaleDate = DateTime.UtcNow;
            product.StockQuantity -= sale.Quantity;

            _db.Sales.Add(sale);
            await _db.SaveChangesAsync();
            return (true, string.Empty);

           
        }

        public async Task DeleteSaleAsync(int id)
        {
            var sale = await _db.Sales.FindAsync(id);
            if(sale is not null)
            {
                var product = await _db.Products.FindAsync(sale.ProductId);
                if(product is not null)
                {
                    product.StockQuantity += sale.Quantity;
                }

                _db.Sales.Remove(sale);
                await _db.SaveChangesAsync();
            }
        }

       
    }
}
