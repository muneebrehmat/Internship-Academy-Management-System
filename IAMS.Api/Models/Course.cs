using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace IAMS.Api.Models;

public class Course
{
    public int Id { get; set; }

    [Required]
    [MaxLength(150)]
    public string Title { get; set; } = string.Empty;

    [Required]
    [MaxLength(1000)]
    public string Description { get; set; } = string.Empty;

    public int? TeacherId { get; set; }

    public bool IsActive { get; set; } = true;

    [ForeignKey(nameof(TeacherId))]
    public Teacher? Teacher { get; set; }

    public ICollection<Lecture> Lectures { get; set; } = new List<Lecture>();

    public ICollection<CourseAssignment> Assignments { get; set; } = new List<CourseAssignment>();

    public ICollection<CourseEnrollment> Enrollments { get; set; } = new List<CourseEnrollment>();
}
