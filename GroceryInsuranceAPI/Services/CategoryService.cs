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
    public class CategoryService : ICategoryService
    {
        private readonly GroceryDbContext _context;
        public CategoryService(GroceryDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<CategoryDTO>> GetAllAsync()
        {
            return await _context.Categories.Select(c => new CategoryDTO
            {
                Id = c.CategoryId,
                Name = c.Name,
                Description = c.Description,
                IsActive = c.IsActive
            }).ToListAsync();
        }

        public async Task<CategoryDTO> GetByIdAsync(int id)
        {
            var c = await _context.Categories.FindAsync(id);
            if (c == null) return null;
            return new CategoryDTO
            {
                Id = c.CategoryId,
                Name = c.Name,
                Description = c.Description,
                IsActive = c.IsActive
            };
        }

        public async Task<CategoryDTO> CreateAsync(CategoryDTO dto)
        {
            var entity = new Category
            {
                Name = dto.Name,
                Description = dto.Description,
                IsActive = dto.IsActive
            };
            _context.Categories.Add(entity);
            await _context.SaveChangesAsync();
            dto.Id = entity.CategoryId;
            return dto;
        }

        public async Task<CategoryDTO> UpdateAsync(int id, CategoryDTO dto)
        {
            var entity = await _context.Categories.FindAsync(id);
            if (entity == null) return null;
            entity.Name = dto.Name;
            entity.Description = dto.Description;
            entity.IsActive = dto.IsActive;
            await _context.SaveChangesAsync();
            return dto;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var entity = await _context.Categories.FindAsync(id);
            if (entity == null) return false;
            _context.Categories.Remove(entity);
            await _context.SaveChangesAsync();
            return true;
        }
    }
} 