using SalesDashboard.Models;

namespace SalesDashboard.Services.Interfaces
{
    public interface ISalesService
    {
        Task<List<Sale>> GetSalesAsync();
        Task<SalesDashboardSummary> GetDashboardSummaryAsync();
        Task<(bool Success, string Error)> RecordSaleAsync(Sale sale);
        Task DeleteSaleAsync(int id);
    }
}
