using System.Collections.Generic;
using System.Threading.Tasks;
using GroceryInsuranceAPI.DTOs;

namespace GroceryInsuranceAPI.Services.Interfaces
{
    public interface IReimbursementService
    {
        Task<IEnumerable<ReimbursementDTO>> GetAllAsync();
        Task<ReimbursementDTO> GetByIdAsync(int id);
        Task<ReimbursementDTO> CreateAsync(ReimbursementDTO reimbursementDto);
        Task<ReimbursementDTO> UpdateAsync(int id, ReimbursementDTO reimbursementDto);
        Task<bool> DeleteAsync(int id);
    }
}