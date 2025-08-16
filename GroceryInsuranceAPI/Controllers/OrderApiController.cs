using GroceryInsuranceAPI.Services.Interfaces;
using GroceryInsuranceAPI.DTOs;
using Microsoft.AspNetCore.Mvc;
using System.Linq;
using System.Threading.Tasks;

namespace GroceryInsuranceAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrderApiController : ControllerBase
    {
        private readonly IOrderService _service;
        public OrderApiController(IOrderService service) { _service = service; }

        [HttpGet("search")]
        public async Task<IActionResult> Search(string name)
        {
            var orders = await _service.GetAllAsync();
            if (!string.IsNullOrWhiteSpace(name))
                orders = orders.Where(o =>
                    (o.CustomerName != null && o.CustomerName.ToLower().Contains(name.ToLower())) ||
                    (o.ProductNames != null && o.ProductNames.ToLower().Contains(name.ToLower()))
                );
            return Ok(orders);
        }
    }
}
