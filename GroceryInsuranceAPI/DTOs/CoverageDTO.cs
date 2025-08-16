using System.ComponentModel.DataAnnotations;

namespace GroceryInsuranceAPI.DTOs
{
    public class CoverageDTO
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string CoverageName { get; set; }

        [MaxLength(500)]
        public string Description { get; set; }

        [Required]
        public decimal CoverageAmount { get; set; }

        [Required]
        public decimal PremiumMultiplier { get; set; }
    }
}
