using IAMS.Api.DTOs;

namespace IAMS.Api.Interfaces;

public interface IAuthService
{
    Task<AuthResponseDto> RegisterStudentAsync(RegisterDto dto);
    Task<AuthResponseDto> LoginAsync(LoginDto dto);
}

public interface IAdminUserService
{
    Task<List<StudentListDto>> GetStudentsAsync();
    Task SetStudentActiveAsync(int studentId, bool isActive, int currentUserId);
    Task<List<TeacherListDto>> GetTeachersAsync();
    Task CreateTeacherAsync(CreateTeacherDto dto);
    Task SetTeacherActiveAsync(int teacherId, bool isActive, int currentUserId);
}

public interface IInternshipService
{
    Task<List<InternshipFieldDto>> GetFieldsAsync(bool activeOnly);
    Task<InternshipFieldDto> CreateFieldAsync(SaveFieldDto dto);
    Task<InternshipFieldDto> UpdateFieldAsync(int id, SaveFieldDto dto);
    Task SetFieldActiveAsync(int id, bool isActive);
    Task<ApplicationDto> ApplyAsync(int studentId, int fieldId);
    Task<List<ApplicationDto>> GetMyApplicationsAsync(int studentId);
    Task<List<ApplicationDto>> GetAllApplicationsAsync();
    Task<ApplicationDto> ApproveAsync(int id, string? remarks);
    Task<ApplicationDto> RejectAsync(int id, string remarks);
    Task<List<TaskDto>> AssignTasksAsync(int applicationId, AssignTasksDto dto);
    Task<List<TaskDto>> GetTasksForApplicationAsync(int applicationId);
    Task<List<TaskDto>> GetMyTasksAsync(int studentId);
    Task<TaskDto> SubmitTaskAsync(int studentId, int taskId, SubmitTaskForm form);
    Task<TaskDto> ReviewTaskAsync(int taskId, ReviewDto dto);
    Task<CertificateDto?> GetMyCertificateAsync(int studentId);
    Task<List<CertificateDto>> GetAllCertificatesAsync();
    Task<VerifyResultDto> VerifyAsync(string code);
    Task<FileDownloadDto> GetMyCertificatePdfAsync(int studentId);
    Task<FileDownloadDto> GetCertificatePdfByCodeAsync(string code);
    Task<FileDownloadDto> GetTaskFileAsync(int taskId, int? studentId, bool isAdmin);
}

public interface IAcademyService
{
    Task<List<CourseDto>> GetCoursesAsync(bool activeOnly);
    Task<CourseDto> GetCourseAsync(int id);
    Task<CourseDto> CreateCourseAsync(SaveCourseDto dto);
    Task<CourseDto> UpdateCourseAsync(int id, SaveCourseDto dto);
    Task SetCourseActiveAsync(int id, bool isActive);
    Task<CourseDto> AssignTeacherAsync(int courseId, int teacherId);
    Task<List<CourseDto>> GetTeacherCoursesAsync(int teacherId);
    Task<EnrollmentDto> EnrollAsync(int studentId, int courseId);
    Task DropAsync(int studentId);
    Task<List<EnrollmentDto>> GetMyEnrollmentsAsync(int studentId);
    Task<List<EnrollmentDto>> GetCourseEnrollmentsAsync(int courseId, int? teacherId, bool isAdmin);
    Task<List<EnrollmentDto>> GetAllEnrollmentsAsync();
    Task<LectureDto> AddLectureAsync(int courseId, int teacherId, CreateLectureForm form);
    Task<List<LectureDto>> GetLecturesAsync(int courseId, int? studentId, int? teacherId, bool isAdmin);
    Task<FileDownloadDto> GetLectureFileAsync(int lectureId, int? studentId, int? teacherId, bool isAdmin);
    Task<AssignmentDto> AddAssignmentAsync(int courseId, int teacherId, CreateAssignmentDto dto);
    Task<List<AssignmentDto>> GetAssignmentsAsync(int courseId, int? studentId, int? teacherId, bool isAdmin);
    Task SubmitAssignmentAsync(int studentId, int assignmentId, SubmitAssignmentForm form);
    Task<FileDownloadDto> GetAssignmentFileAsync(int submissionId, int? studentId, int? teacherId, bool isAdmin);
    Task<ResultDto> SaveResultAsync(int enrollmentId, int teacherId, SaveResultDto dto);
    Task<List<ResultDto>> GetMyResultsAsync(int studentId);
}

public interface IDashboardService
{
    Task<StudentDashboardDto> GetStudentAsync(int studentId);
    Task<TeacherDashboardDto> GetTeacherAsync(int teacherId);
    Task<AdminDashboardDto> GetAdminAsync();
}
