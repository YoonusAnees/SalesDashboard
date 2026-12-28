using SalesDashboard.Models;
using SalesDashboard.Services;

namespace SalesDashboard.Tests;

public class CartServiceTests
{
    [Fact]
    public async Task AddToCartAsync_WithValidStock_AddsItemAndIncreasesCount()
    {
        // Arrange
        var dbFactory = new TestDbContextFactory(Guid.NewGuid().ToString());
        await using (var db = dbFactory.CreateDbContext())
        {
            db.Products.Add(new Product
            {
                Id = 1,
                Name = "Wireless Mouse",
                Category = "Accessory",
                UnitPrice = 3500m,
                StockQuantity = 10
            });
            await db.SaveChangesAsync();
        }

        var service = new CartService(dbFactory);

        // Act
        var result = await service.AddToCartAsync("user-1", productId: 1, quantity: 2);
        var count = await service.GetCartCountAsync("user-1");

        // Assert
        Assert.True(result.Success);
        Assert.Equal(2, count);
    }

    [Fact]
    public async Task AddToCartAsync_WhenQuantityExceedsStock_ReturnsFailure()
    {
        // Arrange
        var dbFactory = new TestDbContextFactory(Guid.NewGuid().ToString());
        await using (var db = dbFactory.CreateDbContext())
        {
            db.Products.Add(new Product
            {
                Id = 1,
                Name = "Mechanical Keyboard",
                Category = "Accessory",
                UnitPrice = 15000m,
                StockQuantity = 2
            });
            await db.SaveChangesAsync();
        }

        var service = new CartService(dbFactory);

        // Act
        var result = await service.AddToCartAsync("user-1", productId: 1, quantity: 5);

        // Assert
        Assert.False(result.Success);
        Assert.Contains("Only 2 left", result.Error, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task UpdateQuantityAsync_WhenSetToZero_RemovesItemFromCart()
    {
        // Arrange
        var dbFactory = new TestDbContextFactory(Guid.NewGuid().ToString());
        await using (var db = dbFactory.CreateDbContext())
        {
            db.Products.Add(new Product { Id = 1, Name = "USB Hub", UnitPrice = 2000m, StockQuantity = 5 });
            db.CartItems.Add(new CartItem { Id = 10, UserId = "user-1", ProductId = 1, Quantity = 2 });
            await db.SaveChangesAsync();
        }

        var service = new CartService(dbFactory);

        // Act
        await service.UpdateQuantityAsync("user-1", cartItemId: 10, newQuantity: 0);
        var items = await service.GetCartItemsAsync("user-1");

        // Assert
        Assert.Empty(items);
    }

    [Fact]
    public async Task RemoveItemAsync_DifferentUser_DoesNotDeleteItem()
    {
        // Arrange
        var dbFactory = new TestDbContextFactory(Guid.NewGuid().ToString());
        await using (var db = dbFactory.CreateDbContext())
        {
            db.Products.Add(new Product { Id = 1, Name = "SSD 512GB", UnitPrice = 18000m, StockQuantity = 5 });
            db.CartItems.Add(new CartItem { Id = 20, UserId = "owner-user", ProductId = 1, Quantity = 1 });
            await db.SaveChangesAsync();
        }

        var service = new CartService(dbFactory);

        // Act: another user tries to delete owner-user's cart item
        await service.RemoveItemAsync("other-user", cartItemId: 20);
        var ownerItems = await service.GetCartItemsAsync("owner-user");

        // Assert
        Assert.Single(ownerItems);
    }
}