using IAMS.Api.Common;
using IAMS.Api.DTOs;
using IAMS.Api.Interfaces;
using IAMS.Api.Models;

namespace IAMS.Api.Services;

public class AuthService : IAuthService
{
    private readonly IUserRepository _users;
    private readonly IStudentRepository _students;
    private readonly PasswordService _passwords;
    private readonly JwtTokenService _tokens;

    public AuthService(
        IUserRepository users,
        IStudentRepository students,
        PasswordService passwords,
        JwtTokenService tokens)
    {
        _users = users;
        _students = students;
        _passwords = passwords;
        _tokens = tokens;
    }

    public async Task<AuthResponseDto> RegisterStudentAsync(RegisterDto dto)
    {
        PasswordService.ValidatePassword(dto.Password);
        var email = dto.Email.Trim().ToLower();

        if (await _users.EmailExistsAsync(email))
        {
            throw new AppException("This email is already registered.");
        }

        AuthResponseDto? response = null;

        await _users.RunInTransactionAsync(async () =>
        {
            var user = new User
            {
                FullName = dto.FullName.Trim(),
                Email = email,
                Role = UserRole.Student,
                PasswordHash = "pending"
            };
            user.PasswordHash = _passwords.Hash(user, dto.Password);
            await _users.AddAsync(user);
            await _users.SaveAsync();

            var student = new Student
            {
                UserId = user.Id,
                RegistrationNumber = $"STU-{user.Id:D4}",
                PhoneNumber = string.IsNullOrWhiteSpace(dto.PhoneNumber) ? null : dto.PhoneNumber.Trim()
            };
            await _students.AddAsync(student);
            await _students.SaveAsync();

            response = _tokens.CreateResponse(user, student.Id, null);
        });

        return response ?? throw new AppException("Account could not be created.");
    }

    public async Task<AuthResponseDto> LoginAsync(LoginDto dto)
    {
        var email = dto.Email.Trim().ToLower();
        var user = await _users.GetByEmailAsync(email);

        if (user == null || !_passwords.Verify(user, dto.Password))
        {
            throw new AppException("Email or password is incorrect.", 401);
        }

        if (!user.IsActive)
        {
            throw new AppException("This account is disabled. Contact the admin.", 403);
        }

        return _tokens.CreateResponse(user, user.Student?.Id, user.Teacher?.Id);
    }
}
