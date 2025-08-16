using System.ComponentModel.DataAnnotations;

namespace GroceryInsuranceAPI.DTOs
{
    public class RiskDTO
    {
        public int Id { get; set; }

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
    }
}
