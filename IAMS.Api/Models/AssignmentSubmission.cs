using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace IAMS.Api.Models;

public class AssignmentSubmission
{
    public int Id { get; set; }

    public int CourseAssignmentId { get; set; }

    public int StudentId { get; set; }

    [Required]
    [MaxLength(2000)]
    public string AnswerText { get; set; } = string.Empty;

    [MaxLength(300)]
    public string? FilePath { get; set; }

    public DateTime SubmittedAt { get; set; } = DateTime.UtcNow;

    [ForeignKey(nameof(CourseAssignmentId))]
    public CourseAssignment? CourseAssignment { get; set; }

    [ForeignKey(nameof(StudentId))]
    public Student? Student { get; set; }
}
