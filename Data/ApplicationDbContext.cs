using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using HospitalManagement.Models;

namespace HospitalManagement.Data
{
    public class ApplicationDbContext : IdentityDbContext<User>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }
        
        public DbSet<Department> Departments { get; set; }
        public DbSet<Doctor> Doctors { get; set; }
        public DbSet<Patient> Patients { get; set; }
        public DbSet<Appointment> Appointments { get; set; }
        public DbSet<Staff> Staff { get; set; }
        public DbSet<MedicalRecord> MedicalRecords { get; set; }
        public DbSet<Prescription> Prescriptions { get; set; }
        public DbSet<LabResult> LabResults { get; set; }
        public DbSet<PatientDocument> PatientDocuments { get; set; }
        
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            
            // Configure User relationships
            modelBuilder.Entity<User>()
                .HasOne(u => u.Doctor)
                .WithOne()
                .HasForeignKey<User>(u => u.DoctorId)
                .OnDelete(DeleteBehavior.SetNull);
                
            modelBuilder.Entity<User>()
                .HasOne(u => u.Staff)
                .WithOne()
                .HasForeignKey<User>(u => u.StaffId)
                .OnDelete(DeleteBehavior.SetNull);
                
            modelBuilder.Entity<User>()
                .HasOne(u => u.Patient)
                .WithOne(p => p.User)
                .HasForeignKey<User>(u => u.PatientId)
                .OnDelete(DeleteBehavior.SetNull);
            
            // Configure relationships
            modelBuilder.Entity<Doctor>()
                .HasOne(d => d.Department)
                .WithMany(dept => dept.Doctors)
                .HasForeignKey(d => d.DepartmentId)
                .OnDelete(DeleteBehavior.Restrict);
                
            modelBuilder.Entity<Patient>()
                .HasOne(p => p.Department)
                .WithMany(dept => dept.Patients)
                .HasForeignKey(p => p.DepartmentId)
                .OnDelete(DeleteBehavior.SetNull);
                
            modelBuilder.Entity<Appointment>()
                .HasOne(a => a.Patient)
                .WithMany(p => p.Appointments)
                .HasForeignKey(a => a.PatientId)
                .OnDelete(DeleteBehavior.NoAction);
                
            modelBuilder.Entity<Appointment>()
                .HasOne(a => a.Doctor)
                .WithMany(d => d.Appointments)
                .HasForeignKey(a => a.DoctorId)
                .OnDelete(DeleteBehavior.Restrict);
                
            modelBuilder.Entity<Staff>()
                .HasOne(s => s.Department)
                .WithMany()
                .HasForeignKey(s => s.DepartmentId)
                .OnDelete(DeleteBehavior.Restrict);
                
            // Configure MedicalRecord relationships
            modelBuilder.Entity<MedicalRecord>()
                .HasOne(mr => mr.Patient)
                .WithMany()
                .HasForeignKey(mr => mr.PatientId)
                .OnDelete(DeleteBehavior.NoAction);
                
            modelBuilder.Entity<MedicalRecord>()
                .HasOne(mr => mr.Doctor)
                .WithMany()
                .HasForeignKey(mr => mr.DoctorId)
                .OnDelete(DeleteBehavior.Restrict);
                
            modelBuilder.Entity<MedicalRecord>()
                .HasOne(mr => mr.Appointment)
                .WithMany()
                .HasForeignKey(mr => mr.AppointmentId)
                .OnDelete(DeleteBehavior.SetNull);
                
            // Configure Prescription relationships
            modelBuilder.Entity<Prescription>()
                .HasOne(p => p.MedicalRecord)
                .WithMany(mr => mr.Prescriptions)
                .HasForeignKey(p => p.MedicalRecordId)
                .OnDelete(DeleteBehavior.Cascade);
                
            modelBuilder.Entity<Prescription>()
                .HasOne(p => p.Patient)
                .WithMany()
                .HasForeignKey(p => p.PatientId)
                .OnDelete(DeleteBehavior.Restrict);
                
            modelBuilder.Entity<Prescription>()
                .HasOne(p => p.Doctor)
                .WithMany()
                .HasForeignKey(p => p.DoctorId)
                .OnDelete(DeleteBehavior.Restrict);
                
            // Configure LabResult relationships
            modelBuilder.Entity<LabResult>()
                .HasOne(lr => lr.MedicalRecord)
                .WithMany(mr => mr.LabResults)
                .HasForeignKey(lr => lr.MedicalRecordId)
                .OnDelete(DeleteBehavior.Cascade);
                
            modelBuilder.Entity<LabResult>()
                .HasOne(lr => lr.Patient)
                .WithMany()
                .HasForeignKey(lr => lr.PatientId)
                .OnDelete(DeleteBehavior.Restrict);
                
            modelBuilder.Entity<LabResult>()
                .HasOne(lr => lr.Doctor)
                .WithMany()
                .HasForeignKey(lr => lr.DoctorId)
                .OnDelete(DeleteBehavior.Restrict);
                
            // Configure unique constraints
            modelBuilder.Entity<Doctor>()
                .HasIndex(d => d.Email)
                .IsUnique();
                
            modelBuilder.Entity<Doctor>()
                .HasIndex(d => d.LicenseNumber)
                .IsUnique();
                
            modelBuilder.Entity<Patient>()
                .HasIndex(p => p.Email)
                .IsUnique();
                
            modelBuilder.Entity<Staff>()
                .HasIndex(s => s.Email)
                .IsUnique();
                
            modelBuilder.Entity<Staff>()
                .HasIndex(s => s.EmployeeId)
                .IsUnique();
                
            // Seed data
            SeedData(modelBuilder);
        }
        
        private void SeedData(ModelBuilder modelBuilder)
        {
            // Seed Departments
            modelBuilder.Entity<Department>().HasData(
                new Department { Id = 1, Name = "Cardiology", Description = "Heart and cardiovascular system", Location = "Building A, Floor 2", CreatedDate = new DateTime(2024, 1, 1) },
                new Department { Id = 2, Name = "Neurology", Description = "Brain and nervous system", Location = "Building B, Floor 3", CreatedDate = new DateTime(2024, 1, 1) },
                new Department { Id = 3, Name = "Orthopedics", Description = "Bones, joints, and muscles", Location = "Building A, Floor 1", CreatedDate = new DateTime(2024, 1, 1) },
                new Department { Id = 4, Name = "Pediatrics", Description = "Children's health", Location = "Building C, Floor 1", CreatedDate = new DateTime(2024, 1, 1) },
                new Department { Id = 5, Name = "Emergency", Description = "Emergency and trauma care", Location = "Building A, Ground Floor", CreatedDate = new DateTime(2024, 1, 1) }
            );
        }
    }
}