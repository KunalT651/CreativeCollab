using GroceryInsuranceAPI.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace GroceryInsuranceAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ClaimApiController : ControllerBase
    {
        private readonly IClaimService _service;
        public ClaimApiController(IClaimService service)
        {
            _service = service;
        }

        [HttpGet("search")]
        public async Task<IActionResult> Search(string policyNumber)
        {
            var claims = await _service.GetAllAsync();
            if (!string.IsNullOrWhiteSpace(policyNumber))
                claims = claims.Where(c => c.PolicyName.ToLower().Contains(policyNumber.ToLower()));
            return Ok(claims);
        }
    }
}