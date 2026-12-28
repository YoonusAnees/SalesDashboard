using SalesDashboard.Models;
using static SalesDashboard.DTO.PosDtos;

namespace SalesDashboard.Services.Interfaces;

public interface ICartService
{
    Task<List<CartItem>> GetCartItemsAsync(string userId);
    Task<int> GetCartCountAsync(string userId);
    Task<SaleResultDto> AddToCartAsync(string userId, int productId, int quantity = 1);
    Task UpdateQuantityAsync(string userId, int cartItemId, int newQuantity);
    Task RemoveItemAsync(string userId, int cartItemId);
}