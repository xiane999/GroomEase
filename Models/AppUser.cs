using System.ComponentModel.DataAnnotations;

namespace GroomEase.Models;

public class AppUser
{
    public int Id { get; set; }

    [Required, StringLength(100)]
    [Display(Name = "Full name")]
    public string FullName { get; set; }

    [Required, EmailAddress, StringLength(150)]
    public string Email { get; set; }

    [StringLength(30)]
    public string Phone { get; set; }

    [Required, StringLength(300)]
    public string PasswordHash { get; set; }

    [Required, StringLength(20)]
    public string Role { get; set; }

    public bool IsActive { get; set; } = true;
}
