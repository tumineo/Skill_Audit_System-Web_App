using Microsoft.AspNetCore.Mvc;
using FirebaseAdmin.Auth;  // For VerifyIdTokenAsync
using Firebase.Database;
using Firebase.Database.Query;
using SkillsAuditSystem.Models;
using Microsoft.AspNetCore.Http;
using System.Linq;

namespace SkillsAuditSystem.Controllers
{
    public class HomeController : Controller
    {
        private readonly FirebaseClient _firebaseClient;


        public HomeController(FirebaseClient firebaseClient)
        {
            _firebaseClient = firebaseClient;
        }

        public IActionResult Login()
        {
            return View();
        }

        // New: Server endpoint to verify token from client JS
        [HttpPost]
        public async Task<IActionResult> VerifyToken([FromBody] TokenModel model)
        {
            try
            {
                var decoded = await FirebaseAuth.DefaultInstance.VerifyIdTokenAsync(model.Token);
                if (string.IsNullOrEmpty(decoded.Uid))
                    return BadRequest("Invalid token");

                HttpContext.Session.SetString("FirebaseToken", model.Token);  // Store for session
                return Ok(new { Success = true, UserId = decoded.Uid });
            }
            catch (Exception ex)
            {
                return BadRequest("Token verification failed: " + ex.Message);
            }
        }

        public async Task<IActionResult> Index()
        {
            var token = HttpContext.Session.GetString("FirebaseToken");
            if (string.IsNullOrEmpty(token))
            {
                return RedirectToAction("Login");
            }

            try
            {
                var decoded = await FirebaseAuth.DefaultInstance.VerifyIdTokenAsync(token);
                if (string.IsNullOrEmpty(decoded.Uid))
                    return RedirectToAction("Login");
            }
            catch (Exception ex)
            {
                ViewBag.Error = "Token error: " + ex.Message;
                return View("Login");
            }

            // Dashboard stats from Firebase
            try
            {
                var allEmployees = (await _firebaseClient.Child("employees").OnceAsync<Employee>()).Select(item => item.Object).ToList();
                var totalEmployees = allEmployees.Count;

                var allTrainings = (await _firebaseClient.Child("trainings").OnceAsync<TrainingRecord>()).Select(item => item.Object).ToList();
                var pendingTrainings = allTrainings.Where(t => t.Status == "Pending").Count();

                var allProfiles = (await _firebaseClient.Child("profile-updates").OnceAsync<ProfileUpdate>()).Select(item => item.Object).ToList();
                var pendingProfiles = allProfiles.Where(p => p.Status == "Pending").Count();

                var allDocs = (await _firebaseClient.Child("compliance-documents").OnceAsync<ComplianceDocument>()).Select(item => item.Object).ToList();
                var pendingDocs = allDocs.Where(d => d.Status == "Pending").Count();

                ViewBag.TotalEmployees = totalEmployees;
                ViewBag.PendingTrainings = pendingTrainings;
                ViewBag.PendingProfiles = pendingProfiles;
                ViewBag.PendingDocs = pendingDocs;

                ViewBag.RecentActivities = allTrainings
                    .OrderByDescending(t => t.CompletedDate ?? DateTime.MinValue)
                    .Take(4)
                    .ToList();
            }
            catch (Exception ex)
            {
                ViewBag.Error = "Data fetch error: " + ex.Message;  // Shows on dashboard
                                                                    // Fallback to empty
                ViewBag.TotalEmployees = 0;
                ViewBag.PendingTrainings = 0;
                ViewBag.PendingProfiles = 0;
                ViewBag.PendingDocs = 0;
                ViewBag.RecentActivities = new List<TrainingRecord>();
            }

            return View();
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }

    }

    // Helper for token JSON
    public class TokenModel
    {
        public string Token { get; set; } = string.Empty;
    }

}