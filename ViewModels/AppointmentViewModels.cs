using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GroomEase.ViewModels;

public class AppointmentFormViewModel
{
    public int Id { get; set; }

    [Display(Name = "Pet")]
    [Range(1, int.MaxValue, ErrorMessage = "Please choose a pet.")]
    public int PetId { get; set; }

    [Display(Name = "Service")]
    [Range(1, int.MaxValue, ErrorMessage = "Please choose a service.")]
    public int ServiceId { get; set; }

    [Display(Name = "Groomer")]
    public int? GroomerId { get; set; }

    [Required]
    [Display(Name = "Date and time")]
    public DateTime ScheduledAt { get; set; }

    [StringLength(300)]
    [Display(Name = "Notes for the groomer")]
    public string CustomerNotes { get; set; }

    public List<SelectListItem> Pets { get; set; } = new();
    public List<SelectListItem> Services { get; set; } = new();
    public List<SelectListItem> Groomers { get; set; } = new();
}
