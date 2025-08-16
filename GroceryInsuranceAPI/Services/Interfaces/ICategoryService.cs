using System.Collections.Generic;
using System.Threading.Tasks;
using GroceryInsuranceAPI.DTOs;

namespace GroceryInsuranceAPI.Services.Interfaces
{
    public interface ICategoryService
    {
        Task<IEnumerable<CategoryDTO>> GetAllAsync();
        Task<CategoryDTO> GetByIdAsync(int id);
        Task<CategoryDTO> CreateAsync(CategoryDTO categoryDto);
        Task<CategoryDTO> UpdateAsync(int id, CategoryDTO categoryDto);
        Task<bool> DeleteAsync(int id);
    }
} 