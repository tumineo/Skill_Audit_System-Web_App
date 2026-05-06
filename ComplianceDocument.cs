namespace SkillsAuditSystem.Models
{
    public class ComplianceDocument
    {
        public string Id { get; set; } = string.Empty;
        public string EmployeeId { get; set; } = string.Empty;// Foreign key
        public string DocumentName { get; set; } = string.Empty;
        public string EmployeeName { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty; // e.g., Certification, Policy Agreement
        public DateTime UploadedDate { get; set; }
        public string Status { get; set; } = "Pending"; // e.g., Pending, Verified, Rejected
    }
}