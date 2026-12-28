using Microsoft.EntityFrameworkCore;
using SalesDashboard.Data;
using SalesDashboard.Models;
using SalesDashboard.Services.Interfaces;
using static SalesDashboard.DTO.PosDtos;

namespace SalesDashboard.Services;

public class OrderService : IOrderService
{
    private readonly IDbContextFactory<AppDbContext> _dbFactory;

    public OrderService(IDbContextFactory<AppDbContext> dbFactory)
    {
        _dbFactory = dbFactory;
    }

    public async Task<SaleResultDto> CheckoutAsync(string userId, string shippingAddress)
    {
        await using var db = await _dbFactory.CreateDbContextAsync();
        var strategy = db.Database.CreateExecutionStrategy();

        return await strategy.ExecuteAsync(async () =>
        {
            await using var transaction = await db.Database.BeginTransactionAsync();

            try
            {
                var cartItems = await db.CartItems
                    .Include(c => c.Product)
                    .Where(c => c.UserId == userId)
                    .ToListAsync();

                if (cartItems.Count == 0)
                    return new SaleResultDto(false, "Your cart is empty.");

                var order = new Order
                {
                    UserId = userId,
                    ShippingAddress = shippingAddress,
                    OrderDate = DateTime.UtcNow,
                    Status = "Pending",
                    TotalAmount = 0m
                };

                foreach (var item in cartItems)
                {
                    if (item.Product is null)
                        return new SaleResultDto(false, "One of the products in your cart no longer exists.");

                    if (item.Product.StockQuantity < item.Quantity)
                        return new SaleResultDto(false, $"Not enough stock for {item.Product.Name}. Only {item.Product.StockQuantity} left.");

                    item.Product.StockQuantity -= item.Quantity;

                    var lineTotal = item.Product.UnitPrice * item.Quantity;
                    order.TotalAmount += lineTotal;

                    order.Items.Add(new OrderItem
                    {
                        ProductId = item.ProductId,
                        Quantity = item.Quantity,
                        UnitPrice = item.Product.UnitPrice
                    });
                }

                db.Orders.Add(order);
                db.CartItems.RemoveRange(cartItems);

                await db.SaveChangesAsync();
                await transaction.CommitAsync();

                return new SaleResultDto(true, string.Empty);
            }
            catch (DbUpdateConcurrencyException)
            {
                await transaction.RollbackAsync();
                return new SaleResultDto(false, "Stock just updated by another order. Please review your cart and try again.");
            }
            catch (Exception)
            {
                await transaction.RollbackAsync();
                throw;
            }
        });
    }

    public async Task<List<Order>> GetUserOrdersAsync(string userId)
    {
        await using var db = await _dbFactory.CreateDbContextAsync();
        return await db.Orders
            .Include(o => o.Items)
                .ThenInclude(i => i.Product)
            .Where(o => o.UserId == userId)
            .OrderByDescending(o => o.OrderDate)
            .ToListAsync();
    }

    public async Task<List<Order>> GetAllOrdersAsync()
    {
        await using var db = await _dbFactory.CreateDbContextAsync();
        return await db.Orders
            .Include(o => o.User)
            .Include(o => o.Items)
                .ThenInclude(i => i.Product)
            .OrderByDescending(o => o.OrderDate)
            .ToListAsync();
    }

    public async Task<SaleResultDto> UpdateOrderStatusAsync(int orderId, string newStatus)
    {
        await using var db = await _dbFactory.CreateDbContextAsync();
        var order = await db.Orders.FindAsync(orderId);
        if (order is null)
            return new SaleResultDto(false, "Order not found.");

        order.Status = newStatus;
        await db.SaveChangesAsync();
        return new SaleResultDto(true, string.Empty);
    }
}