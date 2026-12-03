using Microsoft.EntityFrameworkCore;
using RIS.Desktop.Models;

namespace RIS.Desktop.Data;

public class RisDbContext : DbContext
{
    public DbSet<User> Users => Set<User>();
    public DbSet<Patient> Patients => Set<Patient>();
    public DbSet<Department> Departments => Set<Department>();
    public DbSet<Modality> Modalities => Set<Modality>();
    public DbSet<ExamItem> ExamItems => Set<ExamItem>();
    public DbSet<Exam> Exams => Set<Exam>();
    public DbSet<Report> Reports => Set<Report>();
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        base.OnConfiguring(optionsBuilder);
        DbConfig.UseProvider(optionsBuilder);
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<User>(e => e.HasIndex(x => x.Username).IsUnique());

        modelBuilder.Entity<Patient>(e =>
        {
            e.HasIndex(x => x.PatientNo).IsUnique();
            e.HasIndex(x => x.IdCard);
            e.HasIndex(x => x.Name);
        });

        modelBuilder.Entity<Department>(e => e.HasIndex(x => x.Code).IsUnique());
        modelBuilder.Entity<Modality>(e => e.HasIndex(x => x.Code).IsUnique());
        modelBuilder.Entity<ExamItem>(e => e.HasIndex(x => x.Code).IsUnique());

        modelBuilder.Entity<Exam>(e =>
        {
            e.HasIndex(x => x.ExamNo).IsUnique();
            e.HasIndex(x => x.StudyInstanceUid);
            e.HasIndex(x => x.Status);
            e.HasIndex(x => x.PatientId);
        });

        modelBuilder.Entity<Report>(e =>
        {
            e.HasIndex(x => x.ExamId).IsUnique();
            e.HasIndex(x => x.Status);
        });
    }
}
