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
    public class ReimbursementService : IReimbursementService
    {
        private readonly GroceryDbContext _context;
        public ReimbursementService(GroceryDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<ReimbursementDTO>> GetAllAsync()
        {
            return await _context.Reimbursements.Include(r => r.Claim).ThenInclude(c => c.Policy).Select(r => new ReimbursementDTO
            {
                Id = r.ReimbursementId,
                ClaimId = r.ClaimId,
                PolicyNumber = r.Claim.Policy.PolicyNumber,
                ReimbursementDate = r.ReimbursementDate,
                Amount = r.Amount,
                Status = r.Status
            }).ToListAsync();
        }

        public async Task<ReimbursementDTO> GetByIdAsync(int id)
        {
            var r = await _context.Reimbursements.Include(x => x.Claim).ThenInclude(c => c.Policy).FirstOrDefaultAsync(x => x.ReimbursementId == id);
            if (r == null) return null;
            return new ReimbursementDTO
            {
                Id = r.ReimbursementId,
                ClaimId = r.ClaimId,
                PolicyNumber = r.Claim.Policy.PolicyNumber,
                ReimbursementDate = r.ReimbursementDate,
                Amount = r.Amount,
                Status = r.Status
            };
        }

        public async Task<ReimbursementDTO> CreateAsync(ReimbursementDTO dto)
        {
            var entity = new Reimbursement
            {
                ClaimId = dto.ClaimId,
                ReimbursementDate = dto.ReimbursementDate,
                Amount = dto.Amount,
                Status = dto.Status
            };
            _context.Reimbursements.Add(entity);
            await _context.SaveChangesAsync();
            dto.Id = entity.ReimbursementId;
            return dto;
        }

        public async Task<ReimbursementDTO> UpdateAsync(int id, ReimbursementDTO dto)
        {
            var entity = await _context.Reimbursements.FindAsync(id);
            if (entity == null) return null;
            entity.ClaimId = dto.ClaimId;
            entity.ReimbursementDate = dto.ReimbursementDate;
            entity.Amount = dto.Amount;
            entity.Status = dto.Status;
            await _context.SaveChangesAsync();
            return dto;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var entity = await _context.Reimbursements.FindAsync(id);
            if (entity == null) return false;
            _context.Reimbursements.Remove(entity);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}