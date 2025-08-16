using System.Collections.Generic;
using System.Threading.Tasks;
using GroceryInsuranceAPI.DTOs;

namespace GroceryInsuranceAPI.Services.Interfaces
{
    public interface IInsurancePolicyService
    {
        Task<IEnumerable<InsurancePolicyDTO>> GetAllAsync();
        Task<InsurancePolicyDTO> GetByIdAsync(int id);
        Task<InsurancePolicyDTO> CreateAsync(InsurancePolicyDTO policyDto);
        Task<InsurancePolicyDTO> UpdateAsync(int id, InsurancePolicyDTO policyDto);
        Task<bool> DeleteAsync(int id);
    }
} 