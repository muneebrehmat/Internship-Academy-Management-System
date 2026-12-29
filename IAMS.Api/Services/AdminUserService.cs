using IAMS.Api.Common;
using IAMS.Api.DTOs;
using IAMS.Api.Interfaces;
using IAMS.Api.Models;

namespace IAMS.Api.Services;

public class AdminUserService : IAdminUserService
{
    private readonly IUserRepository _users;
    private readonly IStudentRepository _students;
    private readonly ITeacherRepository _teachers;
    private readonly PasswordService _passwords;

    public AdminUserService(
        IUserRepository users,
        IStudentRepository students,
        ITeacherRepository teachers,
        PasswordService passwords)
    {
        _users = users;
        _students = students;
        _teachers = teachers;
        _passwords = passwords;
    }

    public async Task<List<StudentListDto>> GetStudentsAsync()
    {
        var students = await _students.GetAllAsync();
        return students.Select(student => new StudentListDto
        {
            StudentId = student.Id,
            UserId = student.UserId,
            FullName = student.User?.FullName ?? "",
            Email = student.User?.Email ?? "",
            RegistrationNumber = student.RegistrationNumber,
            PhoneNumber = student.PhoneNumber,
            IsActive = student.User?.IsActive ?? false
        }).ToList();
    }

    public async Task SetStudentActiveAsync(int studentId, bool isActive, int currentUserId)
    {
        var student = await _students.GetByIdAsync(studentId) ?? throw new AppException("Student was not found.", 404);
        if (student.UserId == currentUserId)
        {
            throw new AppException("You cannot change your own account status.");
        }

        if (student.User == null)
        {
            throw new AppException("Student account was not found.", 404);
        }

        student.User.IsActive = isActive;
        await _students.SaveAsync();
    }

    public async Task<List<TeacherListDto>> GetTeachersAsync()
    {
        var teachers = await _teachers.GetAllAsync();
        return teachers.Select(teacher => new TeacherListDto
        {
            TeacherId = teacher.Id,
            UserId = teacher.UserId,
            FullName = teacher.User?.FullName ?? "",
            Email = teacher.User?.Email ?? "",
            IsActive = teacher.User?.IsActive ?? false
        }).ToList();
    }

    public async Task CreateTeacherAsync(CreateTeacherDto dto)
    {
        PasswordService.ValidatePassword(dto.Password);
        var email = dto.Email.Trim().ToLower();
        if (await _users.EmailExistsAsync(email))
        {
            throw new AppException("This email is already registered.");
        }

        await _users.RunInTransactionAsync(async () =>
        {
            var user = new User
            {
                FullName = dto.FullName.Trim(),
                Email = email,
                Role = UserRole.Teacher,
                PasswordHash = "pending"
            };
            user.PasswordHash = _passwords.Hash(user, dto.Password);
            await _users.AddAsync(user);
            await _users.SaveAsync();

            await _teachers.AddAsync(new Teacher { UserId = user.Id });
            await _teachers.SaveAsync();
        });
    }

    public async Task SetTeacherActiveAsync(int teacherId, bool isActive, int currentUserId)
    {
        var teacher = await _teachers.GetByIdAsync(teacherId) ?? throw new AppException("Teacher was not found.", 404);
        if (teacher.UserId == currentUserId)
        {
            throw new AppException("You cannot change your own account status.");
        }

        if (teacher.User == null)
        {
            throw new AppException("Teacher account was not found.", 404);
        }

        teacher.User.IsActive = isActive;
        await _teachers.SaveAsync();
    }
}
