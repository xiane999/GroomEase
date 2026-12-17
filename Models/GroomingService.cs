using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GroomEase.Models;

public class GroomingService
{
    public int Id { get; set; }

    [Required, StringLength(100)]
    public string Name { get; set; }

    [Range(0, 100000)]
    [Column(TypeName = "decimal(10,2)")]
    public decimal Price { get; set; }

    [Range(10, 480)]
    [Display(Name = "Duration (minutes)")]
    public int DurationMinutes { get; set; } = 60;

    [Display(Name = "Available")]
    public bool IsActive { get; set; } = true;
}
