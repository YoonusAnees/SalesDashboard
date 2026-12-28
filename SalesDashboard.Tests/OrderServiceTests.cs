using SalesDashboard.Models;
using SalesDashboard.Services;

namespace SalesDashboard.Tests;

public class OrderServiceTests
{
    [Fact]
    public async Task CheckoutAsync_WithValidCart_CreatesOrderDeductsStockAndClearsCart()
    {
        // Arrange
        var dbFactory = new TestDbContextFactory(Guid.NewGuid().ToString());
        await using (var db = dbFactory.CreateDbContext())
        {
            db.Products.Add(new Product
            {
                Id = 1,
                Name = "Laptop Stand",
                Category = "Accessory",
                UnitPrice = 6000m,
                StockQuantity = 5
            });
            db.CartItems.Add(new CartItem
            {
                UserId = "customer-1",
                ProductId = 1,
                Quantity = 2
            });
            await db.SaveChangesAsync();
        }

        var service = new OrderService(dbFactory);

        // Act
        var result = await service.CheckoutAsync("customer-1", "123 Galle Road, Colombo");

        // Assert
        Assert.True(result.Success);

        await using (var db = dbFactory.CreateDbContext())
        {
            var orders = db.Orders.ToList();
            Assert.Single(orders);
            Assert.Equal(12000m, orders[0].TotalAmount);
            Assert.Equal("Pending", orders[0].Status);

            var product = await db.Products.FindAsync(1);
            Assert.NotNull(product);
            Assert.Equal(3, product.StockQuantity); // 5 - 2 = 3

            Assert.Empty(db.CartItems.Where(c => c.UserId == "customer-1"));
        }
    }

    [Fact]
    public async Task CheckoutAsync_WithEmptyCart_ReturnsFailure()
    {
        // Arrange
        var dbFactory = new TestDbContextFactory(Guid.NewGuid().ToString());
        var service = new OrderService(dbFactory);

        // Act
        var result = await service.CheckoutAsync("customer-1", "123 Galle Road, Colombo");

        // Assert
        Assert.False(result.Success);
        Assert.Contains("empty", result.Error, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task UpdateOrderStatusAsync_WhenOrderExists_UpdatesStatus()
    {
        // Arrange
        var dbFactory = new TestDbContextFactory(Guid.NewGuid().ToString());
        await using (var db = dbFactory.CreateDbContext())
        {
            db.Orders.Add(new Order
            {
                Id = 5,
                UserId = "customer-1",
                ShippingAddress = "Colombo",
                TotalAmount = 5000m,
                Status = "Pending"
            });
            await db.SaveChangesAsync();
        }

        var service = new OrderService(dbFactory);

        // Act
        var result = await service.UpdateOrderStatusAsync(orderId: 5, newStatus: "Shipped");

        // Assert
        Assert.True(result.Success);

        await using (var db = dbFactory.CreateDbContext())
        {
            var updated = await db.Orders.FindAsync(5);
            Assert.NotNull(updated);
            Assert.Equal("Shipped", updated.Status);
        }
    }
}