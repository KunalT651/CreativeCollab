using Microsoft.AspNetCore.Mvc;
using GroceryInsuranceAPI.Data;
using GroceryInsuranceAPI.Models;
using GroceryInsuranceAPI.DTOs;
using Microsoft.EntityFrameworkCore;

namespace GroceryInsuranceAPI.Controllers
{
    public class InsuranceController : Controller
    {
        private readonly GroceryDbContext _context;

        public InsuranceController(GroceryDbContext context)
        {
            _context = context;
        }

        // Insurance Landing Page
        public async Task<IActionResult> Index()
        {
            var dashboardData = new
            {
                TotalPolicies = await _context.InsurancePolicies.CountAsync(),
                ActiveClaims = await _context.Claims.Where(c => c.Status != "Resolved").CountAsync(),
                PendingReimbursements = await _context.Reimbursements.Where(r => r.Status == "Pending").CountAsync(),
                TotalCoverageAmount = await _context.InsurancePolicies.SumAsync(p => p.CoverageAmount)
            };

            ViewBag.DashboardData = dashboardData;
            return View();
        }

        // Search customers by name or email for policy creation
        [HttpGet]
        public async Task<IActionResult> SearchCustomers(string searchTerm)
        {
            if (string.IsNullOrEmpty(searchTerm))
            {
                return Json(new List<object>());
            }

            var customers = await _context.Customers
                .Where(c => c.Name.Contains(searchTerm) || c.Email.Contains(searchTerm))
                .Select(c => new { c.CustomerId, c.Name, c.Email })
                .Take(10)
                .ToListAsync();

            return Json(customers);
        }

        // Get orders for a specific customer
        [HttpGet]
        public async Task<IActionResult> GetCustomerOrders(int customerId)
        {
            var orders = await _context.Orders
                .Where(o => o.CustomerId == customerId)
                .Select(o => new OrderSearchDTO
                {
                    OrderId = o.OrderId,
                    OrderNumber = o.OrderNumber,
                    CustomerId = o.CustomerId,
                    CustomerName = o.CustomerName,
                    CustomerEmail = o.CustomerEmail,
                    OrderDate = o.OrderDate,
                    TotalAmount = o.TotalAmount,
                    Status = o.Status,
                    ProductNames = o.ProductNames,
                    ProductIds = o.ProductIds
                })
                .OrderByDescending(o => o.OrderDate)
                .ToListAsync();

            return Json(orders);
        }

        // Get dropdown data for policy creation
        [HttpGet]
        public async Task<IActionResult> GetPolicyCreationData()
        {
            var data = new
            {
                PolicyTypes = await _context.PolicyTypes
                    .Select(pt => new { pt.PolicyTypeId, pt.TypeName, pt.Description, pt.BaseRate })
                    .ToListAsync(),
                Coverages = await _context.Coverages
                    .Select(c => new { c.CoverageId, c.CoverageName, c.Description, c.CoverageAmount, c.PremiumMultiplier })
                    .ToListAsync(),
                Risks = await _context.Risks
                    .Select(r => new { r.RiskId, r.RiskName, r.Description, r.RiskMultiplier, r.RiskLevel })
                    .ToListAsync()
            };

            return Json(data);
        }
    }
}
