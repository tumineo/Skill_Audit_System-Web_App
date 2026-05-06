using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SkillsAuditSystem.Models;

namespace SkillsAuditSystem.Controllers
{
    public class ProfileController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ProfileController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Show pending and approved updates
        public async Task<IActionResult> Index()
        {
            var pending = await _context.ProfileUpdates
                .Where(p => p.Status == "Pending")
                .ToListAsync();
            ViewBag.PendingUpdates = pending;

            var approved = await _context.ProfileUpdates
                .Where(p => p.Status == "Approved")
                .OrderByDescending(p => p.SubmittedDate)
                .Take(5)  // Show recent 5
                .ToListAsync();
            ViewBag.RecentlyApproved = approved;

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Approve(int id, string comments = "")
        {
            var update = await _context.ProfileUpdates.FindAsync(id);
            if (update != null)
            {
                update.Status = "Approved";
                // Save comments if you add a Comments property to model later
                await _context.SaveChangesAsync();
            }
            TempData["Success"] = "Profile update approved!";
            return RedirectToAction(nameof(Index));
        }

        // POST: Reject update
        [HttpPost]
        public async Task<IActionResult> Reject(int id)
        {
            var update = await _context.ProfileUpdates.FindAsync(id);
            if (update != null)
            {
                update.Status = "Rejected";
                await _context.SaveChangesAsync();
            }
            TempData["Error"] = "Profile update rejected.";
            return RedirectToAction(nameof(Index));
        }

        // GET: Review details (for modal or page)
        public async Task<IActionResult> Review(int id)
        {
            var update = await _context.ProfileUpdates.FindAsync(id);
            if (update == null) return NotFound();
            return View(update);
        }

        // POST: Submit a new update (for testing—call from employee side later)
        [HttpPost]
        public async Task<IActionResult> SubmitUpdate(string employeeName, string updatedField, string previousValue, string newValue)
        {
            if (!string.IsNullOrEmpty(employeeName) && !string.IsNullOrEmpty(updatedField))
            {
                _context.ProfileUpdates.Add(new ProfileUpdate
                {
                    EmployeeName = employeeName,
                    UpdatedField = updatedField,
                    PreviousValue = previousValue ?? "Old Value",
                    NewValue = newValue ?? "New Value",
                    SubmittedDate = DateTime.Now,
                    Status = "Pending"
                });
                await _context.SaveChangesAsync();
                TempData["Success"] = "Profile update submitted for review!";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}