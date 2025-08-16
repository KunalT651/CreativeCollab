using GroceryInsuranceAPI.Data;
using GroceryInsuranceAPI.DTOs;
using GroceryInsuranceAPI.Models;
using GroceryInsuranceAPI.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace GroceryInsuranceAPI.Services
{
    public class PaymentService : IPaymentService
    {
        private readonly GroceryDbContext _context;
        public PaymentService(GroceryDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<PaymentDTO>> GetAllAsync()
        {
            return await _context.Payments.Select(p => new PaymentDTO
            {
                Id = p.PaymentId,
                Amount = p.Amount,
                PaymentDate = p.PaymentDate,
                PaymentMethod = p.PaymentMethod,
                TransactionId = p.TransactionId,
                Status = p.Status,
                CustomerId = p.CustomerId,
                OrderId = p.OrderId,
                InsurancePolicyId = p.InsurancePolicyId
            }).ToListAsync();
        }

        public async Task<PaymentDTO> GetByIdAsync(int id)
        {
            var p = await _context.Payments.FindAsync(id);
            if (p == null) return null;
            return new PaymentDTO
            {
                Id = p.PaymentId,
                Amount = p.Amount,
                PaymentDate = p.PaymentDate,
                PaymentMethod = p.PaymentMethod,
                TransactionId = p.TransactionId,
                Status = p.Status,
                CustomerId = p.CustomerId,
                OrderId = p.OrderId,
                InsurancePolicyId = p.InsurancePolicyId
            };
        }

        public async Task<PaymentDTO> CreateAsync(PaymentDTO dto)
        {
            var entity = new Payment
            {
                Amount = dto.Amount,
                PaymentDate = dto.PaymentDate,
                PaymentMethod = dto.PaymentMethod,
                TransactionId = dto.TransactionId,
                Status = dto.Status,
                CustomerId = dto.CustomerId,
                OrderId = dto.OrderId,
                InsurancePolicyId = dto.InsurancePolicyId
            };
            _context.Payments.Add(entity);
            await _context.SaveChangesAsync();
            dto.Id = entity.PaymentId;
            return dto;
        }

        public async Task<PaymentDTO> UpdateAsync(int id, PaymentDTO dto)
        {
            var entity = await _context.Payments.FindAsync(id);
            if (entity == null) return null;
            entity.Amount = dto.Amount;
            entity.PaymentDate = dto.PaymentDate;
            entity.PaymentMethod = dto.PaymentMethod;
            entity.TransactionId = dto.TransactionId;
            entity.Status = dto.Status;
            entity.CustomerId = dto.CustomerId;
            entity.OrderId = dto.OrderId;
            entity.InsurancePolicyId = dto.InsurancePolicyId;
            await _context.SaveChangesAsync();
            return dto;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var entity = await _context.Payments.FindAsync(id);
            if (entity == null) return false;
            _context.Payments.Remove(entity);
            await _context.SaveChangesAsync();
            return true;
        }
    }
} 