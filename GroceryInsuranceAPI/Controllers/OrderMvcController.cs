using GroceryInsuranceAPI.DTOs;
using GroceryInsuranceAPI.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using System.Linq;

namespace GroceryInsuranceAPI.Controllers
{
    public class OrderMvcController : Controller
    {
        private readonly IOrderService _service;
        public OrderMvcController(IOrderService service)
        {
            _service = service;
        }

        public async Task<IActionResult> Index()
        {
            var orders = await _service.GetAllAsync();
            return View(orders);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(OrderDTO dto)
        {
            // Populate ProductNames and ProductIds from Items
            if (dto.Items != null && dto.Items.Count > 0)
            {
                dto.ProductNames = string.Join(", ", dto.Items.Select(i => i.ProductName));
                dto.ProductIds = string.Join(", ", dto.Items.Select(i => i.ProductId.ToString()));
            }
            //if (!ModelState.IsValid) return View(dto);
            await _service.CreateAsync(dto);
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Edit(int id)
        {
            var order = await _service.GetByIdAsync(id);
            if (order == null) return NotFound();
            return View(order);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id, OrderDTO dto)
        {
            // Populate ProductNames and ProductIds from Items
            if (dto.Items != null && dto.Items.Count > 0)
            {
                dto.ProductNames = string.Join(", ", dto.Items.Select(i => i.ProductName));
                dto.ProductIds = string.Join(", ", dto.Items.Select(i => i.ProductId.ToString()));
            }
            if (!ModelState.IsValid) return View(dto);
            await _service.UpdateAsync(id, dto);
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Details(int id)
        {
            var order = await _service.GetByIdAsync(id);
            if (order == null) return NotFound();
            return View(order);
        }

        public async Task<IActionResult> Delete(int id)
        {
            var order = await _service.GetByIdAsync(id);
            if (order == null) return NotFound();
            return View(order);
        }

        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _service.DeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> GetOrderJson(int id)
        {
            var order = await _service.GetByIdAsync(id);
            if (order == null) return Json(new {});
            return Json(order);
        }
    }
}