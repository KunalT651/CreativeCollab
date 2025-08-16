using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Collections.Generic;

namespace GroceryInsuranceAPI.Models
{
    public class Order
    {
        [Key]
        public int OrderId { get; set; }

        [Required]
        public string OrderNumber { get; set; } // Unique order number

        [Required]
        public int CustomerId { get; set; }

        [Required]
        public string CustomerName { get; set; } // Store customer name

        [Required]
        public string CustomerEmail { get; set; } // Store customer email

        [Required]
        public DateTime OrderDate { get; set; }

        [Required]
        public decimal TotalAmount { get; set; }

        [Required]
        [MaxLength(20)]
        public string Status { get; set; }

        [Required]
        public string ProductNames { get; set; } // Comma-separated product names

        [Required]
        public string ProductIds { get; set; } // Comma-separated product ids

        [ForeignKey("CustomerId")]
        public Customer Customer { get; set; }

        // Navigation properties
        public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
        public ICollection<Payment> Payments { get; set; } = new List<Payment>();
    }
}