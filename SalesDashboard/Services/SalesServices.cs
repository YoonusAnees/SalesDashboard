using Microsoft.EntityFrameworkCore;
using SalesDashboard.Data;
using SalesDashboard.Models;
using SalesDashboard.Services.Interfaces;
using static SalesDashboard.DTO.PosDtos;

namespace SalesDashboard.Services;

public class SalesServices : ISalesService
{
    private readonly IDbContextFactory<AppDbContext> _dbFactory;

    public SalesServices(IDbContextFactory<AppDbContext> dbFactory)
    {
        _dbFactory = dbFactory;
    }

    public async Task<List<Sale>> GetSalesAsync()
    {
        await using var db = await _dbFactory.CreateDbContextAsync();
        return await db.Sales
            .Include(s => s.Customer)
            .Include(s => s.Product)
            .OrderByDescending(s => s.SaleDate)
            .ToListAsync();
    }

    public async Task<DashboardSummeryDto> GetDashboardSummaryAsync()
    {
        await using var db = await _dbFactory.CreateDbContextAsync();

        // POS Sales Revenue (completed sales)
        var posSalesRevenue = await db.Sales
            .Where(s => s.IsCompleted)
            .SumAsync(s => s.TotalAmount);

        // E-Commerce Orders Revenue (all paid/completed orders)
        var orderRevenue = await db.Orders
            .Where(o => o.Status == "Paid" || o.Status == "Shipped" || o.Status == "Delivered")
            .SumAsync(o => o.TotalAmount);

        var totalRevenue = posSalesRevenue + orderRevenue;

        // Total Sales Count = POS Sales + E-Commerce Orders
        var posSalesCount = await db.Sales.CountAsync();
        var ordersCount = await db.Orders.CountAsync();
        var totalSales = posSalesCount + ordersCount;

        // Pending Sales = Pending POS Sales + Pending Orders
        var pendingSales = await db.Sales.CountAsync(s => !s.IsCompleted);
        var pendingOrders = await db.Orders.CountAsync(o => o.Status == "Pending");
        var totalPending = pendingSales + pendingOrders;

        // Registered Customers
        var totalCustomers = await db.Customers.CountAsync();

        return new DashboardSummeryDto(totalRevenue, totalSales, totalPending, totalCustomers);
    }

    public async Task<SaleResultDto> RecordSaleAsync(Sale sale)
    {
        await using var db = await _dbFactory.CreateDbContextAsync();
        var product = await db.Products.FindAsync(sale.ProductId);
        if (product is null)
            return new SaleResultDto(false, $"Product not found. Received ProductId={sale.ProductId}");

        if (product.StockQuantity < sale.Quantity)
            return new SaleResultDto(false, $"Not enough stock. Only {product.StockQuantity} left.");

        sale.TotalAmount = product.UnitPrice * sale.Quantity;
        sale.SaleDate = DateTime.UtcNow;
        product.StockQuantity -= sale.Quantity;

        db.Sales.Add(sale);
        await db.SaveChangesAsync();
        return new SaleResultDto(true, string.Empty);
    }

    public async Task DeleteSaleAsync(int id)
    {
        await using var db = await _dbFactory.CreateDbContextAsync();
        var sale = await db.Sales.FindAsync(id);
        if (sale is not null)
        {
            var product = await db.Products.FindAsync(sale.ProductId);
            if (product is not null)
            {
                product.StockQuantity += sale.Quantity;
            }

            db.Sales.Remove(sale);
            await db.SaveChangesAsync();
        }
    }
}