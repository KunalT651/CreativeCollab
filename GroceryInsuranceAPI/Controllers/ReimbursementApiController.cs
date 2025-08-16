using GroceryInsuranceAPI.Services.Interfaces;
using GroceryInsuranceAPI.DTOs;
using Microsoft.AspNetCore.Mvc;
using System.Linq;
using System.Threading.Tasks;

namespace GroceryInsuranceAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ReimbursementApiController : ControllerBase
    {
        private readonly IReimbursementService _service;
        public ReimbursementApiController(IReimbursementService service) { _service = service; }

        [HttpGet("search")]
        public async Task<IActionResult> Search(string name)
        {
            var reimbursements = await _service.GetAllAsync();
            if (!string.IsNullOrWhiteSpace(name))
                reimbursements = reimbursements.Where(r => r.PolicyNumber != null && r.PolicyNumber.ToLower().Contains(name.ToLower()));
            return Ok(reimbursements);
        }
    }
}
