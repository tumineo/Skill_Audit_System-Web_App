namespace SkillsAuditSystem.Models
{
    public class ProfileUpdate
    {
        public int Id { get; set; }
        public string EmployeeId { get; set; } = string.Empty; // Foreign key
        public string EmployeeName { get; set; } = string.Empty;
        public string UpdatedField { get; set; } = string.Empty;
        public string PreviousValue { get; set; } = string.Empty;
        public string NewValue { get; set; } = string.Empty;
        public DateTime SubmittedDate { get; set; }
        public string Status { get; set; } = "Pending"; // e.g., Pending, Approved, Rejected
    }
}