using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SalesDashboard.Models;

public class OrderItem
{
    public int Id { get; set; }

    public int OrderId { get; set; }
    public Order? Order { get; set; }

    public int ProductId { get; set; }
    public Product? Product { get; set; }

    [Range(1, 1000)]
    public int Quantity { get; set; }

    // Snapshot of the price at the moment of purchase!
    [Column(TypeName = "decimal(18,2)")]
    public decimal UnitPrice { get; set; }
}