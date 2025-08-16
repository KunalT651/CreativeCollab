using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace GroceryInsuranceAPI.Models
{
    public class Coverage
    {
        [Key]
        public int CoverageId { get; set; }

        [Required]
        [MaxLength(100)]
        public string CoverageName { get; set; }

        [MaxLength(500)]
        public string Description { get; set; }

        [Required]
        public decimal CoverageAmount { get; set; }

        [Required]
        public decimal PremiumMultiplier { get; set; }

        // Navigation properties
        public ICollection<InsurancePolicy> InsurancePolicies { get; set; } = new List<InsurancePolicy>();
    }
}
