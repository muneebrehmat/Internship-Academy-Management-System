using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace IAMS.Api.Models;

public class TaskSubmission
{
    public int Id { get; set; }

    public int InternshipTaskId { get; set; }

    [Required]
    [MaxLength(2000)]
    public string Notes { get; set; } = string.Empty;

    [MaxLength(300)]
    public string? FilePath { get; set; }

    public DateTime SubmittedAt { get; set; } = DateTime.UtcNow;

    public SubmissionReviewStatus Status { get; set; } = SubmissionReviewStatus.Pending;

    [MaxLength(500)]
    public string? ReviewRemarks { get; set; }

    public DateTime? ReviewedAt { get; set; }

    [ForeignKey(nameof(InternshipTaskId))]
    public InternshipTask? InternshipTask { get; set; }
}
