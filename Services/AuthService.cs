using GroomEase.Data;
using GroomEase.Helpers;
using GroomEase.Models;
using GroomEase.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace GroomEase.Services;

public interface IAuthService
{
    Task<AppUser> ValidateLoginAsync(string email, string password);
    Task<(AppUser User, string Error)> RegisterCustomerAsync(RegisterViewModel model);
}

public class AuthService : IAuthService
{
    private readonly AppDbContext _db;

    public AuthService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<AppUser> ValidateLoginAsync(string email, string password)
    {
        var e = (email ?? "").Trim().ToLower();
        var user = await _db.Users.FirstOrDefaultAsync(u => u.Email == e);
        if (user == null || !user.IsActive) return null;
        return PasswordService.Verify(password, user.PasswordHash) ? user : null;
    }

    public async Task<(AppUser User, string Error)> RegisterCustomerAsync(RegisterViewModel model)
    {
        var e = model.Email.Trim().ToLower();
        if (await _db.Users.AnyAsync(u => u.Email == e))
            return (null, "That email is already registered.");

        var user = new AppUser
        {
            FullName = model.FullName.Trim(),
            Email = e,
            Phone = model.Phone,
            Role = Roles.Customer,
            IsActive = true,
            PasswordHash = PasswordService.Hash(model.Password)
        };
        _db.Users.Add(user);
        await _db.SaveChangesAsync();
        return (user, null);
    }
}
