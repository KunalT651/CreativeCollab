using System.ComponentModel.DataAnnotations;

namespace GroceryInsuranceAPI.DTOs
{
    public class ReimbursementDTO
    {
        public int Id { get; set; }

        [Required]
        public int ClaimId { get; set; }
        public string PolicyNumber { get; set; }

        [Required]
        public DateTime ReimbursementDate { get; set; }

        [Required]
        public decimal Amount { get; set; }

        [Required]
        [MaxLength(20)]
        public string Status { get; set; }
    }
} 
