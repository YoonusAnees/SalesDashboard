using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SalesDashboard.Models
{
    public class Sale
    {
        public int Id { get; set; }

        [Required]
        [Range(1, 1000, ErrorMessage = "Quantity Must Be at least 1")]
        public int Quantity { get; set; } = 1;


        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalAmount { get; set; }

        public DateTime SaleDate { get; set; } = DateTime.UtcNow;

        public bool IsCompleted { get; set; } = false;

        // Foreign Key for Customer
        [Required(ErrorMessage = "Please select a customer.")]
        public int CustomerId { get; set; }
        public Customer? Customer { get; set; }

        // Foreign Key for Product
        [Required(ErrorMessage = "Please select a product.")]
        public int ProductId { get; set; }
        public Product? Product { get; set; }
    }
}
