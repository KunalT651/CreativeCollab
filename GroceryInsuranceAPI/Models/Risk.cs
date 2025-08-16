using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace GroceryInsuranceAPI.Models
{
    public class Risk
    {
        [Key]
        public int RiskId { get; set; }

        [Required]
        [MaxLength(100)]
        public string RiskName { get; set; }

        [MaxLength(500)]
        public string Description { get; set; }

        [Required]
        public decimal RiskMultiplier { get; set; }

        [Required]
        [MaxLength(20)]
        public string RiskLevel { get; set; } // Low, Medium, High

        // Navigation properties
        public ICollection<InsurancePolicy> InsurancePolicies { get; set; } = new List<InsurancePolicy>();
    }
}
