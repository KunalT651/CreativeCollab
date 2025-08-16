using System.Collections.Generic;
using System.Threading.Tasks;
using GroceryInsuranceAPI.DTOs;

namespace GroceryInsuranceAPI.Services.Interfaces
{
    public interface IPaymentService
    {
        Task<IEnumerable<PaymentDTO>> GetAllAsync();
        Task<PaymentDTO> GetByIdAsync(int id);
        Task<PaymentDTO> CreateAsync(PaymentDTO paymentDto);
        Task<PaymentDTO> UpdateAsync(int id, PaymentDTO paymentDto);
        Task<bool> DeleteAsync(int id);
    }
} 