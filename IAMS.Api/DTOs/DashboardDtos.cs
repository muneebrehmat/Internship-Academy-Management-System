namespace IAMS.Api.DTOs;

public class StudentDashboardDto
{
    public int TotalApplications { get; set; }
    public int PendingApplications { get; set; }
    public int ApprovedApplications { get; set; }
    public int RejectedApplications { get; set; }
    public int CompletedApplications { get; set; }
    public int TotalAssignedTasks { get; set; }
    public int SubmittedTasks { get; set; }
    public int AcceptedTasks { get; set; }
    public int RemainingTasks { get; set; }
    public int ProgressPercent { get; set; }
    public string? CurrentCourse { get; set; }
    public string? CurrentField { get; set; }
    public string? CurrentInternshipStatus { get; set; }
    public string? InternshipCode { get; set; }
}

public class TeacherCourseCardDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public int ActiveStudents { get; set; }
    public int LectureCount { get; set; }
    public int AssignmentCount { get; set; }
}

public class TeacherDashboardDto
{
    public int CourseCount { get; set; }
    public int ActiveStudentCount { get; set; }
    public int AssignmentCount { get; set; }
    public List<TeacherCourseCardDto> Courses { get; set; } = new();
}

public class AdminDashboardDto
{
    public int StudentCount { get; set; }
    public int TeacherCount { get; set; }
    public int ActiveFieldCount { get; set; }
    public int PendingApplications { get; set; }
    public int ApprovedApplications { get; set; }
    public int CompletedApplications { get; set; }
    public int CourseCount { get; set; }
    public int ActiveEnrollmentCount { get; set; }
    public int CertificateCount { get; set; }
}
