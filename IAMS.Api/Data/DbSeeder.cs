using IAMS.Api.Models;
using IAMS.Api.Services;
using Microsoft.EntityFrameworkCore;

namespace IAMS.Api.Data;

public class DbSeeder
{
    private readonly ApplicationDbContext _context;
    private readonly PasswordService _passwords;

    public DbSeeder(ApplicationDbContext context, PasswordService passwords)
    {
        _context = context;
        _passwords = passwords;
    }

    public async Task SeedAsync()
    {
        if (await _context.Users.AnyAsync())
        {
            return;
        }

        var admin = CreateUser("System Admin", "admin@iams.com", "Admin@123", UserRole.Admin);
        var teacherUser = CreateUser("Sara Khan", "teacher@iams.com", "Teacher@123", UserRole.Teacher);
        var studentUser = CreateUser("Ali Raza", "student@iams.com", "Student@123", UserRole.Student);

        _context.Users.AddRange(admin, teacherUser, studentUser);
        await _context.SaveChangesAsync();

        var teacher = new Teacher { UserId = teacherUser.Id };
        var student = new Student
        {
            UserId = studentUser.Id,
            RegistrationNumber = $"STU-{studentUser.Id:D4}",
            PhoneNumber = "03001234567"
        };
        _context.Teachers.Add(teacher);
        _context.Students.Add(student);
        await _context.SaveChangesAsync();

        _context.InternshipFields.AddRange(
            new InternshipField
            {
                Name = "Web Development",
                Description = "Build web applications with ASP.NET Core, HTML, CSS, and JavaScript."
            },
            new InternshipField
            {
                Name = "Data Analysis",
                Description = "Work with data, reports, and SQL Server queries."
            });

        _context.Courses.Add(new Course
        {
            Title = "Introduction to ASP.NET Core",
            Description = "Learn controllers, Razor views, and Entity Framework with a guided academy course.",
            TeacherId = teacher.Id,
            IsActive = true
        });

        await _context.SaveChangesAsync();
    }

    private User CreateUser(string name, string email, string password, UserRole role)
    {
        var user = new User
        {
            FullName = name,
            Email = email,
            Role = role,
            PasswordHash = "pending"
        };
        user.PasswordHash = _passwords.Hash(user, password);
        return user;
    }
}
