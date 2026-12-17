using System.ComponentModel.DataAnnotations;

namespace GroomEase.Models;

public class Pet
{
    public static readonly string[] Sizes = { "Small", "Medium", "Large", "Extra Large" };

    public int Id { get; set; }

    [Required, StringLength(80)]
    public string Name { get; set; }

    [Required, StringLength(80)]
    public string Breed { get; set; }

    [Required, StringLength(20)]
    public string Size { get; set; }

    [StringLength(500)]
    [Display(Name = "Notes (temperament, special care)")]
    public string Notes { get; set; }

    [Display(Name = "Owner")]
    public int OwnerId { get; set; }
    public AppUser Owner { get; set; }

    public List<Appointment> Appointments { get; set; } = new();
}
