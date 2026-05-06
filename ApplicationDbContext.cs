using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Reflection.Emit;

namespace SkillsAuditSystem.Models
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
            Database.EnsureCreated();  // Forces seed on init
        }

        public DbSet<Employee> Employees { get; set; }
        public DbSet<TrainingRecord> TrainingRecords { get; set; }
        public DbSet<ProfileUpdate> ProfileUpdates { get; set; }
        public DbSet<ComplianceDocument> ComplianceDocuments { get; set; }
        
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Seed sample data matching the HTML
            modelBuilder.Entity<Employee>().HasData(
                new Employee { Id = "1", Name = "Skhanyiso Nkosi", Email = "Skhanyiso.Nkosi@company.com", Department = "Operations", Position = "Manager", Status = "Active" },
                new Employee { Id = "2", Name = "Kwanele Qungamehlo", Email = "Kwanele.Qungamehlo@company.com", Department = "HR", Position = "Recruiter", Status = "Active" },
                new Employee { Id = "3", Name = "Cebo Nkabinde", Email = "Cebo.Nkabinde@company.com", Department = "IT", Position = "Developer", Status = "Active" },
                new Employee { Id = "4", Name = "Eshley Ramatlou", Email = "Eshley.Ramatlou@company.com", Department = "Finance", Position = "Accountant", Status = "On Leave" },
                new Employee { Id = "5", Name = "Jabulani Dube", Email = "Jabulani.Dube@company.com", Department = "HR", Position = "Assistant", Status = "Active" }
            );

            modelBuilder.Entity<TrainingRecord>().HasData(
                new TrainingRecord { Id = "1", EmployeeId = "1", TrainingName = "Safety Training", AssignedDate = DateTime.Now.AddDays(-1), CompletedDate = DateTime.Now, Status = "Pending", Score = 92 },
                new TrainingRecord { Id = "2", EmployeeId = "2", TrainingName = "Cybersecurity Awareness", AssignedDate = DateTime.Now.AddDays(-2), CompletedDate = DateTime.Now.AddDays(-1), Status = "Pending", Score = 78 },
                new TrainingRecord { Id = "3", EmployeeId = "3", TrainingName = "HIPAA Compliance", AssignedDate = new DateTime(2023, 8, 1), CompletedDate = new DateTime(2023, 8, 5), Status = "Approved" }
            );

            modelBuilder.Entity<ProfileUpdate>().HasData(
                new ProfileUpdate { Id = 1, EmployeeId = "5", EmployeeName = "Jabulani Dube", UpdatedField = "Contact Information", PreviousValue = "(+27) 723-4567", NewValue = "(+27) 765-4321", SubmittedDate = DateTime.Now, Status = "Pending" },
                new ProfileUpdate { Id = 2, EmployeeId = "5", EmployeeName = "Aphiwe Jali", UpdatedField = "Position Title", PreviousValue = "Old Title", NewValue = "New Title", SubmittedDate = DateTime.Now.AddDays(-1), Status = "Pending" }
            );

            modelBuilder.Entity<ComplianceDocument>().HasData(
                new ComplianceDocument { Id = "1", EmployeeId = "1", DocumentName = "Safety Certificate - Skhanyiso", EmployeeName = "Skhanyiso Nkosi", Type = "Certification", UploadedDate = DateTime.Now, Status = "Pending" },
                new ComplianceDocument { Id = "2", EmployeeId = "2", DocumentName = "HIPAA Compliance - Kwanele", EmployeeName = "Kwanele Qungamehlo", Type = "Policy Agreement", UploadedDate = DateTime.Now.AddDays(-1), Status = "Pending" }
            );

            // Configure relationships
            modelBuilder.Entity<TrainingRecord>().HasOne(t => t.Employee).WithMany().HasForeignKey(t => t.EmployeeId);
            modelBuilder.Entity<ProfileUpdate>().HasOne<Employee>().WithMany().HasForeignKey(p => p.EmployeeId);
            modelBuilder.Entity<ComplianceDocument>().HasOne<Employee>().WithMany().HasForeignKey(c => c.EmployeeId);

            base.OnModelCreating(modelBuilder);
        }
    }
}