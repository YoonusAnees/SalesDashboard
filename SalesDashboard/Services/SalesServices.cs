using Microsoft.EntityFrameworkCore;
using SalesDashboard.Data;
using SalesDashboard.Models;

namespace SalesDashboard.Services
{
    public class SalesServices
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

        public async Task<(bool Success , String Error)> RecordSaleAsync(Sale sale)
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
            sale.SaleDate = DateTime.Now;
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
