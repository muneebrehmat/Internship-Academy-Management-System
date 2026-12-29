using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace IAMS.Api.Models;

public class CourseResult
{
    public int Id { get; set; }

    public int CourseEnrollmentId { get; set; }

    [Range(0, 100)]
    public decimal Marks { get; set; }

    [Required]
    [MaxLength(5)]
    public string Grade { get; set; } = string.Empty;

    [MaxLength(500)]
    public string? Remarks { get; set; }

    public bool IsPublished { get; set; }

    public DateTime? PublishedAt { get; set; }

    [ForeignKey(nameof(CourseEnrollmentId))]
    public CourseEnrollment? CourseEnrollment { get; set; }
}
