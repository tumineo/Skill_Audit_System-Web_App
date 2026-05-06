using Microsoft.AspNetCore.Mvc;
using Firebase.Database;
using Firebase.Database.Query;
using SkillsAuditSystem.Models;
using System.Linq;

namespace SkillsAuditSystem.Controllers
{
    public class TrainingController : Controller
    {
        private readonly FirebaseClient _firebaseClient;

        public TrainingController(FirebaseClient firebaseClient)
        {
            _firebaseClient = firebaseClient;
        }

        public async Task<IActionResult> Index()
        {
            ViewBag.Employees = (await _firebaseClient.Child("employees").OnceAsync<Employee>())
                .Select(item => item.Object).ToList();
            ViewBag.Trainings = new[] { "Safety Training", "Cybersecurity Awareness", "HIPAA Compliance", "Workplace Ethics" };

            var allTrainings = (await _firebaseClient.Child("trainings").OnceAsync<TrainingRecord>())
                .Select(item => item.Object).ToList();
            var pending = allTrainings.Where(t => t.Status == "Pending").ToList();
            ViewBag.PendingApprovals = pending;

            ViewBag.TrainingHistory = allTrainings;

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Assign(int[] selectedEmployees, string trainingProgram, DateTime? dueDate)
        {
            if (selectedEmployees == null || selectedEmployees.Length == 0)
            {
                TempData["Error"] = "Please select at least one employee.";
                return RedirectToAction(nameof(Index));
            }
            if (string.IsNullOrEmpty(trainingProgram))
            {
                TempData["Error"] = "Please select a training program.";
                return RedirectToAction(nameof(Index));
            }

            int addedCount = 0;
            foreach (var empId in selectedEmployees)
            {
                var training = new TrainingRecord
                {
                    EmployeeId = empId.ToString(),  // Convert int to string for Firebase
                    TrainingName = trainingProgram,
                    AssignedDate = DateTime.Now,
                    CompletedDate = null,
                    Status = "Assigned"
                };
                await _firebaseClient.Child("trainings").PostAsync(training);
                addedCount++;
            }

            TempData["Success"] = $"{addedCount} training(s) assigned successfully!";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> Approve(string id)  // String ID for Firebase
        {
            var allTrainings = (await _firebaseClient.Child("trainings").OnceAsync<TrainingRecord>())
                .Select(item => item.Object).ToList();
            var training = allTrainings.FirstOrDefault(t => t.Id == id);  // LINQ filter (string comparison)
            if (training != null)
            {
                training.Status = "Approved";
                await _firebaseClient.Child("trainings").Child(id).PutAsync(training);  // Update by ID
            }
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> Reject(string id)  // String ID
        {
            var allTrainings = (await _firebaseClient.Child("trainings").OnceAsync<TrainingRecord>())
                .Select(item => item.Object).ToList();
            var training = allTrainings.FirstOrDefault(t => t.Id == id);
            if (training != null)
            {
                training.Status = "Rejected";
                await _firebaseClient.Child("trainings").Child(id).PutAsync(training);
            }
            return RedirectToAction(nameof(Index));
        }

        // GET: View details
        public async Task<IActionResult> Details(string id)  // String ID
        {
            var allTrainings = (await _firebaseClient.Child("trainings").OnceAsync<TrainingRecord>())
                .Select(item => item.Object).ToList();
            var training = allTrainings.FirstOrDefault(t => t.Id == id);  // Fixed: string comparison
            if (training == null) return NotFound();
            return View(training);
        }
    }
}