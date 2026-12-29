using System.ComponentModel.DataAnnotations;

namespace IAMS.Api.Models;

// One row in the Users table. Every login (Admin, Student, Teacher) starts here.
public class User
{
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    public string FullName { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    [MaxLength(150)]
    public string Email { get; set; } = string.Empty;

    // The real password is never stored. We will save a hash in the authentication module.
    [Required]
    [MaxLength(200)]
    public string PasswordHash { get; set; } = string.Empty;

    public UserRole Role { get; set; }

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // These are links to other objects, not extra columns.
    // An admin has neither. A student has Student. A teacher has Teacher.
    public Student? Student { get; set; }

    public Teacher? Teacher { get; set; }
}
