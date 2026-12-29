using System.ComponentModel.DataAnnotations;

namespace IAMS.Api.DTOs;

public class SaveFieldDto
{
    [Required(ErrorMessage = "Field name is required.")]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Description is required.")]
    [MaxLength(500)]
    public string Description { get; set; } = string.Empty;
}

public class InternshipFieldDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public bool IsActive { get; set; }
}

public class ApplyDto
{
    [Range(1, int.MaxValue, ErrorMessage = "Select an internship field.")]
    public int InternshipFieldId { get; set; }
}

public class ApplicationDto
{
    public int Id { get; set; }
    public int StudentId { get; set; }
    public string StudentName { get; set; } = string.Empty;
    public string RegistrationNumber { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public int InternshipFieldId { get; set; }
    public string FieldName { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public DateTime AppliedAt { get; set; }
    public DateTime? ReviewedAt { get; set; }
    public string? AdminRemarks { get; set; }
    public int TaskCount { get; set; }
    public int AcceptedTaskCount { get; set; }
    public string? InternshipCode { get; set; }
}

public class ApproveDto
{
    [MaxLength(500)]
    public string? Remarks { get; set; }
}

public class RejectDto
{
    [Required(ErrorMessage = "Please write a reason for the rejection.")]
    [MaxLength(500)]
    public string Remarks { get; set; } = string.Empty;
}

public class CreateTaskItemDto
{
    [Required(ErrorMessage = "Task title is required.")]
    [MaxLength(150)]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "Task description is required.")]
    [MaxLength(1000)]
    public string Description { get; set; } = string.Empty;

    public DateTime Deadline { get; set; }
}

public class AssignTasksDto
{
    [Required(ErrorMessage = "Three tasks are required.")]
    public List<CreateTaskItemDto> Tasks { get; set; } = new();
}

public class TaskDto
{
    public int Id { get; set; }
    public int InternshipApplicationId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public DateTime Deadline { get; set; }
    public string Status { get; set; } = string.Empty;
    public SubmissionDto? LatestSubmission { get; set; }
}

public class SubmissionDto
{
    public int Id { get; set; }
    public string Notes { get; set; } = string.Empty;
    public bool HasFile { get; set; }
    public DateTime SubmittedAt { get; set; }
    public string Status { get; set; } = string.Empty;
    public string? ReviewRemarks { get; set; }
    public DateTime? ReviewedAt { get; set; }
}

public class ReviewDto
{
    public bool Accept { get; set; }

    [MaxLength(500)]
    public string? Remarks { get; set; }
}

public class SubmitTaskForm
{
    [Required(ErrorMessage = "Write what you completed.")]
    [MaxLength(2000)]
    public string Notes { get; set; } = string.Empty;

    public IFormFile? File { get; set; }
}

public class CertificateDto
{
    public string InternshipCode { get; set; } = string.Empty;
    public string StudentName { get; set; } = string.Empty;
    public string RegistrationNumber { get; set; } = string.Empty;
    public string FieldName { get; set; } = string.Empty;
    public DateTime IssuedAt { get; set; }
}

public class VerifyResultDto
{
    public bool IsValid { get; set; }
    public string InternshipCode { get; set; } = string.Empty;
    public string StudentName { get; set; } = string.Empty;
    public string FieldName { get; set; } = string.Empty;
    public DateTime IssuedAt { get; set; }
}
