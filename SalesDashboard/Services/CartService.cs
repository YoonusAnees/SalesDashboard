using Microsoft.EntityFrameworkCore;
using SalesDashboard.Data;
using SalesDashboard.Models;
using SalesDashboard.Services.Interfaces;
using static SalesDashboard.DTO.PosDtos;

namespace SalesDashboard.Services;

public class CartService : ICartService
{
    private readonly IDbContextFactory<AppDbContext> _dbFactory;

    public CartService(IDbContextFactory<AppDbContext> dbFactory)
    {
        _dbFactory = dbFactory;
    }

    public async Task<List<CartItem>> GetCartItemsAsync(string userId)
    {
        await using var db = await _dbFactory.CreateDbContextAsync();
        return await db.CartItems
            .Include(c => c.Product)
            .Where(c => c.UserId == userId)
            .ToListAsync();
    }

    public async Task<int> GetCartCountAsync(string userId)
    {
        await using var db = await _dbFactory.CreateDbContextAsync();
        return await db.CartItems
            .Where(c => c.UserId == userId)
            .SumAsync(c => c.Quantity);
    }

    public async Task<SaleResultDto> AddToCartAsync(string userId, int productId, int quantity = 1)
    {
        await using var db = await _dbFactory.CreateDbContextAsync();

        var product = await db.Products.FindAsync(productId);
        if (product is null)
            return new SaleResultDto(false, "Product not found.");

        if (product.StockQuantity <= 0)
            return new SaleResultDto(false, "This product is out of stock.");

        var existingItem = await db.CartItems
            .FirstOrDefaultAsync(c => c.UserId == userId && c.ProductId == productId);

        var targetQty = (existingItem?.Quantity ?? 0) + quantity;
        if (targetQty > product.StockQuantity)
            return new SaleResultDto(false, $"Only {product.StockQuantity} left in stock.");

        if (existingItem is not null)
        {
            existingItem.Quantity = targetQty;
        }
        else
        {
            db.CartItems.Add(new CartItem
            {
                UserId = userId,
                ProductId = productId,
                Quantity = quantity
            });
        }

        await db.SaveChangesAsync();
        return new SaleResultDto(true, string.Empty);
    }

    public async Task UpdateQuantityAsync(string userId, int cartItemId, int newQuantity)
    {
        await using var db = await _dbFactory.CreateDbContextAsync();

        var item = await db.CartItems
            .Include(c => c.Product)
            .FirstOrDefaultAsync(c => c.Id == cartItemId && c.UserId == userId);

        if (item is null) return;

        if (newQuantity <= 0)
        {
            db.CartItems.Remove(item);
        }
        else if (item.Product is not null && newQuantity <= item.Product.StockQuantity)
        {
            item.Quantity = newQuantity;
        }

        await db.SaveChangesAsync();
    }

    public async Task RemoveItemAsync(string userId, int cartItemId)
    {
        await using var db = await _dbFactory.CreateDbContextAsync();

        var item = await db.CartItems
            .FirstOrDefaultAsync(c => c.Id == cartItemId && c.UserId == userId);

        if (item is not null)
        {
            db.CartItems.Remove(item);
            await db.SaveChangesAsync();
        }
    }
}