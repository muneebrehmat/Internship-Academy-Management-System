using System.ComponentModel.DataAnnotations;

namespace IAMS.Api.DTOs;

public class SaveCourseDto
{
    [Required(ErrorMessage = "Course title is required.")]
    [MaxLength(150)]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "Description is required.")]
    [MaxLength(1000)]
    public string Description { get; set; } = string.Empty;
}

public class AssignTeacherDto
{
    [Range(1, int.MaxValue, ErrorMessage = "Select a teacher.")]
    public int TeacherId { get; set; }
}

public class CourseDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int? TeacherId { get; set; }
    public string? TeacherName { get; set; }
    public bool IsActive { get; set; }
}

public class EnrollDto
{
    [Range(1, int.MaxValue, ErrorMessage = "Select a course.")]
    public int CourseId { get; set; }
}

public class EnrollmentDto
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

public class CreateLectureForm
{
    [Required(ErrorMessage = "Lecture title is required.")]
    [MaxLength(150)]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "Description is required.")]
    [MaxLength(1000)]
    public string Description { get; set; } = string.Empty;

    [MaxLength(300)]
    public string? VideoUrl { get; set; }

    public IFormFile? File { get; set; }
}

public class LectureDto
{
    public int Id { get; set; }
    public int CourseId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string? VideoUrl { get; set; }
    public bool HasFile { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class CreateAssignmentDto
{
    [Required(ErrorMessage = "Assignment title is required.")]
    [MaxLength(150)]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "Description is required.")]
    [MaxLength(1000)]
    public string Description { get; set; } = string.Empty;

    public DateTime Deadline { get; set; }
}

public class AssignmentDto
{
    public int Id { get; set; }
    public int CourseId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public DateTime Deadline { get; set; }
    public bool HasSubmitted { get; set; }
    public List<AssignmentSubmissionDto> Submissions { get; set; } = new();
}

public class AssignmentSubmissionDto
{
    public int Id { get; set; }
    public string StudentName { get; set; } = string.Empty;
    public string RegistrationNumber { get; set; } = string.Empty;
    public string AnswerText { get; set; } = string.Empty;
    public bool HasFile { get; set; }
    public DateTime SubmittedAt { get; set; }
}

public class SubmitAssignmentForm
{
    [Required(ErrorMessage = "Write your answer.")]
    [MaxLength(2000)]
    public string AnswerText { get; set; } = string.Empty;

    public IFormFile? File { get; set; }
}

public class SaveResultDto
{
    [Range(0, 100, ErrorMessage = "Marks must be between 0 and 100.")]
    public decimal Marks { get; set; }

    [Required(ErrorMessage = "Grade is required.")]
    [MaxLength(5)]
    public string Grade { get; set; } = string.Empty;

    [MaxLength(500)]
    public string? Remarks { get; set; }

    public bool Publish { get; set; }
}

public class ResultDto
{
    public int Id { get; set; }
    public int CourseEnrollmentId { get; set; }
    public string StudentName { get; set; } = string.Empty;
    public string CourseTitle { get; set; } = string.Empty;
    public decimal Marks { get; set; }
    public string Grade { get; set; } = string.Empty;
    public string? Remarks { get; set; }
    public bool IsPublished { get; set; }
    public DateTime? PublishedAt { get; set; }
}
