using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace GroceryInsuranceAPI.Models
{
    /// <summary>
    /// Represents a product category in the system.
    /// Follows InsuranceAPI coding standards: summary comments, navigation property initialization, and data annotations.
    /// </summary>
    public class Category
    {
        [Key]
        public int CategoryId { get; set; }

        [Required]
        [MaxLength(100)]
        public string Name { get; set; }

        [MaxLength(500)]
        public string Description { get; set; }

        [Required]
        public bool IsActive { get; set; } = true;

        /// <summary>
        /// Navigation property for products in this category.
        /// </summary>
        public ICollection<Product> Products { get; set; } = new List<Product>();
    }
} 