using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GroomEase.Models;

public class Appointment
{
    public int Id { get; set; }

    public int PetId { get; set; }
    public Pet Pet { get; set; }

    public int ServiceId { get; set; }
    public GroomingService Service { get; set; }

    public int? GroomerId { get; set; }
    public AppUser Groomer { get; set; }

    [Display(Name = "Date and time")]
    public DateTime ScheduledAt { get; set; }

    [Required, StringLength(20)]
    public string Status { get; set; } = Statuses.Pending;

    [Column(TypeName = "decimal(10,2)")]
    public decimal Price { get; set; }

    [StringLength(300)]
    [Display(Name = "Notes from owner")]
    public string CustomerNotes { get; set; }

    [StringLength(500)]
    [Display(Name = "Grooming notes")]
    public string GroomingNotes { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.Now;
}
