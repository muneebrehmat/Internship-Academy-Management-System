using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace IAMS.Api.Models;

public class InternshipApplication
{
    public int Id { get; set; }

    public int StudentId { get; set; }

    public int InternshipFieldId { get; set; }

    public ApplicationStatus Status { get; set; } = ApplicationStatus.Pending;

    public DateTime AppliedAt { get; set; } = DateTime.UtcNow;

    public DateTime? ReviewedAt { get; set; }

    [MaxLength(500)]
    public string? AdminRemarks { get; set; }

    [ForeignKey(nameof(StudentId))]
    public Student? Student { get; set; }

    [ForeignKey(nameof(InternshipFieldId))]
    public InternshipField? InternshipField { get; set; }

    public ICollection<InternshipTask> Tasks { get; set; } = new List<InternshipTask>();

    public InternshipCertificate? Certificate { get; set; }
}
