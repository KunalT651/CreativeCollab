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
    public class ClaimService : IClaimService
    {
        private readonly GroceryDbContext _context;
        public ClaimService(GroceryDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<ClaimDTO>> GetAllAsync()
        {
            return await _context.Claims.Include(c => c.Policy).Include(c => c.Customer).Select(c => new ClaimDTO
            {
                Id = c.ClaimId,
                Description = c.Description,
                Amount = c.Amount,
                Status = c.Status,
                ClaimDate = c.ClaimDate,
                ResolutionDate = c.ResolutionDate,
                PolicyId = c.PolicyId,
                PolicyName = c.Policy.PolicyNumber,
                CustomerId = c.CustomerId,
                CustomerName = c.Customer.Name
            }).ToListAsync();
        }

        public async Task<ClaimDTO> GetByIdAsync(int id)
        {
            var c = await _context.Claims.Include(x => x.Policy).Include(x => x.Customer).FirstOrDefaultAsync(x => x.ClaimId == id);
            if (c == null) return null;
            return new ClaimDTO
            {
                Id = c.ClaimId,
                Description = c.Description,
                Amount = c.Amount,
                Status = c.Status,
                ClaimDate = c.ClaimDate,
                ResolutionDate = c.ResolutionDate,
                PolicyId = c.PolicyId,
                PolicyName = c.Policy.PolicyNumber,
                CustomerId = c.CustomerId,
                CustomerName = c.Customer.Name
            };
        }

        public async Task<ClaimDTO> CreateAsync(ClaimDTO dto)
        {
            var entity = new Claim
            {
                Description = dto.Description,
                Amount = dto.Amount,
                Status = dto.Status,
                ClaimDate = dto.ClaimDate,
                ResolutionDate = dto.ResolutionDate,
                PolicyId = dto.PolicyId,
                CustomerId = dto.CustomerId
            };
            _context.Claims.Add(entity);
            await _context.SaveChangesAsync();
            dto.Id = entity.ClaimId;
            return dto;
        }

        public async Task<ClaimDTO> UpdateAsync(int id, ClaimDTO dto)
        {
            var entity = await _context.Claims.FindAsync(id);
            if (entity == null) return null;
            entity.Description = dto.Description;
            entity.Amount = dto.Amount;
            entity.Status = dto.Status;
            entity.ClaimDate = dto.ClaimDate;
            entity.ResolutionDate = dto.ResolutionDate;
            entity.PolicyId = dto.PolicyId;
            entity.CustomerId = dto.CustomerId;
            await _context.SaveChangesAsync();
            return dto;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var entity = await _context.Claims.FindAsync(id);
            if (entity == null) return false;
            _context.Claims.Remove(entity);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}