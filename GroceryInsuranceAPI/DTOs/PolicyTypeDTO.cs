using System.ComponentModel.DataAnnotations;

namespace GroceryInsuranceAPI.DTOs
{
    public class PolicyTypeDTO
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string TypeName { get; set; }

        [MaxLength(500)]
        public string Description { get; set; }

        [Required]
        public decimal BaseRate { get; set; }
    }
}
