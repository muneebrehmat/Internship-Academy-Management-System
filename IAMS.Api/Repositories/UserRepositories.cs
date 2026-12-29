using IAMS.Api.Data;
using IAMS.Api.Interfaces;
using IAMS.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace IAMS.Api.Repositories;

public class UserRepository : RepositoryBase, IUserRepository
{
    public UserRepository(ApplicationDbContext context) : base(context)
    {
    }

    public Task<User?> GetByEmailAsync(string email)
    {
        return Context.Users
            .Include(user => user.Student)
            .Include(user => user.Teacher)
            .FirstOrDefaultAsync(user => user.Email == email);
    }

    public Task<User?> GetByIdAsync(int id)
    {
        return Context.Users
            .Include(user => user.Student)
            .Include(user => user.Teacher)
            .FirstOrDefaultAsync(user => user.Id == id);
    }

    public Task<bool> EmailExistsAsync(string email)
    {
        return Context.Users.AnyAsync(user => user.Email == email);
    }

    public async Task AddAsync(User user)
    {
        await Context.Users.AddAsync(user);
    }

    public Task<int> CountByRoleAsync(UserRole role)
    {
        return Context.Users.CountAsync(user => user.Role == role);
    }
}

public class StudentRepository : RepositoryBase, IStudentRepository
{
    public StudentRepository(ApplicationDbContext context) : base(context)
    {
    }

    public Task<Student?> GetByIdAsync(int id)
    {
        return Context.Students.Include(student => student.User).FirstOrDefaultAsync(student => student.Id == id);
    }

    public Task<Student?> GetByUserIdAsync(int userId)
    {
        return Context.Students.Include(student => student.User).FirstOrDefaultAsync(student => student.UserId == userId);
    }

    public Task<List<Student>> GetAllAsync()
    {
        return Context.Students.Include(student => student.User).OrderBy(student => student.RegistrationNumber).ToListAsync();
    }

    public async Task AddAsync(Student student)
    {
        await Context.Students.AddAsync(student);
    }

    public Task<int> CountAsync()
    {
        return Context.Students.CountAsync();
    }
}

public class TeacherRepository : RepositoryBase, ITeacherRepository
{
    public TeacherRepository(ApplicationDbContext context) : base(context)
    {
    }

    public Task<Teacher?> GetByIdAsync(int id)
    {
        return Context.Teachers.Include(teacher => teacher.User).FirstOrDefaultAsync(teacher => teacher.Id == id);
    }

    public Task<Teacher?> GetByUserIdAsync(int userId)
    {
        return Context.Teachers.Include(teacher => teacher.User).FirstOrDefaultAsync(teacher => teacher.UserId == userId);
    }

    public Task<List<Teacher>> GetAllAsync()
    {
        return Context.Teachers.Include(teacher => teacher.User).OrderBy(teacher => teacher.User!.FullName).ToListAsync();
    }

    public async Task AddAsync(Teacher teacher)
    {
        await Context.Teachers.AddAsync(teacher);
    }

    public Task<int> CountAsync()
    {
        return Context.Teachers.CountAsync();
    }
}
