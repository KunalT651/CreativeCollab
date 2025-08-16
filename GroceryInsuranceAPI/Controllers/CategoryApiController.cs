using GroceryInsuranceAPI.Services.Interfaces;
using GroceryInsuranceAPI.DTOs;
using Microsoft.AspNetCore.Mvc;
using System.Linq;
using System.Threading.Tasks;

namespace GroceryInsuranceAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CategoryApiController : ControllerBase
    {
        private readonly ICategoryService _service;
        public CategoryApiController(ICategoryService service) { _service = service; }

        [HttpGet("search")]
        public async Task<IActionResult> Search(string name)
        {
            var categories = await _service.GetAllAsync();
            if (!string.IsNullOrWhiteSpace(name))
                categories = categories.Where(c => c.Name.ToLower().Contains(name.ToLower()));
            return Ok(categories);
        }
    }
}
