using System.ComponentModel.DataAnnotations;

namespace GroceryInsuranceAPI.DTOs
{
    public class InsurancePolicyDTO
    {
        public int Id { get; set; }

        [Required]
        public int ProductId { get; set; }
        public string ProductName { get; set; }

        [Required]
        public int CustomerId { get; set; }
        public string CustomerName { get; set; }

        [Required]
        public int OrderId { get; set; }
        public string OrderNumber { get; set; }

        [Required]
        public int PolicyTypeId { get; set; }
        public string PolicyTypeName { get; set; }

        [Required]
        public int CoverageId { get; set; }
        public string CoverageName { get; set; }

        [Required]
        public int RiskId { get; set; }
        public string RiskName { get; set; }

        [Required]
        [MaxLength(50)]
        public string PolicyNumber { get; set; }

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
    }
}
