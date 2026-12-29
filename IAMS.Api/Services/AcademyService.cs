using IAMS.Api.Common;
using IAMS.Api.DTOs;
using IAMS.Api.Interfaces;
using IAMS.Api.Models;

namespace IAMS.Api.Services;

public class AcademyService : IAcademyService
{
    private readonly ICourseRepository _courses;
    private readonly IEnrollmentRepository _enrollments;
    private readonly ILectureRepository _lectures;
    private readonly ICourseAssignmentRepository _assignments;
    private readonly IAssignmentSubmissionRepository _submissions;
    private readonly ICourseResultRepository _results;
    private readonly ITeacherRepository _teachers;
    private readonly FileStorageService _files;

    public AcademyService(
        ICourseRepository courses,
        IEnrollmentRepository enrollments,
        ILectureRepository lectures,
        ICourseAssignmentRepository assignments,
        IAssignmentSubmissionRepository submissions,
        ICourseResultRepository results,
        ITeacherRepository teachers,
        FileStorageService files)
    {
        _courses = courses;
        _enrollments = enrollments;
        _lectures = lectures;
        _assignments = assignments;
        _submissions = submissions;
        _results = results;
        _teachers = teachers;
        _files = files;
    }

    public async Task<List<CourseDto>> GetCoursesAsync(bool activeOnly)
    {
        var courses = await _courses.GetAllAsync(activeOnly);
        return courses.Select(MapCourse).ToList();
    }

    public async Task<CourseDto> GetCourseAsync(int id)
    {
        var course = await _courses.GetByIdAsync(id) ?? throw new AppException("Course was not found.", 404);
        return MapCourse(course);
    }

    public async Task<CourseDto> CreateCourseAsync(SaveCourseDto dto)
    {
        var course = new Course
        {
            Title = dto.Title.Trim(),
            Description = dto.Description.Trim(),
            IsActive = true
        };
        await _courses.AddAsync(course);
        await _courses.SaveAsync();
        return MapCourse(course);
    }

    public async Task<CourseDto> UpdateCourseAsync(int id, SaveCourseDto dto)
    {
        var course = await _courses.GetByIdAsync(id) ?? throw new AppException("Course was not found.", 404);
        course.Title = dto.Title.Trim();
        course.Description = dto.Description.Trim();
        await _courses.SaveAsync();
        return MapCourse(course);
    }

    public async Task SetCourseActiveAsync(int id, bool isActive)
    {
        var course = await _courses.GetByIdAsync(id) ?? throw new AppException("Course was not found.", 404);
        course.IsActive = isActive;
        await _courses.SaveAsync();
    }

    public async Task<CourseDto> AssignTeacherAsync(int courseId, int teacherId)
    {
        var course = await _courses.GetByIdAsync(courseId) ?? throw new AppException("Course was not found.", 404);
        var teacher = await _teachers.GetByIdAsync(teacherId) ?? throw new AppException("Teacher was not found.", 404);
        if (teacher.User?.IsActive == false)
        {
            throw new AppException("This teacher account is disabled.");
        }

        course.TeacherId = teacher.Id;
        course.Teacher = teacher;
        await _courses.SaveAsync();
        return MapCourse(course);
    }

    public async Task<List<CourseDto>> GetTeacherCoursesAsync(int teacherId)
    {
        var courses = await _courses.GetByTeacherIdAsync(teacherId);
        return courses.Select(course => new CourseDto
        {
            Id = course.Id,
            Title = course.Title,
            Description = course.Description,
            TeacherId = course.TeacherId,
            IsActive = course.IsActive
        }).ToList();
    }

    public async Task<EnrollmentDto> EnrollAsync(int studentId, int courseId)
    {
        if (await _enrollments.HasActiveAsync(studentId))
        {
            throw new AppException("You already have an active course. Drop it before enrolling in another course.");
        }

        var course = await _courses.GetByIdAsync(courseId) ?? throw new AppException("Course was not found.", 404);
        if (!course.IsActive)
        {
            throw new AppException("This course is closed.");
        }

        var enrollment = new CourseEnrollment
        {
            StudentId = studentId,
            CourseId = course.Id,
            Status = EnrollmentStatus.Active
        };
        await _enrollments.AddAsync(enrollment);
        await _enrollments.SaveAsync();

        var saved = await _enrollments.GetByIdAsync(enrollment.Id) ?? enrollment;
        saved.Course ??= course;
        return MapEnrollment(saved);
    }

    public async Task DropAsync(int studentId)
    {
        var enrollment = await _enrollments.GetActiveByStudentIdAsync(studentId)
            ?? throw new AppException("You do not have an active course.");
        enrollment.Status = EnrollmentStatus.Dropped;
        enrollment.DroppedAt = DateTime.UtcNow;
        await _enrollments.SaveAsync();
    }

    public async Task<List<EnrollmentDto>> GetMyEnrollmentsAsync(int studentId)
    {
        var enrollments = await _enrollments.GetByStudentIdAsync(studentId);
        return enrollments.Select(MapEnrollment).ToList();
    }

    public async Task<List<EnrollmentDto>> GetCourseEnrollmentsAsync(int courseId, int? teacherId, bool isAdmin)
    {
        await EnsureCanManageCourseAsync(courseId, teacherId, isAdmin);
        var enrollments = await _enrollments.GetByCourseIdAsync(courseId);
        return enrollments.Select(MapEnrollment).ToList();
    }

    public async Task<List<EnrollmentDto>> GetAllEnrollmentsAsync()
    {
        var enrollments = await _enrollments.GetAllAsync();
        return enrollments.Select(MapEnrollment).ToList();
    }

    public async Task<LectureDto> AddLectureAsync(int courseId, int teacherId, CreateLectureForm form)
    {
        var course = await GetOwnedCourseAsync(courseId, teacherId);
        var path = await _files.SaveAsync(form.File, "lectures");
        var lecture = new Lecture
        {
            CourseId = course.Id,
            Title = form.Title.Trim(),
            Description = form.Description.Trim(),
            VideoUrl = string.IsNullOrWhiteSpace(form.VideoUrl) ? null : form.VideoUrl.Trim(),
            FilePath = path
        };
        await _lectures.AddAsync(lecture);
        await _lectures.SaveAsync();
        return MapLecture(lecture);
    }

    public async Task<List<LectureDto>> GetLecturesAsync(int courseId, int? studentId, int? teacherId, bool isAdmin)
    {
        await EnsureCanViewCourseAsync(courseId, studentId, teacherId, isAdmin);
        var lectures = await _lectures.GetByCourseIdAsync(courseId);
        return lectures.Select(MapLecture).ToList();
    }

    public async Task<FileDownloadDto> GetLectureFileAsync(int lectureId, int? studentId, int? teacherId, bool isAdmin)
    {
        var lecture = await _lectures.GetByIdAsync(lectureId) ?? throw new AppException("Lecture was not found.", 404);
        await EnsureCanViewCourseAsync(lecture.CourseId, studentId, teacherId, isAdmin);
        if (string.IsNullOrEmpty(lecture.FilePath))
        {
            throw new AppException("This lecture has no file.", 404);
        }

        return _files.Read(lecture.FilePath);
    }

    public async Task<AssignmentDto> AddAssignmentAsync(int courseId, int teacherId, CreateAssignmentDto dto)
    {
        var course = await GetOwnedCourseAsync(courseId, teacherId);
        if (dto.Deadline == default || dto.Deadline.Date < DateTime.Today)
        {
            throw new AppException("The deadline must be today or later.");
        }

        var assignment = new CourseAssignment
        {
            CourseId = course.Id,
            Title = dto.Title.Trim(),
            Description = dto.Description.Trim(),
            Deadline = dto.Deadline
        };
        await _assignments.AddAsync(assignment);
        await _assignments.SaveAsync();
        return MapAssignment(assignment, null, false);
    }

    public async Task<List<AssignmentDto>> GetAssignmentsAsync(int courseId, int? studentId, int? teacherId, bool isAdmin)
    {
        await EnsureCanViewCourseAsync(courseId, studentId, teacherId, isAdmin);
        var assignments = await _assignments.GetByCourseIdAsync(courseId);
        var showSubmissions = isAdmin || teacherId.HasValue;
        return assignments.Select(assignment => MapAssignment(assignment, studentId, showSubmissions)).ToList();
    }

    public async Task SubmitAssignmentAsync(int studentId, int assignmentId, SubmitAssignmentForm form)
    {
        var assignment = await _assignments.GetByIdAsync(assignmentId) ?? throw new AppException("Assignment was not found.", 404);
        var active = await _enrollments.GetActiveByStudentIdAsync(studentId);
        if (active == null || active.CourseId != assignment.CourseId)
        {
            throw new AppException("You can submit assignments only for your active course.");
        }

        if (await _submissions.GetByAssignmentAndStudentAsync(assignmentId, studentId) != null)
        {
            throw new AppException("You have already submitted this assignment.");
        }

        var path = await _files.SaveAsync(form.File, "assignments");
        await _submissions.AddAsync(new AssignmentSubmission
        {
            CourseAssignmentId = assignment.Id,
            StudentId = studentId,
            AnswerText = form.AnswerText.Trim(),
            FilePath = path
        });
        await _submissions.SaveAsync();
    }

    public async Task<FileDownloadDto> GetAssignmentFileAsync(int submissionId, int? studentId, int? teacherId, bool isAdmin)
    {
        var submission = await _submissions.GetByIdAsync(submissionId) ?? throw new AppException("Submission was not found.", 404);
        var courseId = submission.CourseAssignment?.CourseId ?? 0;
        if (!isAdmin && teacherId.HasValue)
        {
            await EnsureCanManageCourseAsync(courseId, teacherId, false);
        }
        else if (!isAdmin && submission.StudentId != studentId)
        {
            throw new AppException("You cannot download this file.", 403);
        }

        if (string.IsNullOrEmpty(submission.FilePath))
        {
            throw new AppException("This submission has no file.", 404);
        }

        return _files.Read(submission.FilePath);
    }

    public async Task<ResultDto> SaveResultAsync(int enrollmentId, int teacherId, SaveResultDto dto)
    {
        var enrollment = await _enrollments.GetByIdAsync(enrollmentId) ?? throw new AppException("Enrollment was not found.", 404);
        if (enrollment.Course?.TeacherId != teacherId)
        {
            throw new AppException("You can enter results only for your own course.", 403);
        }

        if (enrollment.Status == EnrollmentStatus.Dropped)
        {
            throw new AppException("This student dropped the course.");
        }

        var result = await _results.GetByEnrollmentIdAsync(enrollmentId);
        if (result == null)
        {
            result = new CourseResult { CourseEnrollmentId = enrollment.Id };
            await _results.AddAsync(result);
        }

        result.Marks = dto.Marks;
        result.Grade = dto.Grade.Trim().ToUpper();
        result.Remarks = string.IsNullOrWhiteSpace(dto.Remarks) ? null : dto.Remarks.Trim();
        if (dto.Publish)
        {
            result.IsPublished = true;
            result.PublishedAt = DateTime.UtcNow;
            enrollment.Status = EnrollmentStatus.Completed;
        }

        await _results.SaveAsync();
        result.CourseEnrollment = enrollment;
        return MapResult(result);
    }

    public async Task<List<ResultDto>> GetMyResultsAsync(int studentId)
    {
        var results = await _results.GetPublishedByStudentIdAsync(studentId);
        return results.Select(MapResult).ToList();
    }

    private async Task<Course> GetOwnedCourseAsync(int courseId, int teacherId)
    {
        var course = await _courses.GetByIdAsync(courseId) ?? throw new AppException("Course was not found.", 404);
        if (course.TeacherId != teacherId)
        {
            throw new AppException("You can manage only your assigned courses.", 403);
        }

        return course;
    }

    private async Task EnsureCanManageCourseAsync(int courseId, int? teacherId, bool isAdmin)
    {
        if (isAdmin)
        {
            return;
        }

        if (!teacherId.HasValue)
        {
            throw new AppException("You cannot open this course.", 403);
        }

        await GetOwnedCourseAsync(courseId, teacherId.Value);
    }

    private async Task EnsureCanViewCourseAsync(int courseId, int? studentId, int? teacherId, bool isAdmin)
    {
        if (isAdmin)
        {
            return;
        }

        if (teacherId.HasValue)
        {
            var course = await _courses.GetByIdAsync(courseId) ?? throw new AppException("Course was not found.", 404);
            if (course.TeacherId == teacherId.Value)
            {
                return;
            }
        }

        if (studentId.HasValue)
        {
            var enrollments = await _enrollments.GetByStudentIdAsync(studentId.Value);
            if (enrollments.Any(enrollment => enrollment.CourseId == courseId && enrollment.Status != EnrollmentStatus.Dropped))
            {
                return;
            }
        }

        throw new AppException("You cannot open this course.", 403);
    }

    private static CourseDto MapCourse(Course course)
    {
        return new CourseDto
        {
            Id = course.Id,
            Title = course.Title,
            Description = course.Description,
            TeacherId = course.TeacherId,
            TeacherName = course.Teacher?.User?.FullName,
            IsActive = course.IsActive
        };
    }

    private static EnrollmentDto MapEnrollment(CourseEnrollment enrollment)
    {
        return new EnrollmentDto
        {
            Id = enrollment.Id,
            StudentId = enrollment.StudentId,
            StudentName = enrollment.Student?.User?.FullName ?? "",
            RegistrationNumber = enrollment.Student?.RegistrationNumber ?? "",
            CourseId = enrollment.CourseId,
            CourseTitle = enrollment.Course?.Title ?? "",
            Status = enrollment.Status.ToString(),
            EnrolledAt = enrollment.EnrolledAt,
            DroppedAt = enrollment.DroppedAt
        };
    }

    private static LectureDto MapLecture(Lecture lecture)
    {
        return new LectureDto
        {
            Id = lecture.Id,
            CourseId = lecture.CourseId,
            Title = lecture.Title,
            Description = lecture.Description,
            VideoUrl = lecture.VideoUrl,
            HasFile = !string.IsNullOrEmpty(lecture.FilePath),
            CreatedAt = lecture.CreatedAt
        };
    }

    private static AssignmentDto MapAssignment(CourseAssignment assignment, int? studentId, bool showSubmissions)
    {
        return new AssignmentDto
        {
            Id = assignment.Id,
            CourseId = assignment.CourseId,
            Title = assignment.Title,
            Description = assignment.Description,
            Deadline = assignment.Deadline,
            HasSubmitted = studentId.HasValue && assignment.Submissions.Any(submission => submission.StudentId == studentId.Value),
            Submissions = showSubmissions
                ? assignment.Submissions.OrderByDescending(submission => submission.SubmittedAt).Select(submission => new AssignmentSubmissionDto
                {
                    Id = submission.Id,
                    StudentName = submission.Student?.User?.FullName ?? "",
                    RegistrationNumber = submission.Student?.RegistrationNumber ?? "",
                    AnswerText = submission.AnswerText,
                    HasFile = !string.IsNullOrEmpty(submission.FilePath),
                    SubmittedAt = submission.SubmittedAt
                }).ToList()
                : new List<AssignmentSubmissionDto>()
        };
    }

    private static ResultDto MapResult(CourseResult result)
    {
        return new ResultDto
        {
            Id = result.Id,
            CourseEnrollmentId = result.CourseEnrollmentId,
            StudentName = result.CourseEnrollment?.Student?.User?.FullName ?? "",
            CourseTitle = result.CourseEnrollment?.Course?.Title ?? "",
            Marks = result.Marks,
            Grade = result.Grade,
            Remarks = result.Remarks,
            IsPublished = result.IsPublished,
            PublishedAt = result.PublishedAt
        };
    }
}
