namespace SkillsAuditSystem.Models
{
    public class Employee
    {
        public Employee() { }  // Add this line
        public string FirebaseId { get; set; } = string.Empty;  // New: Firebase key
        public string Id { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Department { get; set; } = string.Empty;
        public string Position { get; set; } = string.Empty;
        public string Status { get; set; } = "Active";
    }
}