using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Collections.Generic;

namespace GroceryInsuranceAPI.Models
{
    public class InsurancePolicy
    {
        [Key]
        public int InsurancePolicyId { get; set; }

        [Required]
        public int ProductId { get; set; }

        [Required]
        public int CustomerId { get; set; }

        [Required]
        public int OrderId { get; set; }

        [Required]
        public int PolicyTypeId { get; set; }

        [Required]
        public int CoverageId { get; set; }

        [Required]
        public int RiskId { get; set; }

        [Required]
        [MaxLength(50)]
        public string PolicyNumber { get; set; }

        [Required]
        [MaxLength(100)]
        public string ProductName { get; set; }

        [Required]
        [MaxLength(100)]
        public string CustomerName { get; set; }

        [Required]
        public decimal CoverageAmount { get; set; }

        [Required]
        public decimal Premium { get; set; }

        [Required]
        public DateTime StartDate { get; set; }

        [Required]
        public DateTime EndDate { get; set; }

        [Required]
        [MaxLength(20)]
        public string Status { get; set; }

        // Foreign Key References
        [ForeignKey("ProductId")]
        public Product Product { get; set; }

        [ForeignKey("CustomerId")]
        public Customer Customer { get; set; }

        [ForeignKey("OrderId")]
        public Order Order { get; set; }

        [ForeignKey("PolicyTypeId")]
        public PolicyType PolicyType { get; set; }

        [ForeignKey("CoverageId")]
        public Coverage Coverage { get; set; }

        [ForeignKey("RiskId")]
        public Risk Risk { get; set; }

        // Navigation properties
        public ICollection<Payment> Payments { get; set; } = new List<Payment>();
        public ICollection<Claim> Claims { get; set; } = new List<Claim>();
    }
}
