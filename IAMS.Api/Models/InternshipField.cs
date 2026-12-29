using System.ComponentModel.DataAnnotations;

namespace IAMS.Api.Models;

public class InternshipField
{
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [MaxLength(500)]
    public string Description { get; set; } = string.Empty;

    public bool IsActive { get; set; } = true;

    public ICollection<InternshipApplication> Applications { get; set; } = new List<InternshipApplication>();
}
