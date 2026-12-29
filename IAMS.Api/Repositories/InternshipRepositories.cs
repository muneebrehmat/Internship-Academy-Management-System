using IAMS.Api.Data;
using IAMS.Api.Interfaces;
using IAMS.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace IAMS.Api.Repositories;

public class InternshipFieldRepository : RepositoryBase, IInternshipFieldRepository
{
    public InternshipFieldRepository(ApplicationDbContext context) : base(context)
    {
    }

    public Task<List<InternshipField>> GetAllAsync(bool activeOnly)
    {
        var query = Context.InternshipFields.AsQueryable();
        if (activeOnly)
        {
            query = query.Where(field => field.IsActive);
        }

        return query.OrderBy(field => field.Name).ToListAsync();
    }

    public Task<InternshipField?> GetByIdAsync(int id)
    {
        return Context.InternshipFields.FirstOrDefaultAsync(field => field.Id == id);
    }

    public async Task AddAsync(InternshipField field)
    {
        await Context.InternshipFields.AddAsync(field);
    }

    public Task<int> CountActiveAsync()
    {
        return Context.InternshipFields.CountAsync(field => field.IsActive);
    }
}

public class InternshipApplicationRepository : RepositoryBase, IInternshipApplicationRepository
{
    public InternshipApplicationRepository(ApplicationDbContext context) : base(context)
    {
    }

    public Task<InternshipApplication?> GetByIdAsync(int id)
    {
        return DetailedQuery().FirstOrDefaultAsync(application => application.Id == id);
    }

    public Task<List<InternshipApplication>> GetByStudentIdAsync(int studentId)
    {
        return DetailedQuery()
            .Where(application => application.StudentId == studentId)
            .OrderByDescending(application => application.AppliedAt)
            .ToListAsync();
    }

    public Task<List<InternshipApplication>> GetAllAsync()
    {
        return DetailedQuery().OrderByDescending(application => application.AppliedAt).ToListAsync();
    }

    public Task<bool> HasActiveAsync(int studentId)
    {
        return Context.InternshipApplications.AnyAsync(application =>
            application.StudentId == studentId &&
            (application.Status == ApplicationStatus.Pending || application.Status == ApplicationStatus.Approved));
    }

    public async Task AddAsync(InternshipApplication application)
    {
        await Context.InternshipApplications.AddAsync(application);
    }

    public Task<int> CountByStatusAsync(ApplicationStatus status)
    {
        return Context.InternshipApplications.CountAsync(application => application.Status == status);
    }

    private IQueryable<InternshipApplication> DetailedQuery()
    {
        return Context.InternshipApplications
            .Include(application => application.Student).ThenInclude(student => student!.User)
            .Include(application => application.InternshipField)
            .Include(application => application.Tasks).ThenInclude(task => task.Submissions)
            .Include(application => application.Certificate);
    }
}

public class InternshipTaskRepository : RepositoryBase, IInternshipTaskRepository
{
    public InternshipTaskRepository(ApplicationDbContext context) : base(context)
    {
    }

    public Task<InternshipTask?> GetByIdAsync(int id)
    {
        return Context.InternshipTasks
            .Include(task => task.Submissions)
            .Include(task => task.InternshipApplication).ThenInclude(application => application!.Student)
            .FirstOrDefaultAsync(task => task.Id == id);
    }

    public async Task AddRangeAsync(IEnumerable<InternshipTask> tasks)
    {
        await Context.InternshipTasks.AddRangeAsync(tasks);
    }
}

public class TaskSubmissionRepository : RepositoryBase, ITaskSubmissionRepository
{
    public TaskSubmissionRepository(ApplicationDbContext context) : base(context)
    {
    }

    public Task<TaskSubmission?> GetByIdAsync(int id)
    {
        return Context.TaskSubmissions
            .Include(submission => submission.InternshipTask)
            .ThenInclude(task => task!.InternshipApplication)
            .FirstOrDefaultAsync(submission => submission.Id == id);
    }

    public async Task AddAsync(TaskSubmission submission)
    {
        await Context.TaskSubmissions.AddAsync(submission);
    }
}

public class CertificateRepository : RepositoryBase, ICertificateRepository
{
    public CertificateRepository(ApplicationDbContext context) : base(context)
    {
    }

    public Task<InternshipCertificate?> GetByCodeAsync(string code)
    {
        var normalized = code.Trim().ToLower();
        return Context.InternshipCertificates
            .Include(certificate => certificate.InternshipApplication)
            .ThenInclude(application => application!.Student)
            .ThenInclude(student => student!.User)
            .Include(certificate => certificate.InternshipApplication)
            .ThenInclude(application => application!.InternshipField)
            .FirstOrDefaultAsync(certificate => certificate.InternshipCode.ToLower() == normalized);
    }

    public Task<List<InternshipCertificate>> GetAllAsync()
    {
        return Context.InternshipCertificates
            .Include(certificate => certificate.InternshipApplication)
            .ThenInclude(application => application!.Student)
            .ThenInclude(student => student!.User)
            .Include(certificate => certificate.InternshipApplication)
            .ThenInclude(application => application!.InternshipField)
            .OrderByDescending(certificate => certificate.IssuedAt)
            .ToListAsync();
    }

    public async Task AddAsync(InternshipCertificate certificate)
    {
        await Context.InternshipCertificates.AddAsync(certificate);
    }

    public Task<int> CountAsync()
    {
        return Context.InternshipCertificates.CountAsync();
    }
}
