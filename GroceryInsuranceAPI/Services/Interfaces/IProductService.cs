using System.Collections.Generic;
using System.Threading.Tasks;
using GroceryInsuranceAPI.DTOs;

namespace GroceryInsuranceAPI.Services.Interfaces
{
    public interface IProductService
    {
        Task<IEnumerable<ProductDTO>> GetAllAsync();
        Task<ProductDTO> GetByIdAsync(int id);
        Task<ProductDTO> CreateAsync(ProductDTO productDto);
        Task<ProductDTO> UpdateAsync(int id, ProductDTO productDto);
        Task<bool> DeleteAsync(int id);
    }
} 