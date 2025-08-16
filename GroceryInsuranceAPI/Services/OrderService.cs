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
    public class OrderService : IOrderService
    {
        private readonly GroceryDbContext _context;
        public OrderService(GroceryDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<OrderDTO>> GetAllAsync()
        {
            return await _context.Orders.Include(o => o.Customer)
                                .Include(o => o.OrderItems)
                                .ThenInclude(oi => oi.Product)
                                .Select(o => new OrderDTO
            {
                Id = o.OrderId,
                OrderNumber = o.OrderNumber,
                CustomerId = o.CustomerId,
                CustomerName = o.Customer != null ? o.Customer.Name : o.CustomerName,
                CustomerEmail = o.Customer != null ? o.Customer.Email : o.CustomerEmail,
                OrderDate = o.OrderDate,
                TotalAmount = o.TotalAmount,
                Status = o.Status,
                ProductNames = o.ProductNames,
                ProductIds = o.ProductIds,
                Items = o.OrderItems.Select(oi => new OrderItemDTO
                {
                    Id = oi.OrderItemId,
                    OrderId = oi.OrderId,
                    ProductId = oi.ProductId,
                    ProductName = oi.Product != null ? oi.Product.Name : "",
                    Quantity = oi.Quantity,
                    UnitPrice = oi.UnitPrice
                }).ToList()
            }).ToListAsync();
        }

        public async Task<OrderDTO> GetByIdAsync(int id)
        {
            var o = await _context.Orders.Include(x => x.Customer)
                                         .Include(x => x.OrderItems)
                                         .ThenInclude(oi => oi.Product)
                                         .FirstOrDefaultAsync(x => x.OrderId == id);
            if (o == null) return null;
            return new OrderDTO
            {
                Id = o.OrderId,
                OrderNumber = o.OrderNumber,
                CustomerId = o.CustomerId,
                CustomerName = o.Customer != null ? o.Customer.Name : o.CustomerName,
                CustomerEmail = o.Customer != null ? o.Customer.Email : o.CustomerEmail,
                OrderDate = o.OrderDate,
                TotalAmount = o.TotalAmount,
                Status = o.Status,
                ProductNames = o.ProductNames,
                ProductIds = o.ProductIds,
                Items = o.OrderItems.Select(oi => new OrderItemDTO
                {
                    Id = oi.OrderItemId,
                    OrderId = oi.OrderId,
                    ProductId = oi.ProductId,
                    ProductName = oi.Product != null ? oi.Product.Name : "",
                    Quantity = oi.Quantity,
                    UnitPrice = oi.UnitPrice
                }).ToList()
            };
        }

        public async Task<OrderDTO> CreateAsync(OrderDTO dto)
        {
            var customer = await _context.Customers.FindAsync(dto.CustomerId);
            var productNames = string.Join(",", dto.Items.Select(i => _context.Products.Find(i.ProductId)?.Name ?? ""));
            var productIds = string.Join(",", dto.Items.Select(i => i.ProductId.ToString()));
            // Calculate total amount from items
            var totalAmount = dto.Items.Sum(i => i.Quantity * i.UnitPrice);
            // Generate unique order number (e.g., ORD-yyyyMMdd-HHmmss-Id)
            var orderNumber = $"ORD-{DateTime.UtcNow:yyyyMMdd-HHmmss}-{Guid.NewGuid().ToString().Substring(0, 8)}";
            var entity = new Order
            {
                OrderNumber = orderNumber,
                CustomerId = dto.CustomerId,
                CustomerName = customer?.Name ?? "",
                CustomerEmail = customer?.Email ?? "",
                OrderDate = dto.OrderDate,
                TotalAmount = totalAmount,
                Status = dto.Status,
                ProductNames = productNames,
                ProductIds = productIds
            };
            _context.Orders.Add(entity);
            await _context.SaveChangesAsync();
            foreach (var item in dto.Items)
            {
                var orderItem = new OrderItem
                {
                    OrderId = entity.OrderId,
                    ProductId = item.ProductId,
                    Quantity = item.Quantity,
                    UnitPrice = item.UnitPrice
                };
                _context.OrderItems.Add(orderItem);
            }
            await _context.SaveChangesAsync();
            dto.Id = entity.OrderId;
            dto.OrderNumber = entity.OrderNumber;
            dto.TotalAmount = totalAmount;
            return dto;
        }

        public async Task<OrderDTO> UpdateAsync(int id, OrderDTO dto)
        {
            var entity = await _context.Orders.Include(o => o.OrderItems).FirstOrDefaultAsync(o => o.OrderId == id);
            if (entity == null) return null;
            entity.CustomerId = dto.CustomerId;
            entity.CustomerName = dto.CustomerName;
            entity.CustomerEmail = dto.CustomerEmail;
            entity.OrderDate = dto.OrderDate;
            entity.TotalAmount = dto.Items.Sum(i => i.Quantity * i.UnitPrice);
            entity.Status = dto.Status;
            entity.ProductNames = string.Join(",", dto.Items.Select(i => _context.Products.Find(i.ProductId)?.Name ?? ""));
            entity.ProductIds = string.Join(",", dto.Items.Select(i => i.ProductId.ToString()));

            // Update order items: remove old, add new
            _context.OrderItems.RemoveRange(entity.OrderItems);
            foreach (var item in dto.Items)
            {
                var orderItem = new OrderItem
                {
                    OrderId = entity.OrderId,
                    ProductId = item.ProductId,
                    Quantity = item.Quantity,
                    UnitPrice = item.UnitPrice
                };
                _context.OrderItems.Add(orderItem);
            }
            await _context.SaveChangesAsync();
            return dto;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var entity = await _context.Orders.Include(o => o.OrderItems).FirstOrDefaultAsync(o => o.OrderId == id);
            if (entity == null) return false;
            _context.OrderItems.RemoveRange(entity.OrderItems);
            _context.Orders.Remove(entity);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}