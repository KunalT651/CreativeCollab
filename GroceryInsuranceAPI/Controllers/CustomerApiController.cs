using GroceryInsuranceAPI.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace GroceryInsuranceAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CustomerApiController : ControllerBase
    {
        private readonly ICustomerService _service;
        public CustomerApiController(ICustomerService service)
        {
            _service = service;
        }

        [HttpGet("search")]
        public async Task<IActionResult> Search(string name)
        {
            var customers = await _service.GetAllAsync();
            if (!string.IsNullOrWhiteSpace(name))
                customers = customers.Where(c => c.Name.ToLower().Contains(name.ToLower()));
            return Ok(customers);
        }
    }
}