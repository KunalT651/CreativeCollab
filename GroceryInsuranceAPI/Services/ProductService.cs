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
    public class ProductService : IProductService
    {
        private readonly GroceryDbContext _context;
        public ProductService(GroceryDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<ProductDTO>> GetAllAsync()
        {
            return await _context.Products.Include(p => p.Category).Select(p => new ProductDTO
            {
                Id = p.ProductId,
                Name = p.Name,
                Description = p.Description,
                Price = p.Price,
                Stock = p.Stock,
                CategoryId = p.CategoryId,
                CategoryName = p.Category.Name
            }).ToListAsync();
        }

        public async Task<ProductDTO> GetByIdAsync(int id)
        {
            var p = await _context.Products.Include(x => x.Category).FirstOrDefaultAsync(x => x.ProductId == id);
            if (p == null) return null;
            return new ProductDTO
            {
                Id = p.ProductId,
                Name = p.Name,
                Description = p.Description,
                Price = p.Price,
                Stock = p.Stock,
                CategoryId = p.CategoryId,
                CategoryName = p.Category.Name
            };
        }

        public async Task<ProductDTO> CreateAsync(ProductDTO dto)
        {
            var entity = new Product
            {
                Name = dto.Name,
                Description = dto.Description,
                Price = dto.Price,
                Stock = dto.Stock,
                CategoryId = dto.CategoryId
            };
            _context.Products.Add(entity);
            await _context.SaveChangesAsync();
            dto.Id = entity.ProductId;
            return dto;
        }

        public async Task<ProductDTO> UpdateAsync(int id, ProductDTO dto)
        {
            var entity = await _context.Products.FindAsync(id);
            if (entity == null) return null;
            entity.Name = dto.Name;
            entity.Description = dto.Description;
            entity.Price = dto.Price;
            entity.Stock = dto.Stock;
            entity.CategoryId = dto.CategoryId;
            await _context.SaveChangesAsync();
            return dto;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var entity = await _context.Products.FindAsync(id);
            if (entity == null) return false;
            _context.Products.Remove(entity);
            await _context.SaveChangesAsync();
            return true;
        }
    }
} 