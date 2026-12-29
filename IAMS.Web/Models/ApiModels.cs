namespace IAMS.Web.Models;

public class ApiResponse<T>
{
    public bool Ok { get; set; }
    public bool Unauthorized { get; set; }
    public string? Error { get; set; }
    public string? FileName { get; set; }
    public T? Data { get; set; }
}

public class AuthResponse
{
    public string Token { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
}

public class LoginViewModel
{
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}

public class RegisterViewModel
{
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string ConfirmPassword { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; }
}

public class StudentRow
{
    public int StudentId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string RegistrationNumber { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; }
    public bool IsActive { get; set; }
}

public class TeacherRow
{
    public int TeacherId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public bool IsActive { get; set; }
}

public class CreateTeacherViewModel
{
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}

public class FieldRow
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public bool IsActive { get; set; }
}

public class SaveFieldViewModel
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
}

public class ApplicationRow
{
    public int Id { get; set; }
    public string StudentName { get; set; } = string.Empty;
    public string RegistrationNumber { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string FieldName { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public DateTime AppliedAt { get; set; }
    public string? AdminRemarks { get; set; }
    public int TaskCount { get; set; }
    public int AcceptedTaskCount { get; set; }
    public string? InternshipCode { get; set; }
}

public class TaskInput
{
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public DateTime Deadline { get; set; }
}

public class AssignTasksViewModel
{
    public int ApplicationId { get; set; }
    public List<TaskInput> Tasks { get; set; } = [new(), new(), new()];
}

public class SubmissionRow
{
    public int Id { get; set; }
    public string Notes { get; set; } = string.Empty;
    public bool HasFile { get; set; }
    public DateTime SubmittedAt { get; set; }
    public string Status { get; set; } = string.Empty;
    public string? ReviewRemarks { get; set; }
}

public class TaskRow
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public DateTime Deadline { get; set; }
    public string Status { get; set; } = string.Empty;
    public SubmissionRow? LatestSubmission { get; set; }
}

public class ApplicationTasksPage
{
    public ApplicationRow? Application { get; set; }
    public List<TaskRow> Tasks { get; set; } = [];
    public AssignTasksViewModel Form { get; set; } = new();
}

public class ReviewViewModel
{
    public int ApplicationId { get; set; }
    public int TaskId { get; set; }
    public bool Accept { get; set; }
    public string? Remarks { get; set; }
}

public class CourseRow
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int? TeacherId { get; set; }
    public string? TeacherName { get; set; }
    public bool IsActive { get; set; }
}

public class SaveCourseViewModel
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
}

public class EnrollmentRow
{
    public int Id { get; set; }
    public int StudentId { get; set; }
    public string StudentName { get; set; } = string.Empty;
    public string RegistrationNumber { get; set; } = string.Empty;
    public int CourseId { get; set; }
    public string CourseTitle { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public DateTime EnrolledAt { get; set; }
    public DateTime? DroppedAt { get; set; }
}

public class LectureRow
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string? VideoUrl { get; set; }
    public bool HasFile { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class AssignmentSubmissionRow
{
    public int Id { get; set; }
    public string StudentName { get; set; } = string.Empty;
    public string RegistrationNumber { get; set; } = string.Empty;
    public string AnswerText { get; set; } = string.Empty;
    public bool HasFile { get; set; }
    public DateTime SubmittedAt { get; set; }
}

public class AssignmentRow
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public DateTime Deadline { get; set; }
    public bool HasSubmitted { get; set; }
    public List<AssignmentSubmissionRow> Submissions { get; set; } = [];
}

public class ResultRow
{
    public int Id { get; set; }
    public int CourseEnrollmentId { get; set; }
    public string StudentName { get; set; } = string.Empty;
    public string CourseTitle { get; set; } = string.Empty;
    public decimal Marks { get; set; }
    public string Grade { get; set; } = string.Empty;
    public string? Remarks { get; set; }
    public bool IsPublished { get; set; }
}

public class SaveResultViewModel
{
    public int EnrollmentId { get; set; }
    public decimal Marks { get; set; }
    public string Grade { get; set; } = string.Empty;
    public string? Remarks { get; set; }
    public bool Publish { get; set; }
}

public class StudentDashboard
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

public class TeacherCourseCard
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public int ActiveStudents { get; set; }
    public int LectureCount { get; set; }
    public int AssignmentCount { get; set; }
}

public class TeacherDashboard
{
    public int CourseCount { get; set; }
    public int ActiveStudentCount { get; set; }
    public int AssignmentCount { get; set; }
    public List<TeacherCourseCard> Courses { get; set; } = [];
}

public class AdminDashboard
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

public class CertificateRow
{
    public string InternshipCode { get; set; } = string.Empty;
    public string StudentName { get; set; } = string.Empty;
    public string RegistrationNumber { get; set; } = string.Empty;
    public string FieldName { get; set; } = string.Empty;
    public DateTime IssuedAt { get; set; }
}

public class VerifyResult
{
    public bool IsValid { get; set; }
    public string InternshipCode { get; set; } = string.Empty;
    public string StudentName { get; set; } = string.Empty;
    public string FieldName { get; set; } = string.Empty;
    public DateTime IssuedAt { get; set; }
}

public class StudentCoursesPage
{
    public List<CourseRow> Courses { get; set; } = [];
    public List<EnrollmentRow> Enrollments { get; set; } = [];
    public EnrollmentRow? ActiveEnrollment { get; set; }
}

public class StudentCoursePage
{
    public CourseRow? Course { get; set; }
    public EnrollmentRow? Enrollment { get; set; }
    public List<LectureRow> Lectures { get; set; } = [];
    public List<AssignmentRow> Assignments { get; set; } = [];
}

public class TeacherCoursePage
{
    public CourseRow? Course { get; set; }
    public List<LectureRow> Lectures { get; set; } = [];
    public List<AssignmentRow> Assignments { get; set; } = [];
    public List<EnrollmentRow> Students { get; set; } = [];
}

public class AdminCoursesPage
{
    public List<CourseRow> Courses { get; set; } = [];
    public List<TeacherRow> Teachers { get; set; } = [];
}
