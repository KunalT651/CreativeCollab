using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace GroceryInsuranceAPI.Models
{
    public class PolicyType
    {
        [Key]
        public int PolicyTypeId { get; set; }

        [Required]
        [MaxLength(100)]
        public string TypeName { get; set; }

        [MaxLength(500)]
        public string Description { get; set; }

        [Required]
        public decimal BaseRate { get; set; }

        // Navigation properties
        public ICollection<InsurancePolicy> InsurancePolicies { get; set; } = new List<InsurancePolicy>();
    }
}
