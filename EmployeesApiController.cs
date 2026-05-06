using Microsoft.AspNetCore.Mvc;
using FirebaseAdmin.Auth;
using Firebase.Database;
using Firebase.Database.Query;
using SkillsAuditSystem.Models;
using System.Linq;  // For LINQ filtering

[ApiController]
[Route("api/employee")]
public class EmployeeApiController : ControllerBase
{
    private readonly FirebaseClient _firebaseClient;

    public EmployeeApiController(FirebaseClient firebaseClient)
    {
        _firebaseClient = firebaseClient;
    }

    // GET /api/employee/dashboard - Mobile calls for summary
    [HttpGet("dashboard")]
    public async Task<IActionResult> GetDashboardSummary()
    {
        var token = Request.Headers["Authorization"].ToString().Replace("Bearer ", "");
        if (string.IsNullOrEmpty(token))
            return Unauthorized();

        try
        {
            var decoded = await FirebaseAuth.DefaultInstance.VerifyIdTokenAsync(token);
            var userId = decoded.Uid;

            // Fetch all trainings, then filter in code (no predicate in OnceAsync)
            var allTrainings = (await _firebaseClient
                .Child($"users/{userId}/trainings")
                .OnceAsync<TrainingRecord>())
                .Select(item => item.Object).ToList();

            var overdueTrainings = allTrainings
                .Where(t => t.Status == "pending" && t.DueDate < DateTime.UtcNow)
                .Count();  // LINQ filter after fetch

            var complianceStatus = "Compliant";  // Add logic if needed (e.g., query docs)

            return Ok(new { OverdueTrainings = overdueTrainings, ComplianceStatus = complianceStatus });
        }
        catch
        {
            return Unauthorized();
        }
    }

    // GET /api/employee/trainings - List trainings
    [HttpGet("trainings")]
    public async Task<IActionResult> GetTrainings()
    {
        var token = Request.Headers["Authorization"].ToString().Replace("Bearer ", "");
        if (string.IsNullOrEmpty(token)) return Unauthorized();

        try
        {
            await FirebaseAuth.DefaultInstance.VerifyIdTokenAsync(token);  // Validate

            // Fetch all trainings (use string FirebaseId if needed)
            var trainings = (await _firebaseClient.Child("trainings").OnceAsync<TrainingRecord>())
                .Select(item => item.Object).ToList();
            return Ok(trainings);
        }
        catch
        {
            return Unauthorized();
        }
    }

    // POST /api/employee/profile-update - Submit update
    [HttpPost("profile-update")]
    public async Task<IActionResult> SubmitProfileUpdate([FromBody] ProfileUpdate update)
    {
        var token = Request.Headers["Authorization"].ToString().Replace("Bearer ", "");
        if (string.IsNullOrEmpty(token)) return Unauthorized();

        try
        {
            var decoded = await FirebaseAuth.DefaultInstance.VerifyIdTokenAsync(token);
            update.EmployeeId = decoded.Uid;  // Use string UID
            update.Status = "Pending";

            await _firebaseClient.Child("profile-updates").PostAsync(update);
            return Ok("Update submitted for review");
        }
        catch
        {
            return Unauthorized();
        }
    }

    // Add for documents (use Firebase Storage URL)
}