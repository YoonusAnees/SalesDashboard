namespace SalesDashboard.DTO
{
    public class PosDtos
    {
        public record DashboardSummeryDto(
            decimal TotalCompletedRevenue,
            int TotalSalesCount,
            int PendingSalesCount,
            int RegisteredCustomerCount
            );

        public record SaleResultDto(bool Success, String Error);


    }
}
