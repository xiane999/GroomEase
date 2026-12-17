using GroomEase.Data;
using GroomEase.Helpers;
using GroomEase.Models;
using GroomEase.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GroomEase.Controllers;

[Authorize(Roles = Roles.Admin)]
public class UsersController : Controller
{
    private readonly AppDbContext _db;

    public UsersController(AppDbContext db)
    {
        _db = db;
    }

    public async Task<IActionResult> Index(string role)
    {
        var query = _db.Users.AsQueryable();
        if (!string.IsNullOrEmpty(role)) query = query.Where(u => u.Role == role);
        ViewBag.Role = role;
        return View(await query.OrderBy(u => u.Role).ThenBy(u => u.FullName).ToListAsync());
    }

    public IActionResult Create()
    {
        return View(new UserFormViewModel { Role = Roles.Customer, IsActive = true });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(UserFormViewModel model)
    {
        if (string.IsNullOrWhiteSpace(model.Password))
            ModelState.AddModelError(nameof(model.Password), "Password is required.");
        else if (model.Password.Length < 6)
            ModelState.AddModelError(nameof(model.Password), "Password must be at least 6 characters.");

        if (!Roles.All.Contains(model.Role))
            ModelState.AddModelError(nameof(model.Role), "Please choose a valid role.");

        var email = (model.Email ?? "").Trim().ToLower();
        if (await _db.Users.AnyAsync(u => u.Email == email))
            ModelState.AddModelError(nameof(model.Email), "That email is already used.");

        if (!ModelState.IsValid) return View(model);

        _db.Users.Add(new AppUser
        {
            FullName = model.FullName.Trim(),
            Email = email,
            Phone = model.Phone,
            Role = model.Role,
            IsActive = model.IsActive,
            PasswordHash = PasswordService.Hash(model.Password)
        });
        await _db.SaveChangesAsync();
        TempData["Success"] = "User created.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var user = await _db.Users.FindAsync(id);
        if (user == null) return NotFound();

        return View(new UserFormViewModel
        {
            Id = user.Id,
            FullName = user.FullName,
            Email = user.Email,
            Phone = user.Phone,
            Role = user.Role,
            IsActive = user.IsActive
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, UserFormViewModel model)
    {
        var user = await _db.Users.FindAsync(id);
        if (user == null) return NotFound();

        if (!Roles.All.Contains(model.Role))
            ModelState.AddModelError(nameof(model.Role), "Please choose a valid role.");

        if (!string.IsNullOrWhiteSpace(model.Password) && model.Password.Length < 6)
            ModelState.AddModelError(nameof(model.Password), "Password must be at least 6 characters.");

        var email = (model.Email ?? "").Trim().ToLower();
        if (await _db.Users.AnyAsync(u => u.Email == email && u.Id != id))
            ModelState.AddModelError(nameof(model.Email), "That email is already used.");

        if (!ModelState.IsValid)
        {
            model.Id = id;
            return View(model);
        }

        //d pwede matanggal ng admin ang sarili nilang account
        var isSelf = id == User.GetUserId();

        user.FullName = model.FullName.Trim();
        user.Email = email;
        user.Phone = model.Phone;
        if (!isSelf)
        {
            user.Role = model.Role;
            user.IsActive = model.IsActive;
        }
        if (!string.IsNullOrWhiteSpace(model.Password))
            user.PasswordHash = PasswordService.Hash(model.Password);

        await _db.SaveChangesAsync();
        TempData["Success"] = "User updated.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        if (id == User.GetUserId())
        {
            TempData["Error"] = "You cannot delete your own account.";
            return RedirectToAction(nameof(Index));
        }

        var user = await _db.Users.FindAsync(id);
        if (user == null) return NotFound();

        try
        {
            _db.Users.Remove(user);
            await _db.SaveChangesAsync();
            TempData["Success"] = "User deleted.";
        }
        catch (DbUpdateException)
        {
            TempData["Error"] = "This user still has pets or records. Set the account to inactive instead.";
        }
        return RedirectToAction(nameof(Index));
    }
}
