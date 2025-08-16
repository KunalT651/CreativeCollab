using System.Collections.Generic;
using System.Threading.Tasks;
using GroceryInsuranceAPI.DTOs;

namespace GroceryInsuranceAPI.Services.Interfaces
{
    public interface IClaimService
    {
        Task<IEnumerable<ClaimDTO>> GetAllAsync();
        Task<ClaimDTO> GetByIdAsync(int id);
        Task<ClaimDTO> CreateAsync(ClaimDTO claimDto);
        Task<ClaimDTO> UpdateAsync(int id, ClaimDTO claimDto);
        Task<bool> DeleteAsync(int id);
    }
}