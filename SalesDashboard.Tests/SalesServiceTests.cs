using SalesDashboard.Models;
using SalesDashboard.Services;

namespace SalesDashboard.Tests;

public class SalesServiceTests
{
    [Fact]
    public async Task RecordSaleAsync_WithEnoughStock_SucceedsAndReducesStock()
    {
        // Arrange
        var dbFactory = new TestDbContextFactory(Guid.NewGuid().ToString());
        await using (var db = dbFactory.CreateDbContext())
        {
            db.Products.Add(new Product
            {
                Id = 1,
                Name = "Lenovo ideapad S145",
                Category = "Laptop",
                UnitPrice = 250000m,
                StockQuantity = 10
            });
            await db.SaveChangesAsync();
        }

        var service = new SalesServices(dbFactory);
        var sale = new Sale
        {
            CustomerId = 1,
            ProductId = 1,
            Quantity = 2,
            IsCompleted = true
        };

        // Act
        var result = await service.RecordSaleAsync(sale);

        // Assert
        Assert.True(result.Success);
        Assert.Equal(string.Empty, result.Error);
        Assert.Equal(500000m, sale.TotalAmount);

        await using (var db = dbFactory.CreateDbContext())
        {
            var updatedProduct = await db.Products.FindAsync(1);
            Assert.NotNull(updatedProduct);
            Assert.Equal(8, updatedProduct.StockQuantity);

            var savedSale = await db.Sales.FindAsync(sale.Id);
            Assert.NotNull(savedSale);
        }
    }

    [Fact]
    public async Task RecordSaleAsync_WhenNotEnoughStock_ReturnsFailureAndKeepsStock()
    {
        // Arrange
        var dbFactory = new TestDbContextFactory(Guid.NewGuid().ToString());
        await using (var db = dbFactory.CreateDbContext())
        {
            db.Products.Add(new Product
            {
                Id = 1,
                Name = "Gaming Mouse",
                Category = "Accessory",
                UnitPrice = 5000m,
                StockQuantity = 2
            });
            await db.SaveChangesAsync();
        }

        var service = new SalesServices(dbFactory);
        var sale = new Sale
        {
            CustomerId = 1,
            ProductId = 1,
            Quantity = 5
        };

        // Act
        var result = await service.RecordSaleAsync(sale);

        // Assert
        Assert.False(result.Success);
        Assert.Contains("Not enough stock", result.Error, StringComparison.OrdinalIgnoreCase);

        await using (var db = dbFactory.CreateDbContext())
        {
            var product = await db.Products.FindAsync(1);
            Assert.NotNull(product);
            Assert.Equal(2, product.StockQuantity);
        }
    }

    [Fact]
    public async Task RecordSaleAsync_WhenProductNotFound_ReturnsFailure()
    {
        // Arrange
        var dbFactory = new TestDbContextFactory(Guid.NewGuid().ToString());
        var service = new SalesServices(dbFactory);
        var sale = new Sale
        {
            CustomerId = 1,
            ProductId = 999,
            Quantity = 1
        };

        // Act
        var result = await service.RecordSaleAsync(sale);

        // Assert
        Assert.False(result.Success);
        Assert.Contains("not found", result.Error, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task DeleteSaleAsync_WhenSaleExists_RemovesSaleAndRestoresStock()
    {
        // Arrange
        var dbFactory = new TestDbContextFactory(Guid.NewGuid().ToString());
        await using (var db = dbFactory.CreateDbContext())
        {
            db.Products.Add(new Product
            {
                Id = 1,
                Name = "USB Keyboard",
                Category = "Accessory",
                UnitPrice = 3500m,
                StockQuantity = 5
            });
            db.Sales.Add(new Sale
            {
                Id = 10,
                CustomerId = 1,
                ProductId = 1,
                Quantity = 3,
                TotalAmount = 10500m,
                IsCompleted = true
            });
            await db.SaveChangesAsync();
        }

        var service = new SalesServices(dbFactory);

        // Act
        await service.DeleteSaleAsync(10);

        // Assert
        await using (var db = dbFactory.CreateDbContext())
        {
            var deletedSale = await db.Sales.FindAsync(10);
            Assert.Null(deletedSale);

            var product = await db.Products.FindAsync(1);
            Assert.NotNull(product);
            Assert.Equal(8, product.StockQuantity);
        }
    }
}