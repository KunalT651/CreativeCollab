using System.Collections.Generic;
using System.Threading.Tasks;
using GroceryInsuranceAPI.DTOs;

namespace GroceryInsuranceAPI.Services.Interfaces
{
    public interface IOrderService
    {
        Task<IEnumerable<OrderDTO>> GetAllAsync();
        Task<OrderDTO> GetByIdAsync(int id);
        Task<OrderDTO> CreateAsync(OrderDTO orderDto);
        Task<OrderDTO> UpdateAsync(int id, OrderDTO orderDto);
        Task<bool> DeleteAsync(int id);
    }
} 