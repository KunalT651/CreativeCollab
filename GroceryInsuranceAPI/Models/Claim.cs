using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GroceryInsuranceAPI.Models
{
    public class Claim
    {
        [Key]
        public int ClaimId { get; set; }
        [Required]
        public string Description { get; set; }
        [Required]
        public decimal Amount { get; set; }
        [Required]
        public string Status { get; set; }
        [Required]
        public DateTime ClaimDate { get; set; }
        public DateTime? ResolutionDate { get; set; }
        [Required]
        public int PolicyId { get; set; }
        [ForeignKey("PolicyId")]
        public InsurancePolicy Policy { get; set; }
        [Required]
        public int CustomerId { get; set; }
        [ForeignKey("CustomerId")]
        public Customer Customer { get; set; }
    }
}