using GroceryInsuranceAPI.Services.Interfaces;
using GroceryInsuranceAPI.DTOs;
using Microsoft.AspNetCore.Mvc;
using System.Linq;
using System.Threading.Tasks;

namespace GroceryInsuranceAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PaymentApiController : ControllerBase
    {
        private readonly IPaymentService _service;
        public PaymentApiController(IPaymentService service) { _service = service; }

        [HttpGet("search")]
        public async Task<IActionResult> Search(string name)
        {
            var payments = await _service.GetAllAsync();
            if (!string.IsNullOrWhiteSpace(name))
                payments = payments.Where(p => p.TransactionId.ToLower().Contains(name.ToLower()));
            return Ok(payments);
        }
    }
}
