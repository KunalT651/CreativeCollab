using System.ComponentModel.DataAnnotations;

namespace GroceryInsuranceAPI.DTOs
{
    public class ClaimDTO
    {
        public int Id { get; set; }

        [Required]
        public int PolicyId { get; set; }
        public string PolicyName { get; set; }

        [Required]
        public int CustomerId { get; set; }
        public string CustomerName { get; set; }

        [Required]
        [MaxLength(100)]
        public string Description { get; set; }

        [Required]
        public decimal Amount { get; set; }

        [Required]
        [MaxLength(20)]
        public string Status { get; set; }

        [Required]
        public DateTime ClaimDate { get; set; }
        public DateTime? ResolutionDate { get; set; }
    }
} 
