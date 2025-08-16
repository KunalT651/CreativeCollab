using GroceryInsuranceAPI.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using System.Linq;
using System.Threading.Tasks;

namespace GroceryInsuranceAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductApiController : ControllerBase
    {
        private readonly IProductService _service;
        public ProductApiController(IProductService service)
        {
            _service = service;
        }

        [HttpGet("search")]
        public async Task<IActionResult> Search(string name)
        {
            var products = await _service.GetAllAsync();
            if (!string.IsNullOrWhiteSpace(name))
                products = products.Where(p => p.Name.ToLower().Contains(name.ToLower()));
            return Ok(products);
        }
    }
}
