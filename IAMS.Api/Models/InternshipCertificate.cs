using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace IAMS.Api.Models;

public class InternshipCertificate
{
    public int Id { get; set; }

    public int InternshipApplicationId { get; set; }

    [Required]
    [MaxLength(30)]
    public string InternshipCode { get; set; } = string.Empty;

    public DateTime IssuedAt { get; set; } = DateTime.UtcNow;

    [ForeignKey(nameof(InternshipApplicationId))]
    public InternshipApplication? InternshipApplication { get; set; }
}
