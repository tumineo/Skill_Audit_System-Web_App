using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SkillsAuditSystem.Models;

namespace SkillsAuditSystem.Controllers
{
    public class ComplianceController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ComplianceController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Show pending and verified documents
        public async Task<IActionResult> Index()
        {
            var pending = await _context.ComplianceDocuments
                .Where(d => d.Status == "Pending")
                .ToListAsync();
            ViewBag.PendingDocuments = pending;

            var verified = await _context.ComplianceDocuments
                .Where(d => d.Status == "Verified")
                .OrderByDescending(d => d.UploadedDate)
                .Take(5)  // Show recent 5
                .ToListAsync();
            ViewBag.VerifiedDocuments = verified;

            return View();
        }

        // POST: Verify document
        [HttpPost]
        public async Task<IActionResult> Verify(int id)
        {
            var doc = await _context.ComplianceDocuments.FindAsync(id);
            if (doc != null)
            {
                doc.Status = "Verified";
                await _context.SaveChangesAsync();
            }
            TempData["Success"] = "Document verified!";
            return RedirectToAction(nameof(Index));
        }

        // POST: Reject document
        [HttpPost]
        public async Task<IActionResult> Reject(int id)
        {
            var doc = await _context.ComplianceDocuments.FindAsync(id);
            if (doc != null)
            {
                doc.Status = "Rejected";
                await _context.SaveChangesAsync();
            }
            TempData["Error"] = "Document rejected.";
            return RedirectToAction(nameof(Index));
        }

        // GET: View document details
        public async Task<IActionResult> View(int id)
        {
            var doc = await _context.ComplianceDocuments.FindAsync(id);
            if (doc == null) return NotFound();
            return View(doc);
        }

        // POST: Upload new document (for testing—call from employee side later)
        [HttpPost]
        public async Task<IActionResult> UploadDocument(string employeeName, string documentName, string type)
        {
            if (!string.IsNullOrEmpty(employeeName) && !string.IsNullOrEmpty(documentName))
            {
                _context.ComplianceDocuments.Add(new ComplianceDocument
                {
                    DocumentName = documentName,
                    EmployeeName = employeeName,
                    Type = type ?? "Certification",
                    UploadedDate = DateTime.Now,
                    Status = "Pending"
                });
                await _context.SaveChangesAsync();
                TempData["Success"] = "Document uploaded for verification!";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}