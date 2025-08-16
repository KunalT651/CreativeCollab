using Microsoft.AspNetCore.Mvc;
using GroceryInsuranceAPI.Data;
using GroceryInsuranceAPI.Models;
using GroceryInsuranceAPI.DTOs;
using Microsoft.EntityFrameworkCore;

namespace GroceryInsuranceAPI.Controllers
{
    public class ReimbursementController : Controller
    {
        private readonly GroceryDbContext _context;

        public ReimbursementController(GroceryDbContext context)
        {
            _context = context;
        }

        // GET: Reimbursement
        public async Task<IActionResult> Index()
        {
            var reimbursements = await _context.Reimbursements
                .Include(r => r.Claim)
                    .ThenInclude(c => c.Policy)
                .Include(r => r.Claim)
                    .ThenInclude(c => c.Customer)
                .Select(r => new ReimbursementDTO
                {
                    Id = r.ReimbursementId,
                    ClaimId = r.ClaimId,
                    Amount = r.Amount,
                    ReimbursementDate = r.ReimbursementDate,
                    Status = r.Status
                })
                .ToListAsync();

            return View(reimbursements);
        }

        // GET: Reimbursement/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();

            var reimbursement = await _context.Reimbursements
                .Include(r => r.Claim)
                    .ThenInclude(c => c.Policy)
                .Include(r => r.Claim)
                    .ThenInclude(c => c.Customer)
                .FirstOrDefaultAsync(r => r.ReimbursementId == id);

            if (reimbursement == null)
                return NotFound();

            var dto = new ReimbursementDTO
            {
                Id = reimbursement.ReimbursementId,
                ClaimId = reimbursement.ClaimId,
                Amount = reimbursement.Amount,
                ReimbursementDate = reimbursement.ReimbursementDate,
                Status = reimbursement.Status
            };

            return View(dto);
        }

        // GET: Reimbursement/Create
        public async Task<IActionResult> Create()
        {
            // Get approved claims that don't have reimbursements yet
            var availableClaims = await _context.Claims
                .Include(c => c.Customer)
                .Include(c => c.Policy)
                .Where(c => c.Status == "Approved" && 
                           !_context.Reimbursements.Any(r => r.ClaimId == c.ClaimId))
                .Select(c => new { c.ClaimId, c.Description, c.Amount, c.Customer.Name, c.Policy.PolicyNumber })
                .ToListAsync();

            ViewBag.AvailableClaims = availableClaims;
            return View();
        }

        // POST: Reimbursement/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("ClaimId,Amount,Status")] ReimbursementDTO reimbursementDto)
        {
            if (ModelState.IsValid)
            {
                var reimbursement = new Reimbursement
                {
                    ClaimId = reimbursementDto.ClaimId,
                    Amount = reimbursementDto.Amount,
                    ReimbursementDate = DateTime.Now,
                    Status = reimbursementDto.Status ?? "Processed"
                };

                _context.Add(reimbursement);
                await _context.SaveChangesAsync();
                
                TempData["Success"] = "Reimbursement processed successfully!";
                return RedirectToAction(nameof(Index));
            }

            // Reload available claims on validation failure
            var availableClaims = await _context.Claims
                .Include(c => c.Customer)
                .Include(c => c.Policy)
                .Where(c => c.Status == "Approved" && 
                           !_context.Reimbursements.Any(r => r.ClaimId == c.ClaimId))
                .Select(c => new { c.ClaimId, c.Description, c.Amount, c.Customer.Name, c.Policy.PolicyNumber })
                .ToListAsync();

            ViewBag.AvailableClaims = availableClaims;
            return View(reimbursementDto);
        }

        // GET: Reimbursement/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var reimbursement = await _context.Reimbursements.FindAsync(id);
            if (reimbursement == null)
                return NotFound();

            var dto = new ReimbursementDTO
            {
                Id = reimbursement.ReimbursementId,
                ClaimId = reimbursement.ClaimId,
                Amount = reimbursement.Amount,
                ReimbursementDate = reimbursement.ReimbursementDate,
                Status = reimbursement.Status
            };

            return View(dto);
        }

        // POST: Reimbursement/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,ClaimId,Amount,ReimbursementDate,Status")] ReimbursementDTO reimbursementDto)
        {
            if (id != reimbursementDto.Id)
                return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    var reimbursement = await _context.Reimbursements.FindAsync(id);
                    if (reimbursement == null)
                        return NotFound();

                    reimbursement.Amount = reimbursementDto.Amount;
                    reimbursement.Status = reimbursementDto.Status;
                    reimbursement.ReimbursementDate = reimbursementDto.ReimbursementDate;

                    _context.Update(reimbursement);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ReimbursementExists(reimbursementDto.Id))
                        return NotFound();
                    else
                        throw;
                }
                
                TempData["Success"] = "Reimbursement updated successfully!";
                return RedirectToAction(nameof(Index));
            }
            return View(reimbursementDto);
        }

        // GET: Reimbursement/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var reimbursement = await _context.Reimbursements
                .Include(r => r.Claim)
                    .ThenInclude(c => c.Customer)
                .FirstOrDefaultAsync(r => r.ReimbursementId == id);

            if (reimbursement == null)
                return NotFound();

            var dto = new ReimbursementDTO
            {
                Id = reimbursement.ReimbursementId,
                ClaimId = reimbursement.ClaimId,
                Amount = reimbursement.Amount,
                ReimbursementDate = reimbursement.ReimbursementDate,
                Status = reimbursement.Status
            };

            return View(dto);
        }

        // POST: Reimbursement/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var reimbursement = await _context.Reimbursements.FindAsync(id);
            if (reimbursement != null)
            {
                _context.Reimbursements.Remove(reimbursement);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Reimbursement deleted successfully!";
            }

            return RedirectToAction(nameof(Index));
        }

        private bool ReimbursementExists(int id)
        {
            return _context.Reimbursements.Any(e => e.ReimbursementId == id);
        }
    }
}
