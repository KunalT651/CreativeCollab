using GroceryInsuranceAPI.DTOs;
using GroceryInsuranceAPI.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace GroceryInsuranceAPI.Controllers
{
    public class ClaimController : Controller
    {
        private readonly IClaimService _claimService;
        public ClaimController(IClaimService claimService)
        {
            _claimService = claimService;
        }

        [HttpPost]
        public async Task<IActionResult> Create(ClaimDTO dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            await _claimService.CreateAsync(dto);
            return RedirectToAction("Index", "InsurancePolicyMvc");
        }
    }
}
