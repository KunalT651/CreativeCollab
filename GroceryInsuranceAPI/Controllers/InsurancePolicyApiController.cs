using GroceryInsuranceAPI.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace GroceryInsuranceAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class InsurancePolicyApiController : ControllerBase
    {
        private readonly IInsurancePolicyService _service;
        public InsurancePolicyApiController(IInsurancePolicyService service)
        {
            _service = service;
        }

        [HttpGet("search")]
        public async Task<IActionResult> Search(string policyNumber)
        {
            var policies = await _service.GetAllAsync();
            if (!string.IsNullOrWhiteSpace(policyNumber))
                policies = policies.Where(p => p.PolicyNumber.ToLower().Contains(policyNumber.ToLower()));
            return Ok(policies);
        }
    }
}