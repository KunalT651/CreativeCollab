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
    public class InsurancePolicyService : IInsurancePolicyService
    {
        private readonly GroceryDbContext _context;
        public InsurancePolicyService(GroceryDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<InsurancePolicyDTO>> GetAllAsync()
        {
            return await _context.InsurancePolicies
                .Include(p => p.Product)
                .Include(p => p.Customer)
                .Include(p => p.Order)
                .Include(p => p.PolicyType)
                .Include(p => p.Coverage)
                .Include(p => p.Risk)
                .Select(p => new InsurancePolicyDTO
                {
                    Id = p.InsurancePolicyId,
                    ProductId = p.ProductId,
                    ProductName = p.ProductName,
                    CustomerId = p.CustomerId,
                    CustomerName = p.CustomerName,
                    OrderId = p.OrderId,
                    OrderNumber = p.Order.OrderNumber,
                    PolicyTypeId = p.PolicyTypeId,
                    PolicyTypeName = p.PolicyType.TypeName,
                    CoverageId = p.CoverageId,
                    CoverageName = p.Coverage.CoverageName,
                    RiskId = p.RiskId,
                    RiskName = p.Risk.RiskName,
                    PolicyNumber = p.PolicyNumber,
                    CoverageAmount = p.CoverageAmount,
                    Premium = p.Premium,
                    StartDate = p.StartDate,
                    EndDate = p.EndDate,
                    Status = p.Status
                }).ToListAsync();
        }

        public async Task<InsurancePolicyDTO> GetByIdAsync(int id)
        {
            var p = await _context.InsurancePolicies
                .Include(x => x.Product)
                .Include(x => x.Customer)
                .Include(x => x.Order)
                .Include(x => x.PolicyType)
                .Include(x => x.Coverage)
                .Include(x => x.Risk)
                .FirstOrDefaultAsync(x => x.InsurancePolicyId == id);
            if (p == null) return null;
            return new InsurancePolicyDTO
            {
                Id = p.InsurancePolicyId,
                ProductId = p.ProductId,
                ProductName = p.ProductName,
                CustomerId = p.CustomerId,
                CustomerName = p.CustomerName,
                OrderId = p.OrderId,
                OrderNumber = p.Order.OrderNumber,
                PolicyTypeId = p.PolicyTypeId,
                PolicyTypeName = p.PolicyType.TypeName,
                CoverageId = p.CoverageId,
                CoverageName = p.Coverage.CoverageName,
                RiskId = p.RiskId,
                RiskName = p.Risk.RiskName,
                PolicyNumber = p.PolicyNumber,
                CoverageAmount = p.CoverageAmount,
                Premium = p.Premium,
                StartDate = p.StartDate,
                EndDate = p.EndDate,
                Status = p.Status
            };
        }

        public async Task<InsurancePolicyDTO> CreateAsync(InsurancePolicyDTO dto)
        {
            // Generate policy number if not provided
            if (string.IsNullOrEmpty(dto.PolicyNumber))
            {
                dto.PolicyNumber = $"POL-{DateTime.Now:yyyyMMdd}-{new Random().Next(1000, 9999)}";
            }

            var entity = new InsurancePolicy
            {
                ProductId = dto.ProductId,
                CustomerId = dto.CustomerId,
                OrderId = dto.OrderId,
                PolicyTypeId = dto.PolicyTypeId,
                CoverageId = dto.CoverageId,
                RiskId = dto.RiskId,
                PolicyNumber = dto.PolicyNumber,
                ProductName = dto.ProductName,
                CustomerName = dto.CustomerName,
                CoverageAmount = dto.CoverageAmount,
                Premium = dto.Premium,
                StartDate = dto.StartDate,
                EndDate = dto.EndDate,
                Status = dto.Status ?? "Active"
            };
            _context.InsurancePolicies.Add(entity);
            await _context.SaveChangesAsync();
            dto.Id = entity.InsurancePolicyId;
            return dto;
        }

        public async Task<InsurancePolicyDTO> UpdateAsync(int id, InsurancePolicyDTO dto)
        {
            var entity = await _context.InsurancePolicies.FindAsync(id);
            if (entity == null) return null;
            
            entity.ProductId = dto.ProductId;
            entity.CustomerId = dto.CustomerId;
            entity.OrderId = dto.OrderId;
            entity.PolicyTypeId = dto.PolicyTypeId;
            entity.CoverageId = dto.CoverageId;
            entity.RiskId = dto.RiskId;
            entity.PolicyNumber = dto.PolicyNumber;
            entity.ProductName = dto.ProductName;
            entity.CustomerName = dto.CustomerName;
            entity.CoverageAmount = dto.CoverageAmount;
            entity.Premium = dto.Premium;
            entity.StartDate = dto.StartDate;
            entity.EndDate = dto.EndDate;
            entity.Status = dto.Status;
            
            await _context.SaveChangesAsync();
            return dto;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var entity = await _context.InsurancePolicies.FindAsync(id);
            if (entity == null) return false;
            _context.InsurancePolicies.Remove(entity);
            await _context.SaveChangesAsync();
            return true;
        }
    }
} 