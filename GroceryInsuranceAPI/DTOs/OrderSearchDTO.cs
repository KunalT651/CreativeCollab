using System.ComponentModel.DataAnnotations;

namespace GroceryInsuranceAPI.DTOs
{
    public class OrderSearchDTO
    {
        public int OrderId { get; set; }
        public string OrderNumber { get; set; }
        public int CustomerId { get; set; }
        public string CustomerName { get; set; }
        public string CustomerEmail { get; set; }
        public DateTime OrderDate { get; set; }
        public decimal TotalAmount { get; set; }
        public string Status { get; set; }
        public string ProductNames { get; set; }
        public string ProductIds { get; set; }
    }

    public class PolicyCreationRequestDTO
    {
        public int OrderId { get; set; }
        public int CustomerId { get; set; }
        public int ProductId { get; set; }
        public int PolicyTypeId { get; set; }
        public int CoverageId { get; set; }
        public int RiskId { get; set; }
        public string CustomerName { get; set; }
        public string ProductName { get; set; }
    }
}
