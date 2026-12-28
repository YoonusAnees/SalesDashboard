using SalesDashboard.Models;
using static SalesDashboard.DTO.PosDtos;

namespace SalesDashboard.Services.Interfaces
{
    public interface IOrderService
    {
        Task<SaleResultDto> CheckoutAsync(string userId, string shippingAddress);
        Task<List<Order>> GetUserOrdersAsync(string userId);
        Task<List<Order>> GetAllOrdersAsync();
        Task<SaleResultDto> UpdateOrderStatusAsync(int orderId, string newStatus);
    }
}
