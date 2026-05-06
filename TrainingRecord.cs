namespace SkillsAuditSystem.Models
{
    public class TrainingRecord
    {
        public string Id { get; set; } = string.Empty;
        public string EmployeeId { get; set; } = string.Empty; // Foreign key to Employee
        public Employee? Employee { get; set; } // Navigation property
        public string TrainingName { get; set; } = string.Empty;
        public DateTime AssignedDate { get; set; }
        public DateTime? CompletedDate { get; set; }
        public string Status { get; set; } = "Pending"; // e.g., Pending, Approved, Rejected
        public int? Score { get; set; }
        public DateTime DueDate { get; internal set; }
    }
}