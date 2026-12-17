using System.ComponentModel.DataAnnotations;

namespace GroomEase.ViewModels;

public class LoginViewModel
{
    [Required, EmailAddress]
    public string Email { get; set; }

    [Required, DataType(DataType.Password)]
    public string Password { get; set; }

    public string ReturnUrl { get; set; }
}

public class RegisterViewModel
{
    [Required, StringLength(100)]
    [Display(Name = "Full name")]
    public string FullName { get; set; }

    [Required, EmailAddress, StringLength(150)]
    public string Email { get; set; }

    [StringLength(30)]
    [Display(Name = "Phone number")]
    public string Phone { get; set; }

    [Required, StringLength(100, MinimumLength = 6)]
    [DataType(DataType.Password)]
    public string Password { get; set; }

    [Required, DataType(DataType.Password), Compare("Password", ErrorMessage = "Passwords do not match.")]
    [Display(Name = "Confirm password")]
    public string ConfirmPassword { get; set; }
}

public class UserFormViewModel
{
    public int Id { get; set; }

    [Required, StringLength(100)]
    [Display(Name = "Full name")]
    public string FullName { get; set; }

    [Required, EmailAddress, StringLength(150)]
    public string Email { get; set; }

    [StringLength(30)]
    public string Phone { get; set; }

    [Required]
    public string Role { get; set; }

    [DataType(DataType.Password)]
    [Display(Name = "Password")]
    public string Password { get; set; }

    [Display(Name = "Active")]
    public bool IsActive { get; set; } = true;
}
