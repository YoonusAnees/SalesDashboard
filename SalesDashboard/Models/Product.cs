using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SalesDashboard.Models
{
    public class Product
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "Please enter the product name.")]
        [MaxLength(100, ErrorMessage = "Product name cannot exceed 100 characters.")]
        public string Name { get; set; } = string.Empty;
        [MaxLength(50, ErrorMessage = "Category cannot exceed 50 characters.")]
        public string Category { get; set; } = string.Empty;

        [Required]
        [Range(0.01,1000000, ErrorMessage = "Unit Price must be greater than 0.")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal UnitPrice { get; set; }

        [Range(0, 1000000, ErrorMessage = "Stock Quantity cannot be negative.")]
        public int StockQuantity { get; set; }

        public string? Description { get; set; }

        public string? ImageUrl { get; set; }

        [Timestamp]
        public byte[] RowVersion { get; set; } = [];

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public ICollection<Sale> Sales { get; set; } = new List<Sale>();
    }
}
