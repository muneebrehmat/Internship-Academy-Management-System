using IAMS.Api.DTOs;
using IAMS.Api.Interfaces;
using IAMS.Api.Models;

namespace IAMS.Api.Services;

public class DashboardService : IDashboardService
{
    private readonly IInternshipApplicationRepository _applications;
    private readonly IEnrollmentRepository _enrollments;
    private readonly ICourseRepository _courses;
    private readonly IStudentRepository _students;
    private readonly ITeacherRepository _teachers;
    private readonly IInternshipFieldRepository _fields;
    private readonly ICertificateRepository _certificates;

    public DashboardService(
        IInternshipApplicationRepository applications,
        IEnrollmentRepository enrollments,
        ICourseRepository courses,
        IStudentRepository students,
        ITeacherRepository teachers,
        IInternshipFieldRepository fields,
        ICertificateRepository certificates)
    {
        _applications = applications;
        _enrollments = enrollments;
        _courses = courses;
        _students = students;
        _teachers = teachers;
        _fields = fields;
        _certificates = certificates;
    }

    public async Task<StudentDashboardDto> GetStudentAsync(int studentId)
    {
        var applications = await _applications.GetByStudentIdAsync(studentId);
        var current = applications.FirstOrDefault(application =>
                application.Status == ApplicationStatus.Pending || application.Status == ApplicationStatus.Approved)
            ?? applications.FirstOrDefault();

        var tasks = current?.Tasks.ToList() ?? new List<InternshipTask>();
        var accepted = tasks.Count(task => task.Status == InternshipTaskStatus.Accepted);
        var progress = 0;
        if (current?.Status == ApplicationStatus.Completed)
        {
            progress = 100;
        }
        else if (tasks.Count == 3)
        {
            progress = (int)Math.Round(accepted / 3d * 100);
        }

        var activeCourse = await _enrollments.GetActiveByStudentIdAsync(studentId);
        var certificateCode = applications
            .Where(application => application.Certificate != null)
            .Select(application => application.Certificate!.InternshipCode)
            .FirstOrDefault();

        return new StudentDashboardDto
        {
            TotalApplications = applications.Count,
            PendingApplications = applications.Count(application => application.Status == ApplicationStatus.Pending),
            ApprovedApplications = applications.Count(application => application.Status == ApplicationStatus.Approved),
            RejectedApplications = applications.Count(application => application.Status == ApplicationStatus.Rejected),
            CompletedApplications = applications.Count(application => application.Status == ApplicationStatus.Completed),
            TotalAssignedTasks = tasks.Count,
            SubmittedTasks = tasks.Count(task => task.Status == InternshipTaskStatus.Submitted),
            AcceptedTasks = accepted,
            RemainingTasks = tasks.Count(task => task.Status != InternshipTaskStatus.Accepted),
            ProgressPercent = progress,
            CurrentCourse = activeCourse?.Course?.Title,
            CurrentField = current?.InternshipField?.Name,
            CurrentInternshipStatus = current?.Status.ToString(),
            InternshipCode = certificateCode
        };
    }

    public async Task<TeacherDashboardDto> GetTeacherAsync(int teacherId)
    {
        var courses = await _courses.GetByTeacherIdAsync(teacherId);
        var cards = courses.Select(course => new TeacherCourseCardDto
        {
            Id = course.Id,
            Title = course.Title,
            IsActive = course.IsActive,
            ActiveStudents = course.Enrollments.Count(enrollment => enrollment.Status == EnrollmentStatus.Active),
            LectureCount = course.Lectures.Count,
            AssignmentCount = course.Assignments.Count
        }).ToList();

        return new TeacherDashboardDto
        {
            CourseCount = cards.Count,
            ActiveStudentCount = cards.Sum(card => card.ActiveStudents),
            AssignmentCount = cards.Sum(card => card.AssignmentCount),
            Courses = cards
        };
    }

    public async Task<AdminDashboardDto> GetAdminAsync()
    {
        return new AdminDashboardDto
        {
            StudentCount = await _students.CountAsync(),
            TeacherCount = await _teachers.CountAsync(),
            ActiveFieldCount = await _fields.CountActiveAsync(),
            PendingApplications = await _applications.CountByStatusAsync(ApplicationStatus.Pending),
            ApprovedApplications = await _applications.CountByStatusAsync(ApplicationStatus.Approved),
            CompletedApplications = await _applications.CountByStatusAsync(ApplicationStatus.Completed),
            CourseCount = await _courses.CountAsync(),
            ActiveEnrollmentCount = await _enrollments.CountActiveAsync(),
            CertificateCount = await _certificates.CountAsync()
        };
    }
}
