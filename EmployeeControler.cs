using Microsoft.AspNetCore.Mvc;
using Firebase.Database;
using Firebase.Database.Query;
using SkillsAuditSystem.Models;
using System.Linq;
using FirebaseAdmin.Auth;
using Microsoft.Extensions.DependencyInjection;
using System;

namespace SkillsAuditSystem.Controllers
{
    public class EmployeeController : Controller
    {
        private readonly FirebaseClient _firebaseClient;

        public EmployeeController(FirebaseClient firebaseClient)
        {
            _firebaseClient = firebaseClient;
        }

        // GET: List all employees from Firebase
        public async Task<IActionResult> Index()
        {
            try
            {
                var employees = (await _firebaseClient.Child("employees").OnceAsync<Employee>())
                    .Select(item => item.Object).ToList();
                return View(employees);
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Failed to load employees: " + ex.Message;
                return View(new List<Employee>());
            }
        }

        // GET: Show Add form
        public IActionResult Add()
        {
            ViewBag.Departments = new[] { "HR", "Operations", "IT", "Finance" };
            return View();
        }

        // POST: Add new employee to Firebase and send email
        [HttpPost]
        public async Task<IActionResult> Add(Employee employee)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    // Create Firebase user
                    var createdUser = await FirebaseAuth.DefaultInstance.CreateUserAsync(new UserRecordArgs
                    {
                        Email = employee.Email,
                        DisplayName = employee.Name
                    });

                    // Generate temp password and code
                    var tempPassword = GenerateTempPassword();
                    var verificationCode = GenerateVerificationCode();

                    // Update the user with temp password
                    var args = new UserRecordArgs
                    {
                        Uid = createdUser.Uid,
                        Password = tempPassword
                    };

                    await FirebaseAuth.DefaultInstance.UpdateUserAsync(args);

                    // Store temp details in Firebase DB (for mobile verification)
                    await _firebaseClient.Child("temp-credentials").Child(createdUser.Uid).PutAsync(new
                    {
                        Email = employee.Email,
                        TempPassword = tempPassword,
                        VerificationCode = verificationCode,
                        Expires = DateTime.UtcNow.AddHours(24).ToString("O")
                    });

                    // Send welcome email automatically
                    var emailService = HttpContext.RequestServices.GetRequiredService<EmailService>();
                    await emailService.SendWelcomeEmailAsync(employee.Email, verificationCode, tempPassword);

                    // Save employee to Firebase with UID as Id
                    employee.Id = createdUser.Uid;
                    await _firebaseClient.Child("employees").PostAsync(employee);

                    TempData["Success"] = "Employee added and welcome email sent!";
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    TempData["Error"] = "Add failed: " + ex.Message;
                }
            }
            ViewBag.Departments = new[] { "HR", "Operations", "IT", "Finance" };
            return View(employee);
        }

        // GET: Show Edit form
        public async Task<IActionResult> Edit(string id)
        {
            try
            {
                var allEmployees = (await _firebaseClient.Child("employees").OnceAsync<Employee>())
                    .Select(item => item.Object).ToList();
                var employee = allEmployees.FirstOrDefault(e => e.Id == id);
                if (employee == null) return NotFound();
                ViewBag.Departments = new[] { "HR", "Operations", "IT", "Finance" };
                return View(employee);
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Edit failed: " + ex.Message;
                return NotFound();
            }
        }

        // POST: Update employee in Firebase
        [HttpPost]
        public async Task<IActionResult> Edit(string id, Employee employee)
        {
            if (id != employee.Id) return NotFound();
            if (ModelState.IsValid)
            {
                try
                {
                    await _firebaseClient.Child("employees").Child(id).PutAsync(employee);
                    TempData["Success"] = "Employee updated successfully!";
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    TempData["Error"] = "Update failed: " + ex.Message;
                }
            }
            ViewBag.Departments = new[] { "HR", "Operations", "IT", "Finance" };
            return View(employee);
        }

        // GET: Show delete confirmation
        public async Task<IActionResult> Delete(string id)
        {
            try
            {
                var allEmployees = (await _firebaseClient.Child("employees").OnceAsync<Employee>())
                    .Select(item => item.Object).ToList();
                var employee = allEmployees.FirstOrDefault(e => e.Id == id);
                if (employee == null) return NotFound();
                return View(employee);
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Delete confirmation failed: " + ex.Message;
                return NotFound();
            }
        }

        // POST: Delete confirmed employee from Firebase
        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(string id)
        {
            try
            {
                await _firebaseClient.Child("employees").Child(id).DeleteAsync();
                TempData["Success"] = "Employee deleted successfully!";
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Delete failed: " + ex.Message;
            }
            return RedirectToAction(nameof(Index));
        }

        // Helper: Generate random temp password
        private string GenerateTempPassword()
        {
            const int length = 12;

            const string upper = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
            const string lower = "abcdefghijklmnopqrstuvwxyz";
            const string digits = "0123456789";
            const string symbols = "!@#$%^&*()-_=+<>?";

            var random = new Random();

            // Ensure password has at least one of each
            var passwordChars = new List<char>
    {
                upper[random.Next(upper.Length)],
                lower[random.Next(lower.Length)],
                digits[random.Next(digits.Length)],
                symbols[random.Next(symbols.Length)]
    };

            // Fill the rest randomly from all categories
            string allChars = upper + lower + digits + symbols;
            for (int i = passwordChars.Count; i < length; i++)
            {
                passwordChars.Add(allChars[random.Next(allChars.Length)]);
            }

            // Shuffle to randomize character order
            return new string(passwordChars.OrderBy(_ => random.Next()).ToArray());
        }

        // Helper: Generate 6-digit verification code
        private string GenerateVerificationCode()
        {
            var random = new Random();
            return random.Next(100000, 999999).ToString();
        }
    }
}