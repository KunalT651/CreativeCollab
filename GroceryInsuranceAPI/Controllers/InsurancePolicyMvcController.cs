using GroceryInsuranceAPI.DTOs;
using GroceryInsuranceAPI.Services.Interfaces;
using GroceryInsuranceAPI.ViewModels;
using GroceryInsuranceAPI.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace GroceryInsuranceAPI.Controllers
{
    public class InsurancePolicyMvcController : Controller
    {
        private readonly IInsurancePolicyService _policyService;
        private readonly IClaimService _claimService;
        private readonly IReimbursementService _reimbursementService;
        private readonly GroceryDbContext _context;
        
        public InsurancePolicyMvcController(
            IInsurancePolicyService policyService,
            IClaimService claimService,
            IReimbursementService reimbursementService,
            GroceryDbContext context)
        {
            _policyService = policyService;
            _claimService = claimService;
            _reimbursementService = reimbursementService;
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var vm = new InsuranceDashboardViewModel
            {
                Policies = await _policyService.GetAllAsync(),
                Claims = await _claimService.GetAllAsync(),
                Reimbursements = await _reimbursementService.GetAllAsync()
            };
            return View(vm);
        }

        public async Task<IActionResult> Create(int? orderId, string customerName, string productNames, string productIds)
        {
            var viewModel = new PolicyCreationViewModel();
            
            // Pre-populate data if coming from order selection
            if (orderId.HasValue)
            {
                var order = await _context.Orders
                    .Include(o => o.Customer)
                    .FirstOrDefaultAsync(o => o.OrderId == orderId.Value);
                    
                if (order != null)
                {
                    viewModel.OrderId = order.OrderId;
                    viewModel.CustomerId = order.CustomerId;
                    viewModel.CustomerName = order.CustomerName;
                    viewModel.OrderNumber = order.OrderNumber;
                    viewModel.ProductNames = productNames ?? order.ProductNames;
                    viewModel.ProductIds = productIds ?? order.ProductIds;
                }
            }
            
            // Load dropdown data
            ViewBag.PolicyTypes = await _context.PolicyTypes.ToListAsync();
            ViewBag.Coverages = await _context.Coverages.ToListAsync();
            ViewBag.Risks = await _context.Risks.ToListAsync();
            
            return View(viewModel);
        }

        [HttpPost]
        public async Task<IActionResult> Create(PolicyCreationViewModel viewModel)
        {
            if (!ModelState.IsValid) 
            {
                // Reload dropdown data on validation failure
                ViewBag.PolicyTypes = await _context.PolicyTypes.ToListAsync();
                ViewBag.Coverages = await _context.Coverages.ToListAsync();
                ViewBag.Risks = await _context.Risks.ToListAsync();
                return View(viewModel);
            }

            // Calculate premium based on selected options
            var policyType = await _context.PolicyTypes.FindAsync(viewModel.PolicyTypeId);
            var coverage = await _context.Coverages.FindAsync(viewModel.CoverageId);
            var risk = await _context.Risks.FindAsync(viewModel.RiskId);
            
            var basePremium = coverage.CoverageAmount * policyType.BaseRate;
            var calculatedPremium = basePremium * coverage.PremiumMultiplier * risk.RiskMultiplier;

            var dto = new InsurancePolicyDTO
            {
                OrderId = viewModel.OrderId,
                CustomerId = viewModel.CustomerId,
                CustomerName = viewModel.CustomerName,
                ProductId = viewModel.ProductId,
                ProductName = viewModel.ProductName,
                PolicyTypeId = viewModel.PolicyTypeId,
                PolicyTypeName = policyType.TypeName,
                CoverageId = viewModel.CoverageId,
                CoverageName = coverage.CoverageName,
                RiskId = viewModel.RiskId,
                RiskName = risk.RiskName,
                CoverageAmount = coverage.CoverageAmount,
                Premium = calculatedPremium,
                StartDate = DateTime.Now,
                EndDate = DateTime.Now.AddYears(1),
                Status = "Active"
            };

            await _policyService.CreateAsync(dto);
            TempData["Success"] = "Insurance policy created successfully!";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var policy = await _policyService.GetByIdAsync(id);
            if (policy == null) return NotFound();
            
            // Load dropdown data
            ViewBag.PolicyTypes = await _context.PolicyTypes.ToListAsync();
            ViewBag.Coverages = await _context.Coverages.ToListAsync();
            ViewBag.Risks = await _context.Risks.ToListAsync();
            
            return View(policy);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id, InsurancePolicyDTO dto)
        {
            if (!ModelState.IsValid) 
            {
                // Reload dropdown data on validation failure
                ViewBag.PolicyTypes = await _context.PolicyTypes.ToListAsync();
                ViewBag.Coverages = await _context.Coverages.ToListAsync();
                ViewBag.Risks = await _context.Risks.ToListAsync();
                return View(dto);
            }

            var updated = await _policyService.UpdateAsync(id, dto);
            if (updated == null) return NotFound();
            
            TempData["Success"] = "Insurance policy updated successfully!";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Details(int id)
        {
            var policy = await _policyService.GetByIdAsync(id);
            if (policy == null) return NotFound();
            return View(policy);
        }

        public async Task<IActionResult> Delete(int id)
        {
            var policy = await _policyService.GetByIdAsync(id);
            if (policy == null) return NotFound();
            return View(policy);
        }

        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var deleted = await _policyService.DeleteAsync(id);
            if (!deleted) return NotFound();
            
            TempData["Success"] = "Insurance policy deleted successfully!";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> GetPolicyJson(int id)
        {
            var policy = await _policyService.GetByIdAsync(id);
            if (policy == null) return Json(new {});
            return Json(policy);
        }
    }
}