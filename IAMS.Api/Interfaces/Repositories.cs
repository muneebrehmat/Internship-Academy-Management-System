using IAMS.Api.Models;

namespace IAMS.Api.Interfaces;

public interface IRepository
{
    Task SaveAsync();
    Task RunInTransactionAsync(Func<Task> action);
}

public interface IUserRepository : IRepository
{
    Task<User?> GetByEmailAsync(string email);
    Task<User?> GetByIdAsync(int id);
    Task<bool> EmailExistsAsync(string email);
    Task AddAsync(User user);
    Task<int> CountByRoleAsync(UserRole role);
}

public interface IStudentRepository : IRepository
{
    Task<Student?> GetByIdAsync(int id);
    Task<Student?> GetByUserIdAsync(int userId);
    Task<List<Student>> GetAllAsync();
    Task AddAsync(Student student);
    Task<int> CountAsync();
}

public interface ITeacherRepository : IRepository
{
    Task<Teacher?> GetByIdAsync(int id);
    Task<Teacher?> GetByUserIdAsync(int userId);
    Task<List<Teacher>> GetAllAsync();
    Task AddAsync(Teacher teacher);
    Task<int> CountAsync();
}

public interface IInternshipFieldRepository : IRepository
{
    Task<List<InternshipField>> GetAllAsync(bool activeOnly);
    Task<InternshipField?> GetByIdAsync(int id);
    Task AddAsync(InternshipField field);
    Task<int> CountActiveAsync();
}

public interface IInternshipApplicationRepository : IRepository
{
    Task<InternshipApplication?> GetByIdAsync(int id);
    Task<List<InternshipApplication>> GetByStudentIdAsync(int studentId);
    Task<List<InternshipApplication>> GetAllAsync();
    Task<bool> HasActiveAsync(int studentId);
    Task AddAsync(InternshipApplication application);
    Task<int> CountByStatusAsync(ApplicationStatus status);
}

public interface IInternshipTaskRepository : IRepository
{
    Task<InternshipTask?> GetByIdAsync(int id);
    Task AddRangeAsync(IEnumerable<InternshipTask> tasks);
}

public interface ITaskSubmissionRepository : IRepository
{
    Task<TaskSubmission?> GetByIdAsync(int id);
    Task AddAsync(TaskSubmission submission);
}

public interface ICertificateRepository : IRepository
{
    Task<InternshipCertificate?> GetByCodeAsync(string code);
    Task<List<InternshipCertificate>> GetAllAsync();
    Task AddAsync(InternshipCertificate certificate);
    Task<int> CountAsync();
}

public interface ICourseRepository : IRepository
{
    Task<List<Course>> GetAllAsync(bool activeOnly);
    Task<Course?> GetByIdAsync(int id);
    Task<List<Course>> GetByTeacherIdAsync(int teacherId);
    Task AddAsync(Course course);
    Task<int> CountAsync();
}

public interface IEnrollmentRepository : IRepository
{
    Task<CourseEnrollment?> GetByIdAsync(int id);
    Task<List<CourseEnrollment>> GetByStudentIdAsync(int studentId);
    Task<CourseEnrollment?> GetActiveByStudentIdAsync(int studentId);
    Task<List<CourseEnrollment>> GetByCourseIdAsync(int courseId);
    Task<List<CourseEnrollment>> GetAllAsync();
    Task<bool> HasActiveAsync(int studentId);
    Task AddAsync(CourseEnrollment enrollment);
    Task<int> CountActiveAsync();
}

public interface ILectureRepository : IRepository
{
    Task<List<Lecture>> GetByCourseIdAsync(int courseId);
    Task<Lecture?> GetByIdAsync(int id);
    Task AddAsync(Lecture lecture);
}

public interface ICourseAssignmentRepository : IRepository
{
    Task<List<CourseAssignment>> GetByCourseIdAsync(int courseId);
    Task<CourseAssignment?> GetByIdAsync(int id);
    Task AddAsync(CourseAssignment assignment);
}

public interface IAssignmentSubmissionRepository : IRepository
{
    Task<AssignmentSubmission?> GetByAssignmentAndStudentAsync(int assignmentId, int studentId);
    Task<AssignmentSubmission?> GetByIdAsync(int id);
    Task AddAsync(AssignmentSubmission submission);
}

public interface ICourseResultRepository : IRepository
{
    Task<CourseResult?> GetByEnrollmentIdAsync(int enrollmentId);
    Task<List<CourseResult>> GetPublishedByStudentIdAsync(int studentId);
    Task AddAsync(CourseResult result);
}
