using IAMS.Api.Data;
using IAMS.Api.Interfaces;
using IAMS.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace IAMS.Api.Repositories;

public class CourseRepository : RepositoryBase, ICourseRepository
{
    public CourseRepository(ApplicationDbContext context) : base(context)
    {
    }

    public Task<List<Course>> GetAllAsync(bool activeOnly)
    {
        var query = Context.Courses.Include(course => course.Teacher).ThenInclude(teacher => teacher!.User).AsQueryable();
        if (activeOnly)
        {
            query = query.Where(course => course.IsActive);
        }

        return query.OrderBy(course => course.Title).ToListAsync();
    }

    public Task<Course?> GetByIdAsync(int id)
    {
        return Context.Courses
            .Include(course => course.Teacher).ThenInclude(teacher => teacher!.User)
            .FirstOrDefaultAsync(course => course.Id == id);
    }

    public Task<List<Course>> GetByTeacherIdAsync(int teacherId)
    {
        return Context.Courses
            .Include(course => course.Lectures)
            .Include(course => course.Assignments)
            .Include(course => course.Enrollments)
            .Where(course => course.TeacherId == teacherId)
            .OrderBy(course => course.Title)
            .ToListAsync();
    }

    public async Task AddAsync(Course course)
    {
        await Context.Courses.AddAsync(course);
    }

    public Task<int> CountAsync()
    {
        return Context.Courses.CountAsync();
    }
}

public class EnrollmentRepository : RepositoryBase, IEnrollmentRepository
{
    public EnrollmentRepository(ApplicationDbContext context) : base(context)
    {
    }

    public Task<CourseEnrollment?> GetByIdAsync(int id)
    {
        return DetailedQuery().FirstOrDefaultAsync(enrollment => enrollment.Id == id);
    }

    public Task<List<CourseEnrollment>> GetByStudentIdAsync(int studentId)
    {
        return DetailedQuery()
            .Where(enrollment => enrollment.StudentId == studentId)
            .OrderByDescending(enrollment => enrollment.EnrolledAt)
            .ToListAsync();
    }

    public Task<CourseEnrollment?> GetActiveByStudentIdAsync(int studentId)
    {
        return DetailedQuery().FirstOrDefaultAsync(enrollment =>
            enrollment.StudentId == studentId && enrollment.Status == EnrollmentStatus.Active);
    }

    public Task<List<CourseEnrollment>> GetByCourseIdAsync(int courseId)
    {
        return DetailedQuery()
            .Where(enrollment => enrollment.CourseId == courseId)
            .OrderBy(enrollment => enrollment.Student!.RegistrationNumber)
            .ToListAsync();
    }

    public Task<List<CourseEnrollment>> GetAllAsync()
    {
        return DetailedQuery().OrderByDescending(enrollment => enrollment.EnrolledAt).ToListAsync();
    }

    public Task<bool> HasActiveAsync(int studentId)
    {
        return Context.CourseEnrollments.AnyAsync(enrollment =>
            enrollment.StudentId == studentId && enrollment.Status == EnrollmentStatus.Active);
    }

    public async Task AddAsync(CourseEnrollment enrollment)
    {
        await Context.CourseEnrollments.AddAsync(enrollment);
    }

    public Task<int> CountActiveAsync()
    {
        return Context.CourseEnrollments.CountAsync(enrollment => enrollment.Status == EnrollmentStatus.Active);
    }

    private IQueryable<CourseEnrollment> DetailedQuery()
    {
        return Context.CourseEnrollments
            .Include(enrollment => enrollment.Course)
            .Include(enrollment => enrollment.Student).ThenInclude(student => student!.User)
            .Include(enrollment => enrollment.Result);
    }
}

public class LectureRepository : RepositoryBase, ILectureRepository
{
    public LectureRepository(ApplicationDbContext context) : base(context)
    {
    }

    public Task<List<Lecture>> GetByCourseIdAsync(int courseId)
    {
        return Context.Lectures
            .Where(lecture => lecture.CourseId == courseId)
            .OrderByDescending(lecture => lecture.CreatedAt)
            .ToListAsync();
    }

    public Task<Lecture?> GetByIdAsync(int id)
    {
        return Context.Lectures.Include(lecture => lecture.Course).FirstOrDefaultAsync(lecture => lecture.Id == id);
    }

    public async Task AddAsync(Lecture lecture)
    {
        await Context.Lectures.AddAsync(lecture);
    }
}

public class CourseAssignmentRepository : RepositoryBase, ICourseAssignmentRepository
{
    public CourseAssignmentRepository(ApplicationDbContext context) : base(context)
    {
    }

    public Task<List<CourseAssignment>> GetByCourseIdAsync(int courseId)
    {
        return Context.CourseAssignments
            .Include(assignment => assignment.Submissions).ThenInclude(submission => submission.Student).ThenInclude(student => student!.User)
            .Where(assignment => assignment.CourseId == courseId)
            .OrderBy(assignment => assignment.Deadline)
            .ToListAsync();
    }

    public Task<CourseAssignment?> GetByIdAsync(int id)
    {
        return Context.CourseAssignments
            .Include(assignment => assignment.Course)
            .Include(assignment => assignment.Submissions)
            .FirstOrDefaultAsync(assignment => assignment.Id == id);
    }

    public async Task AddAsync(CourseAssignment assignment)
    {
        await Context.CourseAssignments.AddAsync(assignment);
    }
}

public class AssignmentSubmissionRepository : RepositoryBase, IAssignmentSubmissionRepository
{
    public AssignmentSubmissionRepository(ApplicationDbContext context) : base(context)
    {
    }

    public Task<AssignmentSubmission?> GetByAssignmentAndStudentAsync(int assignmentId, int studentId)
    {
        return Context.AssignmentSubmissions.FirstOrDefaultAsync(submission =>
            submission.CourseAssignmentId == assignmentId && submission.StudentId == studentId);
    }

    public Task<AssignmentSubmission?> GetByIdAsync(int id)
    {
        return Context.AssignmentSubmissions
            .Include(submission => submission.CourseAssignment).ThenInclude(assignment => assignment!.Course)
            .Include(submission => submission.Student)
            .FirstOrDefaultAsync(submission => submission.Id == id);
    }

    public async Task AddAsync(AssignmentSubmission submission)
    {
        await Context.AssignmentSubmissions.AddAsync(submission);
    }
}

public class CourseResultRepository : RepositoryBase, ICourseResultRepository
{
    public CourseResultRepository(ApplicationDbContext context) : base(context)
    {
    }

    public Task<CourseResult?> GetByEnrollmentIdAsync(int enrollmentId)
    {
        return Context.CourseResults
            .Include(result => result.CourseEnrollment).ThenInclude(enrollment => enrollment!.Course)
            .Include(result => result.CourseEnrollment).ThenInclude(enrollment => enrollment!.Student).ThenInclude(student => student!.User)
            .FirstOrDefaultAsync(result => result.CourseEnrollmentId == enrollmentId);
    }

    public Task<List<CourseResult>> GetPublishedByStudentIdAsync(int studentId)
    {
        return Context.CourseResults
            .Include(result => result.CourseEnrollment).ThenInclude(enrollment => enrollment!.Course)
            .Where(result => result.IsPublished && result.CourseEnrollment!.StudentId == studentId)
            .OrderByDescending(result => result.PublishedAt)
            .ToListAsync();
    }

    public async Task AddAsync(CourseResult result)
    {
        await Context.CourseResults.AddAsync(result);
    }
}
