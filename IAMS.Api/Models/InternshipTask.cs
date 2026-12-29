using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace IAMS.Api.Models;

public class InternshipTask
{
    public int Id { get; set; }

    public int InternshipApplicationId { get; set; }

    [Required]
    [MaxLength(150)]
    public string Title { get; set; } = string.Empty;

    [Required]
    [MaxLength(1000)]
    public string Description { get; set; } = string.Empty;

    public DateTime Deadline { get; set; }

    public InternshipTaskStatus Status { get; set; } = InternshipTaskStatus.Assigned;

    [ForeignKey(nameof(InternshipApplicationId))]
    public InternshipApplication? InternshipApplication { get; set; }

    public ICollection<TaskSubmission> Submissions { get; set; } = new List<TaskSubmission>();
}
