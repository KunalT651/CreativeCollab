using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GroceryInsuranceAPI.Models
{
    public class Reimbursement
    {
        [Key]
        public int ReimbursementId { get; set; }
        [Required]
        public int ClaimId { get; set; }
        [ForeignKey("ClaimId")]
        public Claim Claim { get; set; }
        [Required]
        public DateTime ReimbursementDate { get; set; }
        [Required]
        public decimal Amount { get; set; }
        [Required]
        public string Status { get; set; }
    }
}