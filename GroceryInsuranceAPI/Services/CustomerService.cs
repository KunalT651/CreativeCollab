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
    public class CustomerService : ICustomerService
    {
        private readonly GroceryDbContext _context;
        public CustomerService(GroceryDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<CustomerDTO>> GetAllAsync()
        {
            return await _context.Customers.Select(c => new CustomerDTO
            {
                Id = c.CustomerId,
                Name = c.Name,
                Email = c.Email,
                Phone = c.Phone,
                Address = c.Address,
                DateOfBirth = c.DateOfBirth
            }).ToListAsync();
        }

        public async Task<CustomerDTO> GetByIdAsync(int id)
        {
            var c = await _context.Customers.FindAsync(id);
            if (c == null) return null;
            return new CustomerDTO
            {
                Id = c.CustomerId,
                Name = c.Name,
                Email = c.Email,
                Phone = c.Phone,
                Address = c.Address,
                DateOfBirth = c.DateOfBirth
            };
        }

        public async Task<CustomerDTO> CreateAsync(CustomerDTO dto)
        {
            var entity = new Customer
            {
                Name = dto.Name,
                Email = dto.Email,
                Phone = dto.Phone,
                Address = dto.Address,
                DateOfBirth = dto.DateOfBirth
            };
            _context.Customers.Add(entity);
            await _context.SaveChangesAsync();
            dto.Id = entity.CustomerId;
            return dto;
        }

        public async Task<CustomerDTO> UpdateAsync(int id, CustomerDTO dto)
        {
            var entity = await _context.Customers.FindAsync(id);
            if (entity == null) return null;
            entity.Name = dto.Name;
            entity.Email = dto.Email;
            entity.Phone = dto.Phone;
            entity.Address = dto.Address;
            entity.DateOfBirth = dto.DateOfBirth;
            await _context.SaveChangesAsync();
            return dto;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var entity = await _context.Customers.FindAsync(id);
            if (entity == null) return false;
            _context.Customers.Remove(entity);
            await _context.SaveChangesAsync();
            return true;
        }
    }
} 