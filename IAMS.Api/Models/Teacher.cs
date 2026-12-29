using System.ComponentModel.DataAnnotations.Schema;

namespace IAMS.Api.Models;

// Extra profile for a user whose role is Teacher.
// Admin creates this account. Teachers do not sign up themselves.
public class Teacher
{
    public int Id { get; set; }

    public int UserId { get; set; }

    [ForeignKey(nameof(UserId))]
    public User? User { get; set; }

    public ICollection<Course> Courses { get; set; } = new List<Course>();
}
