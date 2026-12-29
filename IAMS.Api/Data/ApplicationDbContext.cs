using IAMS.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace IAMS.Api.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();
    public DbSet<Student> Students => Set<Student>();
    public DbSet<Teacher> Teachers => Set<Teacher>();
    public DbSet<InternshipField> InternshipFields => Set<InternshipField>();
    public DbSet<InternshipApplication> InternshipApplications => Set<InternshipApplication>();
    public DbSet<InternshipTask> InternshipTasks => Set<InternshipTask>();
    public DbSet<TaskSubmission> TaskSubmissions => Set<TaskSubmission>();
    public DbSet<InternshipCertificate> InternshipCertificates => Set<InternshipCertificate>();
    public DbSet<Course> Courses => Set<Course>();
    public DbSet<CourseEnrollment> CourseEnrollments => Set<CourseEnrollment>();
    public DbSet<Lecture> Lectures => Set<Lecture>();
    public DbSet<CourseAssignment> CourseAssignments => Set<CourseAssignment>();
    public DbSet<AssignmentSubmission> AssignmentSubmissions => Set<AssignmentSubmission>();
    public DbSet<CourseResult> CourseResults => Set<CourseResult>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>().Property(u => u.Role).HasConversion<string>().HasMaxLength(20);
        modelBuilder.Entity<InternshipApplication>().Property(a => a.Status).HasConversion<string>().HasMaxLength(20);
        modelBuilder.Entity<InternshipTask>().Property(t => t.Status).HasConversion<string>().HasMaxLength(20);
        modelBuilder.Entity<TaskSubmission>().Property(s => s.Status).HasConversion<string>().HasMaxLength(20);
        modelBuilder.Entity<CourseEnrollment>().Property(e => e.Status).HasConversion<string>().HasMaxLength(20);

        modelBuilder.Entity<User>().HasIndex(u => u.Email).IsUnique();
        modelBuilder.Entity<Student>().HasIndex(s => s.RegistrationNumber).IsUnique();
        modelBuilder.Entity<InternshipCertificate>().HasIndex(c => c.InternshipCode).IsUnique();
        modelBuilder.Entity<AssignmentSubmission>()
            .HasIndex(s => new { s.CourseAssignmentId, s.StudentId })
            .IsUnique();

        modelBuilder.Entity<CourseResult>().Property(r => r.Marks).HasPrecision(5, 2);

        modelBuilder.Entity<User>()
            .HasOne(u => u.Student)
            .WithOne(s => s.User)
            .HasForeignKey<Student>(s => s.UserId);

        modelBuilder.Entity<User>()
            .HasOne(u => u.Teacher)
            .WithOne(t => t.User)
            .HasForeignKey<Teacher>(t => t.UserId);

        modelBuilder.Entity<InternshipApplication>()
            .HasOne(a => a.Certificate)
            .WithOne(c => c.InternshipApplication)
            .HasForeignKey<InternshipCertificate>(c => c.InternshipApplicationId);

        modelBuilder.Entity<CourseEnrollment>()
            .HasOne(e => e.Result)
            .WithOne(r => r.CourseEnrollment)
            .HasForeignKey<CourseResult>(r => r.CourseEnrollmentId);

        modelBuilder.Entity<Course>()
            .HasOne(c => c.Teacher)
            .WithMany(t => t.Courses)
            .HasForeignKey(c => c.TeacherId)
            .IsRequired(false);

        foreach (var foreignKey in modelBuilder.Model.GetEntityTypes().SelectMany(entity => entity.GetForeignKeys()))
        {
            foreignKey.DeleteBehavior = DeleteBehavior.Restrict;
        }
    }
}
