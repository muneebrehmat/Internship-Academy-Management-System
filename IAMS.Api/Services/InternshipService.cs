using IAMS.Api.Common;
using IAMS.Api.DTOs;
using IAMS.Api.Interfaces;
using IAMS.Api.Models;

namespace IAMS.Api.Services;

public class InternshipService : IInternshipService
{
    private readonly IInternshipFieldRepository _fields;
    private readonly IInternshipApplicationRepository _applications;
    private readonly IInternshipTaskRepository _tasks;
    private readonly ITaskSubmissionRepository _submissions;
    private readonly ICertificateRepository _certificates;
    private readonly FileStorageService _files;
    private readonly CertificatePdfService _pdf;

    public InternshipService(
        IInternshipFieldRepository fields,
        IInternshipApplicationRepository applications,
        IInternshipTaskRepository tasks,
        ITaskSubmissionRepository submissions,
        ICertificateRepository certificates,
        FileStorageService files,
        CertificatePdfService pdf)
    {
        _fields = fields;
        _applications = applications;
        _tasks = tasks;
        _submissions = submissions;
        _certificates = certificates;
        _files = files;
        _pdf = pdf;
    }

    public async Task<List<InternshipFieldDto>> GetFieldsAsync(bool activeOnly)
    {
        var fields = await _fields.GetAllAsync(activeOnly);
        return fields.Select(MapField).ToList();
    }

    public async Task<InternshipFieldDto> CreateFieldAsync(SaveFieldDto dto)
    {
        var field = new InternshipField
        {
            Name = dto.Name.Trim(),
            Description = dto.Description.Trim(),
            IsActive = true
        };
        await _fields.AddAsync(field);
        await _fields.SaveAsync();
        return MapField(field);
    }

    public async Task<InternshipFieldDto> UpdateFieldAsync(int id, SaveFieldDto dto)
    {
        var field = await _fields.GetByIdAsync(id) ?? throw new AppException("Internship field was not found.", 404);
        field.Name = dto.Name.Trim();
        field.Description = dto.Description.Trim();
        await _fields.SaveAsync();
        return MapField(field);
    }

    public async Task SetFieldActiveAsync(int id, bool isActive)
    {
        var field = await _fields.GetByIdAsync(id) ?? throw new AppException("Internship field was not found.", 404);
        field.IsActive = isActive;
        await _fields.SaveAsync();
    }

    public async Task<ApplicationDto> ApplyAsync(int studentId, int fieldId)
    {
        if (await _applications.HasActiveAsync(studentId))
        {
            throw new AppException("You already have an active internship application. You can apply again after it is completed or rejected.");
        }

        var field = await _fields.GetByIdAsync(fieldId) ?? throw new AppException("Internship field was not found.", 404);
        if (!field.IsActive)
        {
            throw new AppException("This internship field is closed.");
        }

        var application = new InternshipApplication
        {
            StudentId = studentId,
            InternshipFieldId = field.Id,
            Status = ApplicationStatus.Pending
        };
        await _applications.AddAsync(application);
        await _applications.SaveAsync();

        var saved = await _applications.GetByIdAsync(application.Id) ?? application;
        return MapApplication(saved);
    }

    public async Task<List<ApplicationDto>> GetMyApplicationsAsync(int studentId)
    {
        var applications = await _applications.GetByStudentIdAsync(studentId);
        return applications.Select(MapApplication).ToList();
    }

    public async Task<List<ApplicationDto>> GetAllApplicationsAsync()
    {
        var applications = await _applications.GetAllAsync();
        return applications.Select(MapApplication).ToList();
    }

    public async Task<ApplicationDto> ApproveAsync(int id, string? remarks)
    {
        var application = await _applications.GetByIdAsync(id) ?? throw new AppException("Application was not found.", 404);
        if (application.Status != ApplicationStatus.Pending)
        {
            throw new AppException("Only a pending application can be approved.");
        }

        application.Status = ApplicationStatus.Approved;
        application.ReviewedAt = DateTime.UtcNow;
        application.AdminRemarks = string.IsNullOrWhiteSpace(remarks) ? null : remarks.Trim();
        await _applications.SaveAsync();
        return MapApplication(application);
    }

    public async Task<ApplicationDto> RejectAsync(int id, string remarks)
    {
        var application = await _applications.GetByIdAsync(id) ?? throw new AppException("Application was not found.", 404);
        if (application.Status != ApplicationStatus.Pending)
        {
            throw new AppException("Only a pending application can be rejected.");
        }

        application.Status = ApplicationStatus.Rejected;
        application.ReviewedAt = DateTime.UtcNow;
        application.AdminRemarks = remarks.Trim();
        await _applications.SaveAsync();
        return MapApplication(application);
    }

    public async Task<List<TaskDto>> AssignTasksAsync(int applicationId, AssignTasksDto dto)
    {
        if (dto.Tasks.Count != 3)
        {
            throw new AppException("Assign exactly three tasks.");
        }

        var application = await _applications.GetByIdAsync(applicationId) ?? throw new AppException("Application was not found.", 404);
        if (application.Status != ApplicationStatus.Approved)
        {
            throw new AppException("Approve the application before assigning tasks.");
        }

        if (application.Tasks.Count > 0)
        {
            throw new AppException("Tasks are already assigned for this application.");
        }

        var tasks = new List<InternshipTask>();
        foreach (var item in dto.Tasks)
        {
            if (string.IsNullOrWhiteSpace(item.Title) || string.IsNullOrWhiteSpace(item.Description))
            {
                throw new AppException("Every task needs a title and a description.");
            }

            if (item.Deadline == default || item.Deadline.Date < DateTime.Today)
            {
                throw new AppException("Each task needs a deadline that is today or later.");
            }

            tasks.Add(new InternshipTask
            {
                InternshipApplicationId = application.Id,
                Title = item.Title.Trim(),
                Description = item.Description.Trim(),
                Deadline = item.Deadline,
                Status = InternshipTaskStatus.Assigned
            });
        }

        await _tasks.AddRangeAsync(tasks);
        await _tasks.SaveAsync();

        var saved = await _applications.GetByIdAsync(application.Id);
        return saved!.Tasks.OrderBy(task => task.Id).Select(MapTask).ToList();
    }

    public async Task<List<TaskDto>> GetTasksForApplicationAsync(int applicationId)
    {
        var application = await _applications.GetByIdAsync(applicationId) ?? throw new AppException("Application was not found.", 404);
        return application.Tasks.OrderBy(task => task.Id).Select(MapTask).ToList();
    }

    public async Task<List<TaskDto>> GetMyTasksAsync(int studentId)
    {
        var applications = await _applications.GetByStudentIdAsync(studentId);
        var current = applications.FirstOrDefault(application => application.Status == ApplicationStatus.Approved)
            ?? applications.FirstOrDefault(application => application.Tasks.Count > 0);

        if (current == null)
        {
            return new List<TaskDto>();
        }

        return current.Tasks.OrderBy(task => task.Id).Select(MapTask).ToList();
    }

    public async Task<TaskDto> SubmitTaskAsync(int studentId, int taskId, SubmitTaskForm form)
    {
        var task = await _tasks.GetByIdAsync(taskId) ?? throw new AppException("Task was not found.", 404);
        if (task.InternshipApplication?.StudentId != studentId)
        {
            throw new AppException("You cannot submit this task.", 403);
        }

        if (task.InternshipApplication.Status != ApplicationStatus.Approved)
        {
            throw new AppException("You can submit tasks only while the internship is approved.");
        }

        if (task.Status == InternshipTaskStatus.Accepted)
        {
            throw new AppException("This task is already accepted.");
        }

        if (task.Status == InternshipTaskStatus.Submitted)
        {
            throw new AppException("This task is waiting for review.");
        }

        var path = await _files.SaveAsync(form.File, "tasks");
        var submission = new TaskSubmission
        {
            InternshipTaskId = task.Id,
            Notes = form.Notes.Trim(),
            FilePath = path,
            Status = SubmissionReviewStatus.Pending
        };
        await _submissions.AddAsync(submission);
        task.Status = InternshipTaskStatus.Submitted;
        await _submissions.SaveAsync();

        var saved = await _tasks.GetByIdAsync(task.Id);
        return MapTask(saved!);
    }

    public async Task<TaskDto> ReviewTaskAsync(int taskId, ReviewDto dto)
    {
        var task = await _tasks.GetByIdAsync(taskId) ?? throw new AppException("Task was not found.", 404);
        var latest = task.Submissions.OrderByDescending(submission => submission.SubmittedAt).FirstOrDefault()
            ?? throw new AppException("The student has not submitted this task yet.");

        if (latest.Status != SubmissionReviewStatus.Pending)
        {
            throw new AppException("This submission was already reviewed.");
        }

        if (!dto.Accept && string.IsNullOrWhiteSpace(dto.Remarks))
        {
            throw new AppException("Write a reason when you reject a submission.");
        }

        latest.ReviewRemarks = string.IsNullOrWhiteSpace(dto.Remarks) ? null : dto.Remarks.Trim();
        latest.ReviewedAt = DateTime.UtcNow;
        latest.Status = dto.Accept ? SubmissionReviewStatus.Accepted : SubmissionReviewStatus.Rejected;
        task.Status = dto.Accept ? InternshipTaskStatus.Accepted : InternshipTaskStatus.Rejected;
        await _tasks.SaveAsync();

        if (dto.Accept)
        {
            await TryCompleteInternshipAsync(task.InternshipApplicationId);
        }

        var saved = await _tasks.GetByIdAsync(task.Id);
        return MapTask(saved!);
    }

    public async Task<CertificateDto?> GetMyCertificateAsync(int studentId)
    {
        var applications = await _applications.GetByStudentIdAsync(studentId);
        var application = applications.FirstOrDefault(item => item.Certificate != null);
        return application?.Certificate == null ? null : MapCertificate(application);
    }

    public async Task<List<CertificateDto>> GetAllCertificatesAsync()
    {
        var certificates = await _certificates.GetAllAsync();
        return certificates
            .Where(certificate => certificate.InternshipApplication != null)
            .Select(certificate => MapCertificate(certificate.InternshipApplication!))
            .ToList();
    }

    public async Task<VerifyResultDto> VerifyAsync(string code)
    {
        if (string.IsNullOrWhiteSpace(code))
        {
            throw new AppException("Enter an Internship ID.");
        }

        var certificate = await _certificates.GetByCodeAsync(code) ?? throw new AppException("No internship was found for this ID.", 404);
        var application = certificate.InternshipApplication ?? throw new AppException("No internship was found for this ID.", 404);

        return new VerifyResultDto
        {
            IsValid = true,
            InternshipCode = certificate.InternshipCode,
            StudentName = application.Student?.User?.FullName ?? "",
            FieldName = application.InternshipField?.Name ?? "",
            IssuedAt = certificate.IssuedAt
        };
    }

    public async Task<FileDownloadDto> GetMyCertificatePdfAsync(int studentId)
    {
        var certificate = await GetMyCertificateAsync(studentId) ?? throw new AppException("Your internship letter is not ready yet.", 404);
        return BuildPdf(certificate);
    }

    public async Task<FileDownloadDto> GetCertificatePdfByCodeAsync(string code)
    {
        var certificate = await _certificates.GetByCodeAsync(code) ?? throw new AppException("Certificate was not found.", 404);
        if (certificate.InternshipApplication == null)
        {
            throw new AppException("Certificate was not found.", 404);
        }

        return BuildPdf(MapCertificate(certificate.InternshipApplication));
    }

    public async Task<FileDownloadDto> GetTaskFileAsync(int taskId, int? studentId, bool isAdmin)
    {
        var task = await _tasks.GetByIdAsync(taskId) ?? throw new AppException("Task was not found.", 404);
        if (!isAdmin && task.InternshipApplication?.StudentId != studentId)
        {
            throw new AppException("You cannot download this file.", 403);
        }

        var latest = task.Submissions.OrderByDescending(submission => submission.SubmittedAt).FirstOrDefault(submission => submission.FilePath != null);
        if (latest?.FilePath == null)
        {
            throw new AppException("This submission has no file.", 404);
        }

        return _files.Read(latest.FilePath);
    }

    private async Task TryCompleteInternshipAsync(int applicationId)
    {
        var application = await _applications.GetByIdAsync(applicationId);
        if (application == null || application.Certificate != null || application.Tasks.Count != 3)
        {
            return;
        }

        if (application.Tasks.Any(task => task.Status != InternshipTaskStatus.Accepted))
        {
            return;
        }

        application.Status = ApplicationStatus.Completed;
        application.ReviewedAt = DateTime.UtcNow;
        await _certificates.AddAsync(new InternshipCertificate
        {
            InternshipApplicationId = application.Id,
            InternshipCode = $"IAMS-INT-{DateTime.UtcNow.Year}-{application.Id:D5}",
            IssuedAt = DateTime.UtcNow
        });
        await _applications.SaveAsync();
    }

    private FileDownloadDto BuildPdf(CertificateDto certificate)
    {
        return new FileDownloadDto
        {
            Bytes = _pdf.CreateLetter(certificate),
            FileName = $"{certificate.InternshipCode}.pdf",
            ContentType = "application/pdf"
        };
    }

    private static InternshipFieldDto MapField(InternshipField field)
    {
        return new InternshipFieldDto
        {
            Id = field.Id,
            Name = field.Name,
            Description = field.Description,
            IsActive = field.IsActive
        };
    }

    private static ApplicationDto MapApplication(InternshipApplication application)
    {
        return new ApplicationDto
        {
            Id = application.Id,
            StudentId = application.StudentId,
            StudentName = application.Student?.User?.FullName ?? "",
            RegistrationNumber = application.Student?.RegistrationNumber ?? "",
            Email = application.Student?.User?.Email ?? "",
            InternshipFieldId = application.InternshipFieldId,
            FieldName = application.InternshipField?.Name ?? "",
            Status = application.Status.ToString(),
            AppliedAt = application.AppliedAt,
            ReviewedAt = application.ReviewedAt,
            AdminRemarks = application.AdminRemarks,
            TaskCount = application.Tasks.Count,
            AcceptedTaskCount = application.Tasks.Count(task => task.Status == InternshipTaskStatus.Accepted),
            InternshipCode = application.Certificate?.InternshipCode
        };
    }

    private static TaskDto MapTask(InternshipTask task)
    {
        var latest = task.Submissions.OrderByDescending(submission => submission.SubmittedAt).FirstOrDefault();
        return new TaskDto
        {
            Id = task.Id,
            InternshipApplicationId = task.InternshipApplicationId,
            Title = task.Title,
            Description = task.Description,
            Deadline = task.Deadline,
            Status = task.Status.ToString(),
            LatestSubmission = latest == null ? null : new SubmissionDto
            {
                Id = latest.Id,
                Notes = latest.Notes,
                HasFile = !string.IsNullOrEmpty(latest.FilePath),
                SubmittedAt = latest.SubmittedAt,
                Status = latest.Status.ToString(),
                ReviewRemarks = latest.ReviewRemarks,
                ReviewedAt = latest.ReviewedAt
            }
        };
    }

    private static CertificateDto MapCertificate(InternshipApplication application)
    {
        return new CertificateDto
        {
            InternshipCode = application.Certificate?.InternshipCode ?? "",
            StudentName = application.Student?.User?.FullName ?? "",
            RegistrationNumber = application.Student?.RegistrationNumber ?? "",
            FieldName = application.InternshipField?.Name ?? "",
            IssuedAt = application.Certificate?.IssuedAt ?? DateTime.UtcNow
        };
    }
}
