using GroceryInsuranceAPI.DTOs;
using GroceryInsuranceAPI.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace GroceryInsuranceAPI.Controllers
{
    public class PaymentMvcController : Controller
    {
        private readonly IPaymentService _service;
        public PaymentMvcController(IPaymentService service)
        {
            _service = service;
        }

        public async Task<IActionResult> Index()
        {
            var payments = await _service.GetAllAsync();
            return View(payments);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(PaymentDTO dto)
        {
            if (!ModelState.IsValid) return View(dto);
            await _service.CreateAsync(dto);
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var payment = await _service.GetByIdAsync(id);
            if (payment == null) return NotFound();
            return View(payment);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id, PaymentDTO dto)
        {
            if (!ModelState.IsValid) return View(dto);
            await _service.UpdateAsync(id, dto);
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Details(int id)
        {
            var payment = await _service.GetByIdAsync(id);
            if (payment == null) return NotFound();
            return View(payment);
        }

        public async Task<IActionResult> Delete(int id)
        {
            var payment = await _service.GetByIdAsync(id);
            if (payment == null) return NotFound();
            return View(payment);
        }

        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _service.DeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> GetPaymentJson(int id)
        {
            var payment = await _service.GetByIdAsync(id);
            if (payment == null) return Json(new {});
            return Json(payment);
        }
    }
}