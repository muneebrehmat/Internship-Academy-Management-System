using System.ComponentModel.DataAnnotations.Schema;

namespace IAMS.Api.Models;

public class CourseEnrollment
{
    public int Id { get; set; }

    public int StudentId { get; set; }

    public int CourseId { get; set; }

    public EnrollmentStatus Status { get; set; } = EnrollmentStatus.Active;

    public DateTime EnrolledAt { get; set; } = DateTime.UtcNow;

    public DateTime? DroppedAt { get; set; }

    [ForeignKey(nameof(StudentId))]
    public Student? Student { get; set; }

    [ForeignKey(nameof(CourseId))]
    public Course? Course { get; set; }

    public CourseResult? Result { get; set; }
}
