using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace IAMS.Api.Models;

public class Student
{
    public int Id { get; set; }

    public int UserId { get; set; }

    [Required]
    [MaxLength(20)]
    public string RegistrationNumber { get; set; } = string.Empty;

    [MaxLength(20)]
    public string? PhoneNumber { get; set; }

    [ForeignKey(nameof(UserId))]
    public User? User { get; set; }

    public ICollection<InternshipApplication> Applications { get; set; } = new List<InternshipApplication>();

    public ICollection<CourseEnrollment> Enrollments { get; set; } = new List<CourseEnrollment>();

    public ICollection<AssignmentSubmission> AssignmentSubmissions { get; set; } = new List<AssignmentSubmission>();
}
