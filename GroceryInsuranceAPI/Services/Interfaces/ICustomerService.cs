using System.Collections.Generic;
using System.Threading.Tasks;
using GroceryInsuranceAPI.DTOs;

namespace GroceryInsuranceAPI.Services.Interfaces
{
    public interface ICustomerService
    {
        Task<IEnumerable<CustomerDTO>> GetAllAsync();
        Task<CustomerDTO> GetByIdAsync(int id);
        Task<CustomerDTO> CreateAsync(CustomerDTO customerDto);
        Task<CustomerDTO> UpdateAsync(int id, CustomerDTO customerDto);
        Task<bool> DeleteAsync(int id);
    }
} 