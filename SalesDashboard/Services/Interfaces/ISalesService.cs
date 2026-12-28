using SalesDashboard.Models;
using static SalesDashboard.DTO.PosDtos;

namespace SalesDashboard.Services.Interfaces
{
    public interface ISalesService
    {
        Task<List<Sale>> GetSalesAsync();
        Task<DashboardSummeryDto> GetDashboardSummaryAsync();
        Task<SaleResultDto> RecordSaleAsync(Sale sale);
        Task DeleteSaleAsync(int id);
    }
}