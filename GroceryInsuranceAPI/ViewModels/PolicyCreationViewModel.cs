using System.ComponentModel.DataAnnotations;

namespace GroceryInsuranceAPI.ViewModels
{
    public class PolicyCreationViewModel
    {
        [Required]
        public int OrderId { get; set; }
        public string OrderNumber { get; set; }

        [Required]
        public int CustomerId { get; set; }
        
        [Required]
        public string CustomerName { get; set; }

        [Required]
        public int ProductId { get; set; }
        
        [Required]
        public string ProductName { get; set; }

        [Required]
        public int PolicyTypeId { get; set; }

        [Required]
        public int CoverageId { get; set; }

        [Required]
        public int RiskId { get; set; }

        public string ProductNames { get; set; }
        public string ProductIds { get; set; }
    }
}
