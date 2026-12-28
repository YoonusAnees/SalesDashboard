using SalesDashboard.Models;
using SalesDashboard.Services;

namespace SalesDashboard.Tests;

public class ProductServiceTests
{
    [Fact]
    public async Task AddProductAsync_SavesProductAndReturnsInList()
    {
        // Arrange
        var dbFactory = new TestDbContextFactory(Guid.NewGuid().ToString());
        var service = new ProductServices(dbFactory);

        // Act
        await service.AddProductAsync(new Product
        {
            Name = "HDMI Cable",
            Category = "Accessory",
            UnitPrice = 1500m,
            StockQuantity = 20
        });
        var products = await service.GetProductsAsync();

        // Assert
        Assert.Single(products);
        Assert.Equal("HDMI Cable", products[0].Name);
    }

    [Fact]
    public async Task DeleteProductAsync_RemovesExistingProduct()
    {
        // Arrange
        var dbFactory = new TestDbContextFactory(Guid.NewGuid().ToString());
        await using (var db = dbFactory.CreateDbContext())
        {
            db.Products.Add(new Product
            {
                Id = 7,
                Name = "Webcam",
                Category = "Accessory",
                UnitPrice = 8500m,
                StockQuantity = 4
            });
            await db.SaveChangesAsync();
        }

        var service = new ProductServices(dbFactory);

        // Act
        await service.DeleteProductAsync(7);
        var products = await service.GetProductsAsync();

        // Assert
        Assert.Empty(products);
    }
}